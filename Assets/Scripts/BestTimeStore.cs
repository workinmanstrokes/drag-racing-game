using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

/// <summary>
/// Persists the best (fastest) elapsed time on-device and shows it on the
/// strip and the results screen. Stored in PlayerPrefs, so it survives
/// restarts of the game on the same PC.
///
/// Replay hook (VEX suggestion 796): besides the single best time it keeps
/// the five fastest runs on record and the current win streak vs the target
/// time, so every finished run gives the player something to beat next
/// time — their own best, their top-5 list, or their streak — and R starts
/// an instant rematch. Difficulty levels and unlocks are deliberately NOT
/// added: the scope freeze (SCOPE.md) keeps this slice to one strip, one
/// car and one tuning variable until it is playable and re-tested.
/// </summary>
public class BestTimeStore : MonoBehaviour
{
    private const string BestTimeKey = "DragRacing.BestElapsedTime";
    private const string BestTuningKey = "DragRacing.BestTuning";
    private const string TopRunsKey = "DragRacing.TopRuns";
    private const string WinStreakKey = "DragRacing.WinStreak";
    private const int MaxTopRuns = 5;

    /// <summary>Best elapsed time in seconds, or -1 if no run recorded yet.</summary>
    public float BestElapsedTime { get; private set; } = -1f;
    public string BestTuning { get; private set; } = "";
    public bool HasBestTime => BestElapsedTime > 0f;

    /// <summary>Fastest runs, fastest first, at most 5. Each entry is (elapsed seconds, tuning used).</summary>
    public IReadOnlyList<(float elapsed, string tuning)> TopRuns => _topRuns;
    private readonly List<(float elapsed, string tuning)> _topRuns = new List<(float, string)>();

    /// <summary>Consecutive finished runs that beat the target time. A loss resets it to 0; a false start leaves it alone (no run was finished).</summary>
    public int WinStreak { get; private set; }

    private void Awake()
    {
        BestElapsedTime = PlayerPrefs.GetFloat(BestTimeKey, -1f);
        BestTuning = PlayerPrefs.GetString(BestTuningKey, "");
        WinStreak = PlayerPrefs.GetInt(WinStreakKey, 0);
        LoadTopRuns();
    }

    /// <summary>
    /// Records a finished run: updates the best time, the top-5 records and
    /// the win streak. Returns true when the run set a new best time.
    /// </summary>
    public bool RecordRun(float elapsedSeconds, bool won, string tuningUsed = "")
    {
        if (elapsedSeconds <= 0f) return false;
        bool newBest = false;
        if (!HasBestTime || elapsedSeconds < BestElapsedTime)
        {
            BestElapsedTime = elapsedSeconds;
            BestTuning = tuningUsed;
            PlayerPrefs.SetFloat(BestTimeKey, BestElapsedTime);
            PlayerPrefs.SetString(BestTuningKey, BestTuning);
            newBest = true;
        }
        _topRuns.Add((elapsedSeconds, tuningUsed));
        _topRuns.Sort((a, b) => a.elapsed.CompareTo(b.elapsed));
        if (_topRuns.Count > MaxTopRuns)
            _topRuns.RemoveRange(MaxTopRuns, _topRuns.Count - MaxTopRuns);
        SaveTopRuns();
        WinStreak = won ? WinStreak + 1 : 0;
        PlayerPrefs.SetInt(WinStreakKey, WinStreak);
        PlayerPrefs.Save();
        return newBest;
    }

    public string DisplayText => HasBestTime
        ? $"Best: {BestElapsedTime:0.000}s" + (string.IsNullOrEmpty(BestTuning) ? "" : $" ({BestTuning})")
        : "Best: --.--";

    public string StreakText => WinStreak > 0
        ? $"Win streak: {WinStreak} — beat the {WinStreak + 1} in a row"
        : "Win streak: 0";

    public string RecordsText
    {
        get
        {
            if (_topRuns.Count == 0)
                return "Top runs: none yet — finish a run to set one.";
            var lines = new StringBuilder("Top runs:");
            for (int i = 0; i < _topRuns.Count; i++)
            {
                lines.Append($"\n{i + 1}. {_topRuns[i].elapsed:0.000}s");
                if (!string.IsNullOrEmpty(_topRuns[i].tuning))
                    lines.Append($" ({_topRuns[i].tuning})");
            }
            return lines.ToString();
        }
    }

    public void ClearBestTime()
    {
        BestElapsedTime = -1f;
        BestTuning = "";
        _topRuns.Clear();
        WinStreak = 0;
        PlayerPrefs.DeleteKey(BestTimeKey);
        PlayerPrefs.DeleteKey(BestTuningKey);
        PlayerPrefs.DeleteKey(TopRunsKey);
        PlayerPrefs.DeleteKey(WinStreakKey);
    }

    private void SaveTopRuns()
    {
        var parts = new string[_topRuns.Count];
        for (int i = 0; i < _topRuns.Count; i++)
        {
            // Tuning text is free-form, so strip the separators before saving.
            string safeTuning = (_topRuns[i].tuning ?? "").Replace("|", " ").Replace(";", " ");
            parts[i] = _topRuns[i].elapsed.ToString("0.000", CultureInfo.InvariantCulture) + "|" + safeTuning;
        }
        PlayerPrefs.SetString(TopRunsKey, string.Join(";", parts));
    }

    private void LoadTopRuns()
    {
        _topRuns.Clear();
        string saved = PlayerPrefs.GetString(TopRunsKey, "");
        if (string.IsNullOrEmpty(saved)) return;
        foreach (string entry in saved.Split(';'))
        {
            string[] fields = entry.Split('|');
            if (fields.Length < 1) continue;
            if (!float.TryParse(fields[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float elapsed)) continue;
            if (elapsed <= 0f) continue;
            _topRuns.Add((elapsed, fields.Length > 1 ? fields[1] : ""));
        }
        _topRuns.Sort((a, b) => a.elapsed.CompareTo(b.elapsed));
        if (_topRuns.Count > MaxTopRuns)
            _topRuns.RemoveRange(MaxTopRuns, _topRuns.Count - MaxTopRuns);
    }
}
