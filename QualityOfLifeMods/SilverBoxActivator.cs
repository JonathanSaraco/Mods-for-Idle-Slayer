using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace QualityOfLifeMods
{
    public class SilverBoxActivator : MonoBehaviour
    {
        private const float CheckInterval = 1f;
        private const float DelayAfterUse = 60f;
        private float _nextCheckTime;

        private void LateUpdate()
        {
            if (!Plugin.Settings.ActivateSilverBoxes.Value || Time.unscaledTime < _nextCheckTime) return;
            _nextCheckTime = Time.unscaledTime + CheckInterval;

            // Only when it's free: never start or skip an ad
            var ads = AdsManager.instance;
            var silverBoxes = SilverRandomBoxManager.instance;
            if (!ads || !ads.AdsRemoved() || !silverBoxes || !silverBoxes.CanBeRedeemed()) return;

            // Not ShowSilverRandomBoxAd, which opens an explanation popup the first time.
            // The reward doesn't check the cooldown again, so leave time for it to be recorded.
            _nextCheckTime = Time.unscaledTime + DelayAfterUse;
            ads.ShowAd(silverBoxes);
            Melon<Plugin>.Logger.Msg("Activated silver random boxes");
        }
    }
}
