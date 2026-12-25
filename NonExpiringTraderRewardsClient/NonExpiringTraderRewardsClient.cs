
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using TMPro;
using EFT.UI.Chat;
using BepInEx.Unity.IL2CPP;

namespace NonExpiringTraderRewardsClient
{
    [BepInPlugin("com.passass.nonexpiringtraderrewardsclient", "NonExpiringTraderRewardsClient", "2.0.0")]
    [BepInDependency("com.SPT.core", BepInDependency.DependencyFlags.SoftDependency)]
    public class Plugin : BasePlugin
    {
        public static Plugin Instance;
        public override void Load()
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
        public static void PatchPostfix(AttachmentMessageView __instance)
        {
            if (__instance._timeToGetLabel is null) return;
            __instance._timeToGetLabel.gameObject.SetActive(false);

        }
    }
};