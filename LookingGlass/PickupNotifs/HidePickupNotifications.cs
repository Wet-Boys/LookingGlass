using BepInEx.Configuration;
using LookingGlass.Base;
using MonoMod.RuntimeDetour;
using RiskOfOptions;
using RiskOfOptions.OptionConfigs;
using RiskOfOptions.Options;
using RoR2;
using System;
using System.Reflection;

namespace LookingGlass.HidePickupNotifs
{
    internal class HidePickupNotifications : BaseThing
    {
        public static ConfigEntry<bool> disablePickupNotifications;
        private static Hook overrideHook;
        // item info on ping reuses pickup notifications but has its own config
        internal static bool showingPing = false;

        public HidePickupNotifications()
        {
            Setup();
        }
        public void Setup()
        {
            disablePickupNotifications = BasePlugin.instance.Config.Bind<bool>("Misc", "Disable Pickup Notifications", false, "Disable item pickup notifications");
            InitHooks();
            SetupRiskOfOptions();
        }
        public void SetupRiskOfOptions()
        {
            ModSettingsManager.AddOption(new CheckBoxOption(disablePickupNotifications, new CheckBoxConfig() { restartRequired = false }));
        }
        void InitHooks()
        {
            var targetMethod = typeof(CharacterMasterNotificationQueue).GetMethod(nameof(CharacterMasterNotificationQueue.PushPickupNotification), new[] { typeof(CharacterMaster), typeof(UniquePickup) });
            //var targetMethod = typeof(CharacterMasterNotificationQueue).GetMethod(nameof(CharacterMasterNotificationQueue.PushPickupNotification), BindingFlags.Public | BindingFlags.Static);
            var destMethod = typeof(HidePickupNotifications).GetMethod(nameof(PushPickupNotification), BindingFlags.NonPublic | BindingFlags.Instance);
            overrideHook = new Hook(targetMethod, destMethod, this);
        }
        void PushPickupNotification(Action<CharacterMaster, UniquePickup> orig, CharacterMaster characterMaster, UniquePickup uniquePickup)
        {
            if (disablePickupNotifications.Value && !showingPing)
            {
                return;
            }
            orig(characterMaster, uniquePickup);
        }
    }
}
