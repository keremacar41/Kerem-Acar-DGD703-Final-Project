using UnityEngine;

/// <summary>
/// Provides deterministic progressive difficulty parameters and save-state helpers across 1000 levels.
/// </summary>
public static class LevelProgression
{
    public const int TotalLevels = 1000;
    public const string PrefCurrentLevel = "CurrentLevel";
    public const string PrefUnlockedLevel = "UnlockedLevel";

    public struct LevelData
    {
        public int Level;
        public bool IsRushLevel;
        public int TargetCrystals;
        public float RoundTime;
        public float StartInterval;
        public float EndInterval;
        public float StartSpeed;
        public float EndSpeed;
        public float OrbChance;
        public float SwayAmplitude;
        public float SwayFrequency;
        public float PlayerSpeed;
        public int PointsPerCrystal;
    }

    public static int GetCurrentLevel()
    {
        return Mathf.Clamp(PlayerPrefs.GetInt(PrefCurrentLevel, 1), 1, TotalLevels);
    }

    public static int GetUnlockedLevel()
    {
        return Mathf.Clamp(PlayerPrefs.GetInt(PrefUnlockedLevel, 1), 1, TotalLevels);
    }

    public static void SetCurrentLevel(int level)
    {
        int clamped = Mathf.Clamp(level, 1, TotalLevels);
        PlayerPrefs.SetInt(PrefCurrentLevel, clamped);
        PlayerPrefs.Save();
    }

    public static void CompleteLevel(int completedLevel)
    {
        int clamped = Mathf.Clamp(completedLevel, 1, TotalLevels);
        int nextLevel = Mathf.Min(TotalLevels, clamped + 1);
        int unlocked = Mathf.Max(GetUnlockedLevel(), nextLevel);

        PlayerPrefs.SetInt(PrefUnlockedLevel, unlocked);
        PlayerPrefs.SetInt(PrefCurrentLevel, nextLevel);
        PlayerPrefs.Save();
    }

    public static LevelData Evaluate(int level)
    {
        int lv = Mathf.Clamp(level, 1, TotalLevels);

        // Power curve < 1 gives noticeable early level ramp while scaling smoothly all the way to 1000.
        float linear = (lv - 1f) / (TotalLevels - 1f);
        float curve = Mathf.Pow(linear, 0.55f);
        bool rush = lv % 10 == 0;

        int target = Mathf.RoundToInt(Mathf.Lerp(8f, 65f, curve)) + (rush ? 2 : 0);

        float startInterval = Mathf.Lerp(0.95f, 0.38f, curve) * (rush ? 0.92f : 1f);
        float endInterval = Mathf.Lerp(0.65f, 0.22f, curve) * (rush ? 0.92f : 1f);

        float startSpeed = Mathf.Lerp(300f, 780f, curve) * (rush ? 1.06f : 1f);
        float endSpeed = Mathf.Lerp(440f, 1120f, curve) * (rush ? 1.06f : 1f);

        float orbChance = Mathf.Clamp(Mathf.Lerp(0.18f, 0.52f, curve) + (rush ? 0.03f : 0f), 0.15f, 0.56f);

        // Guarantee every level 1..1000 has enough crystal spawns to be mathematically beatable, with tighter margin later.
        float avgInterval = (startInterval + endInterval) * 0.5f;
        float expectedCrystalsPerSec = Mathf.Max(0.2f, (1f - orbChance) / Mathf.Max(0.1f, avgInterval));
        float minSecondsRequired = target / expectedCrystalsPerSec;
        float safetyBuffer = Mathf.Lerp(2.45f, 1.48f, curve);
        float rawTime = Mathf.Max(35f, minSecondsRequired * safetyBuffer);
        float roundTime = Mathf.Clamp(Mathf.Ceil(rawTime / 5f) * 5f, 35f, 75f);

        // Horizontal drift starts gently at Level 15 and intensifies toward Level 1000.
        float swayAmp = 0f;
        float swayFreq = 0f;
        if (lv >= 15)
        {
            float swayT = Mathf.Pow((lv - 15f) / (TotalLevels - 15f), 0.65f);
            swayAmp = Mathf.Lerp(22f, 140f, swayT);
            swayFreq = Mathf.Lerp(1.6f, 3.4f, swayT);
        }

        float playerSpeed = Mathf.Lerp(1100f, 1420f, curve);
        int points = (10 + Mathf.FloorToInt(curve * 15f)) * (rush ? 2 : 1);

        return new LevelData
        {
            Level = lv,
            IsRushLevel = rush,
            TargetCrystals = target,
            RoundTime = roundTime,
            StartInterval = startInterval,
            EndInterval = endInterval,
            StartSpeed = startSpeed,
            EndSpeed = endSpeed,
            OrbChance = orbChance,
            SwayAmplitude = swayAmp,
            SwayFrequency = swayFreq,
            PlayerSpeed = playerSpeed,
            PointsPerCrystal = points
        };
    }
}
