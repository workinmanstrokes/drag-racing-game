using UnityEngine;

/// <summary>
/// Single drag car: hold-to-accelerate, manual shift-up, RPM and speed.
/// The car only moves forward along the strip (+Z). Launch RPM comes from
/// TuningSetup and sets the RPM the car leaves the line with.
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
        // HUD rpm always matches the speed. Launch revs slew down to the
        // derived value as the car moves off (clutch bite).
        float derivedRpm = Mathf.Clamp((speedKmh / 3.6f) / TopSpeedForGear(gear) * redlineRpm, idleRpm, maxRpm);
        if (rpm < derivedRpm) rpm = Mathf.Min(derivedRpm, rpm + 8000f * Time.fixedDeltaTime);
        else rpm = Mathf.Max(derivedRpm, rpm - 8000f * Time.fixedDeltaTime);

        if (accelerating)
        {
            float engineForce = (rpm / maxRpm) * gearRatios[gear - 1] * finalDrive * 1400f;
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
