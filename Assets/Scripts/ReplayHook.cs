using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The replay hook VEX asked for (suggestion 796): a reason to run again,
/// built only from what the frozen slice already has — no car roster, shop,
/// multiplayer, unlocks or extra tracks (all still frozen, see
/// BUILD-AND-TEST.md). Three difficulty tiers, each a named rival with a
/// fixed target time; a win streak, a best time per difficulty, a last-5
/// run history; and a rematch loop — press R after a run and you are
/// staging again against the same rival at the same target.
/// Attach to the DragStrip root object; RaceManager adds it automatically
/// when it is missing, like BestTimeStore and TuningSetup.
/// </summary>
public class ReplayHook : MonoBehaviour
{
    public enum Difficulty { Rookie, Club, Pro }

    [System.Serializable]
    public struct Rival
    {
        public Difficulty difficulty;
        public string name;
        public float targetTimeSeconds;
    }

    /// <summary>
    /// The repeat-run opponents. Fixed target times, not a recorded ghost
    /// car — a ghost rival is still out of scope until the freeze lifts.
    /// </summary>
    public static readonly Rival[] Rivals = new[]
    {
        new Rival { difficulty = Difficulty.Rookie, name = "Marty", targetTimeSeconds = 13.5f },
        new Rival { difficulty = Difficulty.Club,   name = "Dana",  targetTimeSeconds = 12.5f },
        new Rival { difficulty = Difficulty.Pro,    name = "Vex",   targetTimeSeconds = 11.5f },
    };

    private const string DifficultyKey = "DragRacing.Difficulty";
    private const string TotalRunsKey = "DragRacing.TotalRuns";
    private const string TotalWinsKey = "DragRacing.TotalWins";
    private const string WinStreakKey = "DragRacing.WinStreak";
    private const string BestStreakKey = "DragRacing.BestStreak";

    private static string BestKeyFor(Difficulty d) => $"DragRacing.Best.{d}";

    /// <summary>Current difficulty tier; pick it on the pre-run setup screen (Inspector) before a run.</summary>
    public Difficulty CurrentDifficulty { get; private set; } = Difficulty.Club;

    public Rival CurrentRival => Rivals[(int)CurrentDifficulty];
    public string RivalName => CurrentRival.name;
    public float CurrentTargetTime => CurrentRival.targetTimeSeconds;
    public string DifficultyLabel => CurrentDifficulty.ToString();

    public int TotalRuns { get; private set; }
    public int TotalWins { get; private set; }
    public int WinStreak { get; private set; }
    public int BestStreak { get; private set; }

    private readonly List<float> _lastRuns = new List<float>();
    public IReadOnlyList<float> LastRuns => _lastRuns;

    private void Awake()
    {
        CurrentDifficulty = (Difficulty)Mathf.Clamp(
            PlayerPrefs.GetInt(DifficultyKey, (int)Difficulty.Club), 0, Rivals.Length - 1);
        TotalRuns = PlayerPrefs.GetInt(TotalRunsKey, 0);
        TotalWins = PlayerPrefs.GetInt(TotalWinsKey, 0);
        WinStreak = PlayerPrefs.GetInt(WinStreakKey, 0);
        BestStreak = PlayerPrefs.GetInt(BestStreakKey, 0);
    }

    /// <summary>Best elapsed time on this difficulty, or -1 if no run recorded yet.</summary>
    public float BestFor(Difficulty d) => PlayerPrefs.GetFloat(BestKeyFor(d), -1f);

    /// <summary>
    /// Record a finished run: totals, win streak, best time for the current
    /// difficulty, and the last-5 run history (session only). Returns true
    /// when the run set a new best for this difficulty.
    /// </summary>
    public bool RecordRun(float elapsedSeconds, bool won)
    {
        if (elapsedSeconds <= 0f) return false;
        TotalRuns++;
        if (won)
        {
            TotalWins++;
            WinStreak++;
            if (WinStreak > BestStreak) BestStreak = WinStreak;
        }
        else
        {
            WinStreak = 0;
        }
        _lastRuns.Add(elapsedSeconds);
        if (_lastRuns.Count > 5) _lastRuns.RemoveAt(0);

        PlayerPrefs.SetInt(TotalRunsKey, TotalRuns);
        PlayerPrefs.SetInt(TotalWinsKey, TotalWins);
        PlayerPrefs.SetInt(WinStreakKey, WinStreak);
        PlayerPrefs.SetInt(BestStreakKey, BestStreak);

        float best = BestFor(CurrentDifficulty);
        if (best > 0f && elapsedSeconds >= best)
        {
            PlayerPrefs.Save();
            return false;
        }
        PlayerPrefs.SetFloat(BestKeyFor(CurrentDifficulty), elapsedSeconds);
        PlayerPrefs.Save();
        return true;
    }

    public void SetDifficulty(Difficulty d)
    {
        CurrentDifficulty = d;
        PlayerPrefs.SetInt(DifficultyKey, (int)d);
        PlayerPrefs.Save();
    }

    /// <summary>Step to the next tier (Rookie → Club → Pro → Rookie). Call from the pre-run setup screen.</summary>
    public void NextDifficulty() => SetDifficulty((Difficulty)(((int)CurrentDifficulty + 1) % Rivals.Length));

    public string StreakText => WinStreak > 1
        ? $"Win streak: {WinStreak} (best {BestStreak})"
        : BestStreak > 0 ? $"Best win streak: {BestStreak}" : string.Empty;

    public string RecordsText
    {
        get
        {
            string line = $"Rival {RivalName} ({DifficultyLabel}) — target {CurrentTargetTime:0.000}s";
            string bests = string.Empty;
            foreach (Difficulty d in System.Enum.GetValues(typeof(Difficulty)))
            {
                float b = BestFor(d);
                bests += (bests.Length > 0 ? "   " : string.Empty)
                    + $"{d}: {(b > 0f ? b.ToString("0.000") + "s" : "--")}";
            }
            string runs = _lastRuns.Count > 0
                ? "Last runs: " + string.Join("  ", _lastRuns.ConvertAll(t => t.ToString("0.000")))
                : string.Empty;
            return line + "\n" + bests
                + (string.IsNullOrEmpty(StreakText) ? string.Empty : "\n" + StreakText)
                + (string.IsNullOrEmpty(runs) ? string.Empty : "\n" + runs);
        }
    }
}
