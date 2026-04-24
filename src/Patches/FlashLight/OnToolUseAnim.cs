using HarmonyLib;
using UnityEngine;

namespace owd.SubnauticaZero.CustomFlashlight.Patches
{
    [HarmonyPatch(typeof(FlashLight), nameof(FlashLight.OnToolUseAnim))]
    internal static class FlashLight_OnToolUseAnim_Patch
    {
        static readonly string postfix = "FlashLight_OnToolUseAnim_Patch POSTFIX";

 

        [HarmonyPostfix]
        private static void Postfix(FlashLight __instance, GUIHand hand)
        {
            if (__instance == null)
            {
                PluginLogger.LogWarning(postfix + " instance is null");
                return;
            }

            // get intended state from original logic
            bool isOn = __instance.toggleLights != null
                && __instance.toggleLights.GetLightsActive();

            // apply to relocated spotlight
            // var spotlight = CachedObjects.flashlightSpotlight;

            // if (spotlight != null)
            // {
            //     spotlight.gameObject.SetActive(isOn);

            //     if (isOn)
            //     {
            //         AdjustSpotlight.Do();
            //     }
            // }
            // else
            // {
            //     PluginLogger.LogWarning(postfix + " spotlightLight is null");
            // }
        }
    }
}