using HarmonyLib;
using UnityEngine;

namespace owd.SubnauticaZero.CustomFlashlight.Patches
{
    [HarmonyPatch(typeof(FlashLight), "Start")]
    internal static class FlashLight_Start_Patch
    {
        static readonly string postfix = "FlashLight_Start POSTFIX";

        [HarmonyPostfix]
        private static void Postfix(FlashLight __instance)
        {
            if (__instance == null)
            {
                PluginLogger.LogWarning(postfix + " instance is null");
                return;
            }

            PluginLogger.LogInfo(postfix + $" called");
        }
    }
}