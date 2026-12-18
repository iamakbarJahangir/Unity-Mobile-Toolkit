using System;
using System.Collections.Generic;

namespace AkbarJahangir.MobileToolkit.Levels
{
    /// <summary>
    /// Level progress for puzzle and casual games: stars per level, unlocks and totals.
    /// Serializable with JsonUtility, so it plugs straight into <see cref="Save.SaveSystem"/>.
    /// <code>
    /// progress.CompleteLevel(levelIndex: 4, stars: 3);
    /// bool open = progress.IsUnlocked(5);
    /// </code>
    /// </summary>
    [Serializable]
    public sealed class LevelProgress
    {
        // JsonUtility cannot serialize dictionaries, so stars are stored in a list by level index.
        public List<int> stars = new List<int>();
        public int highestUnlocked;

        public const int MaxStars = 3;

        /// <summary>Raised when a level finishes: (level index, stars this time, new best?).</summary>
        [field: NonSerialized] public event Action<int, int, bool> LevelCompleted;

        public int CompletedCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < stars.Count; i++) if (stars[i] > 0) count++;
                return count;
            }
        }

        public int TotalStars
        {
            get
            {
                int total = 0;
                for (int i = 0; i < stars.Count; i++) total += stars[i];
                return total;
            }
        }

        public bool IsUnlocked(int levelIndex)
        {
            if (levelIndex < 0) throw new ArgumentOutOfRangeException(nameof(levelIndex));
            return levelIndex <= highestUnlocked;
        }

        public bool IsCompleted(int levelIndex) => GetStars(levelIndex) > 0;

        public int GetStars(int levelIndex)
        {
            if (levelIndex < 0) throw new ArgumentOutOfRangeException(nameof(levelIndex));
            return levelIndex < stars.Count ? stars[levelIndex] : 0;
        }

        /// <summary>
        /// Records a finished level. Keeps the best star count and unlocks the next level.
        /// Returns true if this run beat the previous best.
        /// </summary>
        public bool CompleteLevel(int levelIndex, int earnedStars)
        {
            if (levelIndex < 0) throw new ArgumentOutOfRangeException(nameof(levelIndex));
            if (!IsUnlocked(levelIndex)) throw new InvalidOperationException($"Level {levelIndex} is still locked.");
            if (earnedStars < 1 || earnedStars > MaxStars)
                throw new ArgumentOutOfRangeException(nameof(earnedStars), $"Stars must be between 1 and {MaxStars}.");

            while (stars.Count <= levelIndex) stars.Add(0);

            bool newBest = earnedStars > stars[levelIndex];
            if (newBest) stars[levelIndex] = earnedStars;

            if (highestUnlocked < levelIndex + 1) highestUnlocked = levelIndex + 1;

            LevelCompleted?.Invoke(levelIndex, earnedStars, newBest);
            return newBest;
        }

        /// <summary>Unlocks every level up to and including <paramref name="levelIndex"/> (e.g. after an "unlock all" purchase).</summary>
        public void UnlockUpTo(int levelIndex)
        {
            if (levelIndex < 0) throw new ArgumentOutOfRangeException(nameof(levelIndex));
            if (levelIndex > highestUnlocked) highestUnlocked = levelIndex;
        }

        public void Reset()
        {
            stars.Clear();
            highestUnlocked = 0;
        }
    }
}
