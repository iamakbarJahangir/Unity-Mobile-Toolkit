using System;
using AkbarJahangir.MobileToolkit.Levels;
using NUnit.Framework;

namespace AkbarJahangir.MobileToolkit.Tests
{
    public class LevelProgressTests
    {
        [Test]
        public void NewProgress_OnlyFirstLevelUnlocked()
        {
            var progress = new LevelProgress();

            Assert.IsTrue(progress.IsUnlocked(0));
            Assert.IsFalse(progress.IsUnlocked(1));
        }

        [Test]
        public void CompleteLevel_UnlocksNextLevel()
        {
            var progress = new LevelProgress();

            progress.CompleteLevel(0, 2);

            Assert.IsTrue(progress.IsUnlocked(1));
            Assert.AreEqual(2, progress.GetStars(0));
        }

        [Test]
        public void CompleteLevel_KeepsBestStars()
        {
            var progress = new LevelProgress();
            progress.CompleteLevel(0, 3);

            bool newBest = progress.CompleteLevel(0, 1);

            Assert.IsFalse(newBest);
            Assert.AreEqual(3, progress.GetStars(0));
        }

        [Test]
        public void TotalStars_AndCompletedCount_AddUp()
        {
            var progress = new LevelProgress();
            progress.CompleteLevel(0, 3);
            progress.CompleteLevel(1, 2);

            Assert.AreEqual(5, progress.TotalStars);
            Assert.AreEqual(2, progress.CompletedCount);
        }

        [Test]
        public void CompleteLockedLevel_Throws()
        {
            var progress = new LevelProgress();

            Assert.Throws<InvalidOperationException>(() => progress.CompleteLevel(5, 1));
        }

        [TestCase(0)]
        [TestCase(4)]
        public void InvalidStarCount_Throws(int stars)
        {
            var progress = new LevelProgress();

            Assert.Throws<ArgumentOutOfRangeException>(() => progress.CompleteLevel(0, stars));
        }

        [Test]
        public void LevelCompletedEvent_ReportsNewBest()
        {
            var progress = new LevelProgress();
            bool? reportedBest = null;
            progress.LevelCompleted += (_, __, best) => reportedBest = best;

            progress.CompleteLevel(0, 2);

            Assert.AreEqual(true, reportedBest);
        }
    }
}
