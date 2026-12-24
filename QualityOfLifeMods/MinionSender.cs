using System.Linq;
using UnityEngine;
using MelonLoader;
using Il2Cpp;

namespace QualityOfLifeMods
{
    public class MinionSender : MonoBehaviour
    {
        public static MinionSender Instance { get; private set; }
        private const float CheckInterval = 1f;
        private float _nextCheckTime;
        private bool _minionSenderEnabled;
        public bool MinionSenderEnabled
        {
            get { return _minionSenderEnabled; }
            private set { _minionSenderEnabled = value; }
        }

        private void Awake()
        {
            Instance = this;
            if (Debug.isDebugBuild)
                Melon<Plugin>.Logger.Msg("MinionSender Awake() called");
        }
        private void Start()
        {
            if (Debug.isDebugBuild)
                Melon<Plugin>.Logger.Msg("Checking Minion Sender state on game start");
            if (MinionManager.instance != null)
            {
                if (Debug.isDebugBuild)
                    Melon<Plugin>.Logger.Msg("MinionManager found. Activating Minion Sender");
                ToggleMinionSender("Minion Sender", ref _minionSenderEnabled, Plugin.Settings.MinionSenderShowPopup.Value);
            }
            else
            {
                if (Debug.isDebugBuild)
                    Melon<Plugin>.Logger.Msg("MinionManager instance is null! Cannot activate Minion Sender.");
            }
        }
        private void LateUpdate()
        {
            if (Input.GetKeyDown(Plugin.Settings.MinionSenderToggleKey.Value))
            {
                ToggleMinionSender("Minion Sender", ref _minionSenderEnabled, Plugin.Settings.MinionSenderShowPopup.Value);
            }

            if (!_minionSenderEnabled || Time.unscaledTime < _nextCheckTime) return;
            _nextCheckTime = Time.unscaledTime + CheckInterval;
            ClaimAndSendMinions();
        }
        private void ToggleMinionSender(string type, ref bool state, bool showPopup)
        {
            state = !state;
            Melon<Plugin>.Logger.Msg($"{type} is now: {(state ? "ON" : "OFF")}");
            if (showPopup)
                Plugin.ModHelperInstance.ShowNotification(state ? $"{type} activated!" : $"{type} deactivated!", state);
        }

        // The game only checks its minions itself while the minion window is open, so check them on a timer
        private static void ClaimAndSendMinions()
        {
            var manager = MinionManager.instance;
            var minions = PlayerInventory.instance?.minions;
            if (!manager || minions == null) return;

            // The game shows this button once the player has unlocked sending and claiming all minions
            if (!manager.leadershipMasterButton || !manager.leadershipMasterButton.activeSelf) return;

            if (minions.Any(minion => minion.IsUnlocked() && minion.CanBeClaimed()))
            {
                manager.ClaimAll();
                Melon<Plugin>.Logger.Msg("Claimed minions");
            }

            // Not SendAll, which shows an alert when there are too few slayer points for every minion
            var sent = 0;
            foreach (var minion in minions)
            {
                if (!minion.IsUnlocked() || !minion.IsStandingBy() || minion.GetCost() > SlayerPoints.points) continue;
                minion.GiveQuest();
                sent++;
            }

            if (sent > 0)
                Melon<Plugin>.Logger.Msg($"Sent {sent} minion(s) to work");
        }
    }
}
