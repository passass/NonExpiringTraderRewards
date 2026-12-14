
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using SPT.Reflection.Patching;
using TMPro;
using EFT.UI.Chat;

namespace NonExpiringTraderRewardsClient
{
    [BepInPlugin("com.passass.nonexpiringtraderrewardsclient", "NonExpiringTraderRewardsClient", "1.0.0")]
    [BepInDependency("com.SPT.core", BepInDependency.DependencyFlags.SoftDependency)]
    public class Plugin : BaseUnityPlugin
    {
        public static Plugin Instance;
        public static ManualLogSource Log => Instance.Logger;
        private void Awake()
        {
            Instance = this;
            var patcher = new AttachmentMessageViewTimeToGetPatch();
            patcher.Enable();
        }
    };

    public class AttachmentMessageViewTimeToGetPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(AttachmentMessageView), "SetButtonsStatus");
        }

        [PatchPostfix]
        public static void PatchPostfix(TextMeshProUGUI ____timeToGetLabel)
        {
            if (____timeToGetLabel is null) return;
            ____timeToGetLabel.gameObject.SetActive(false);

        }
    }
};