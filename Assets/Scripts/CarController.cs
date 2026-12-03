using UnityEngine;

/// <summary>
/// Single drag car: hold-to-accelerate, manual shift-up, RPM and speed.
/// The car only moves forward along the strip (+Z). Launch RPM comes from
/// TuningSetup and sets the RPM the car leaves the line with.
///
/// Driving feel (tuned 2026-12-03):
/// - Torque curve: force is roughly flat across the rev range (peak near
///   5200 RPM) instead of growing with speed inside a gear, so the car
///   pulls hardest off the line and tapers toward redline.
/// - Launch quality: too little launch RPM bogs (engine lugs), too much
///   spins the tires; 3500-4500 RPM hooks clean. Applied during the 0.8 s
///   clutch-slip window after the green, while the revs hold near the
///   launch RPM instead of snapping to the road-speed value.
/// - Shift delay: a 0.18 s power cut on every shift, so shifting is a
///   timing moment — shifting at redline still wins, shifting early loses.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    [Header("Engine")]
    public float maxRpm = 8000f;
    public float redlineRpm = 7500f;
    public float idleRpm = 1200f;

    [Header("Gears")]
    public int gearCount = 5;
    public float[] gearRatios = { 3.4f, 2.3f, 1.7f, 1.3f, 1.0f };
    public float finalDrive = 3.9f;
    public float wheelRadius = 0.34f;

    [Header("State (read-only in play)")]
    public int gear = 1;
    public float rpm;
    public float speedKmh;
    public bool accelerating;
    public bool canDrive;

    private Rigidbody _rb;
    private float _launchRpm;
    private float _launchQuality = 1f;
    private float _slipTimer;
    private float _shiftTimer;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.constraints = RigidbodyConstraints.FreezeRotationX
                        | RigidbodyConstraints.FreezeRotationZ
                        | RigidbodyConstraints.FreezePositionX;
        rpm = idleRpm;
        _rb.mass = 1200f;
    }

    /// <summary>Called by RaceManager at the green light.</summary>
    public void Launch(float launchRpm)
    {
        _launchRpm = Mathf.Clamp(launchRpm, idleRpm, redlineRpm);
        rpm = _launchRpm;
        gear = 1;
        canDrive = true;

        // Launch quality: bog below 3500, clean hook 3500-4500,
        // wheelspin above 4500. Sweet spot is the middle, not the max.
        if (_launchRpm <= 3500f)
            _launchQuality = Mathf.Lerp(0.55f, 1f, Mathf.InverseLerp(1500f, 3500f, _launchRpm));
        else if (_launchRpm >= 4500f)
            _launchQuality = Mathf.Lerp(1f, 0.55f, Mathf.InverseLerp(4500f, 7500f, _launchRpm));
        else
            _launchQuality = 1f;

        _slipTimer = 0.8f;
        _shiftTimer = 0f;
    }

    public void ResetCar(Vector3 startPosition)
    {
        transform.position = startPosition;
        transform.rotation = Quaternion.identity;
        _rb.velocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;
        rpm = idleRpm;
        gear = 1;
        speedKmh = 0f;
        canDrive = false;
        accelerating = false;
        _slipTimer = 0f;
        _shiftTimer = 0f;
    }

    /// <summary>Called every frame with the held accelerate input (0 or 1).</summary>
    public void SetAccelerate(float value)
    {
        accelerating = value > 0.1f;
    }

    public void ShiftUp()
    {
        if (!canDrive || gear >= gearCount) return;
        gear++;
        _shiftTimer = 0.18f;
    }

    /// <summary>Engine torque factor by RPM: peak near 5200, falls off toward redline.</summary>
    private float TorqueFactor(float rpm)
    {
        if (rpm <= 1200f) return 0.82f;
        if (rpm <= 3000f) return Mathf.Lerp(0.82f, 0.93f, Mathf.InverseLerp(1200f, 3000f, rpm));
        if (rpm <= 5200f) return Mathf.Lerp(0.93f, 1.00f, Mathf.InverseLerp(3000f, 5200f, rpm));
        if (rpm <= 6500f) return Mathf.Lerp(1.00f, 0.96f, Mathf.InverseLerp(5200f, 6500f, rpm));
        if (rpm <= 7500f) return Mathf.Lerp(0.96f, 0.88f, Mathf.InverseLerp(6500f, 7500f, rpm));
        return 0.88f;
    }

    private float TopSpeedForGear(int g)
    {
        return (redlineRpm / 60f) * (2f * Mathf.PI * wheelRadius) / (gearRatios[g - 1] * finalDrive);
    }

    private void FixedUpdate()
    {
        if (!canDrive) return;

        // RPM follows road speed in the current gear (like a real car):
        // computed every physics step, accelerating or coasting, so the
        // HUD rpm always matches the speed. During the clutch-slip window
        // after launch the revs hold near the launch RPM instead — the
        // clutch is still biting — so they slew down slowly.
        float derivedRpm = Mathf.Clamp((speedKmh / 3.6f) / TopSpeedForGear(gear) * redlineRpm, idleRpm, maxRpm);
        bool slipping = _slipTimer > 0f;
        if (slipping) _slipTimer -= Time.fixedDeltaTime;
        float slewRate = slipping ? 2000f : 8000f;
        if (rpm < derivedRpm) rpm = Mathf.Min(derivedRpm, rpm + slewRate * Time.fixedDeltaTime);
        else rpm = Mathf.Max(derivedRpm, rpm - slewRate * Time.fixedDeltaTime);

        // Shift cut: no power while the gearbox is between gears.
        if (_shiftTimer > 0f)
        {
            _shiftTimer -= Time.fixedDeltaTime;
        }
        else if (accelerating)
        {
            float engineForce = TorqueFactor(rpm) * gearRatios[gear - 1] * finalDrive * 800f;
            if (slipping) engineForce *= _launchQuality;
            _rb.AddForce(transform.forward * engineForce, ForceMode.Force);
        }
        else
        {
            if (_rb.velocity.magnitude > 0.01f)
            {
                _rb.velocity = _rb.velocity.normalized * Mathf.Max(0f, _rb.velocity.magnitude - 3f * Time.fixedDeltaTime);
            }
            else
            {
                _rb.velocity = Vector3.zero;
            }
        }

        // Simple drag so top speed is bounded per gear.
        float topSpeed = TopSpeedForGear(gear);
        if (_rb.velocity.magnitude > topSpeed)
            _rb.velocity = _rb.velocity.normalized * topSpeed;

        speedKmh = _rb.velocity.magnitude * 3.6f;
    }
}
