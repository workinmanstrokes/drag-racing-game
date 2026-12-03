using UnityEngine;

/// <summary>
/// Procedural audio: no audio-clip assets are shipped, so every sound is
/// synthesized at runtime from sine waves. Tree beeps count the Christmas
/// tree down, a higher beep marks green, a low buzz marks a false start, a
/// short note marks the finish, and a looping engine tone follows RPM.
/// Attach to the DragStrip root object; RaceManager adds it automatically,
/// like the other runtime-built pieces, so a fresh checkout has sound with
/// no editor setup.
/// </summary>
public class DragRacingAudio : MonoBehaviour
{
    [Header("Volume")]
    [Range(0f, 1f)] public float beepVolume = 0.5f;
    [Range(0f, 1f)] public float engineVolume = 0.18f;

    private AudioSource _beeps;
    private AudioSource _engine;
    private CarController _car;
    
    /// <summary>Reference to the main race controller.</summary>
    public RaceManager raceManager;
    /// <summary>Reference to the tuning configuration.</summary>
    public TuningSetup tuning;

    private void Awake()
    {
        _car = GetComponent<CarController>();

        _beeps = gameObject.AddComponent<AudioSource>();
        _beeps.playOnAwake = false;

        _engine = gameObject.AddComponent<AudioSource>();
        _engine.playOnAwake = false;
        _engine.loop = true;
        // 90 Hz over 0.5 s is exactly 45 cycles, so the loop has no click
        // at the seam. No edge fade on the loop clip, or it would pulse.
        _engine.clip = MakeTone(90f, 0.5f, 0.6f, fadeEdges: false);

        // Resolve managers same way as _car
        raceManager = GetComponent<RaceManager>();
        tuning = GetComponent<TuningSetup>();
    }

    /// <summary>One beep per amber tree light.</summary>
    public void PlayTreeBeep() => PlayTone(880f, 0.12f);

    /// <summary>Higher beep on green.</summary>
    public void PlayGreen() => PlayTone(1318.5f, 0.35f);

    /// <summary>Low buzz for launching before green.</summary>
    public void PlayFalseStart() => PlayTone(196f, 0.45f);

    /// <summary>Short finish note — higher when the run beat the target.</summary>
    public void PlayFinish(bool won) => PlayTone(won ? 1046.5f : 523.25f, 0.25f);

    private void PlayTone(float frequencyHz, float seconds)
    {
        if (_beeps == null) return;
        _beeps.PlayOneShot(MakeTone(frequencyHz, seconds, 1f), beepVolume);
    }

    private void Update()
    {
        // STAGING REVS: If managers and car exist and we are in staging/tree phase,
        // play quietly at launch RPM and exit early so running logic doesn't override.
        if (raceManager != null && tuning != null && _car != null)
        {
            var state = raceManager.state;
            bool isStagingOrTree = state == RaceManager.RaceState.Staging || state == RaceManager.RaceState.Tree;

            if (isStagingOrTree)
            {
                float tunedLaunchRpmRatio = tuning.LaunchRpm / _car.maxRpm;
                
                // Play quietly at the tuned launch RPM ratio
                _engine.volume = engineVolume * 0.5f;
                _engine.pitch = 0.6f + (tunedLaunchRpmRatio * 1.6f);

                if (!_engine.isPlaying)
                {
                    _engine.Play();
                }

                return; // Stop here; no running logic applies yet.
            }
        }

        // EXISTING RUNNING LOGIC: Only runs if not in staging branch above.
        if (_engine == null || _car == null) return;
        bool running = _car.canDrive && _car.accelerating;
        if (running && !_engine.isPlaying) _engine.Play();
        if (!running && _engine.isPlaying) _engine.Stop();
        if (_engine.isPlaying)
        {
            float rpm01 = Mathf.Clamp01(_car.rpm / Mathf.Max(1f, _car.maxRpm));
            _engine.pitch = 0.6f + rpm01 * 1.6f;
            _engine.volume = engineVolume;
        }
    }

    private static AudioClip MakeTone(float frequencyHz, float seconds, float amplitude, bool fadeEdges = true)
    {
        const int sampleRate = 44100;
        int samples = Mathf.Max(1, (int)(sampleRate * seconds));
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            // Short fade in/out so a one-shot beep does not click.
            float envelope = 1f;
            if (fadeEdges)
            {
                envelope = Mathf.Min(1f, i / (sampleRate * 0.01f))
                         * Mathf.Min(1f, (samples - i) / (sampleRate * 0.01f));
            }
            data[i] = Mathf.Sin(2f * Mathf.PI * frequencyHz * t) * amplitude * envelope;
        }
        var clip = AudioClip.Create($"Tone{frequencyHz}Hz", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
