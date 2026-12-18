using AkbarJahangir.MobileToolkit.Ads;
using NUnit.Framework;

namespace AkbarJahangir.MobileToolkit.Tests
{
    public class InterstitialPacerTests
    {
        private static void CompleteLevels(InterstitialPacer pacer, int count)
        {
            for (int i = 0; i < count; i++) pacer.RegisterLevelCompleted();
        }

        [Test]
        public void NoAds_DuringFreeLevels()
        {
            var pacer = new InterstitialPacer(freeLevels: 3, everyNLevels: 1, cooldownSeconds: 0);
            CompleteLevels(pacer, 3);

            Assert.IsFalse(pacer.CanShow(now: 1000));
        }

        [Test]
        public void AdAllowed_AfterFreeLevels()
        {
            var pacer = new InterstitialPacer(freeLevels: 3, everyNLevels: 1, cooldownSeconds: 0);
            CompleteLevels(pacer, 4);

            Assert.IsTrue(pacer.CanShow(now: 1000));
        }

        [Test]
        public void EveryNLevels_IsRespected()
        {
            var pacer = new InterstitialPacer(freeLevels: 0, everyNLevels: 3, cooldownSeconds: 0);
            CompleteLevels(pacer, 3);
            pacer.RegisterAdShown(now: 0);

            CompleteLevels(pacer, 2);
            Assert.IsFalse(pacer.CanShow(now: 100), "Only 2 levels since the last ad.");

            CompleteLevels(pacer, 1);
            Assert.IsTrue(pacer.CanShow(now: 100), "3 levels since the last ad.");
        }

        [Test]
        public void Cooldown_BlocksAdsTooCloseTogether()
        {
            var pacer = new InterstitialPacer(freeLevels: 0, everyNLevels: 1, cooldownSeconds: 60);
            CompleteLevels(pacer, 1);
            pacer.RegisterAdShown(now: 100);
            CompleteLevels(pacer, 1);

            Assert.IsFalse(pacer.CanShow(now: 130));
            Assert.IsTrue(pacer.CanShow(now: 160));
        }

        [Test]
        public void RewardedAd_AlsoResetsPacing()
        {
            var pacer = new InterstitialPacer(freeLevels: 0, everyNLevels: 1, cooldownSeconds: 30);
            CompleteLevels(pacer, 1);
            pacer.RegisterRewardedShown(now: 50);

            Assert.IsFalse(pacer.CanShow(now: 60));
        }
    }
}
