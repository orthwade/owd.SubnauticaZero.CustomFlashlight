// using HarmonyLib;
// using UnityEngine;

// namespace owd.SubnauticaZero.CustomFlashlight.Patches
// {
//     [HarmonyPatch(typeof(PlayerTool), "OnDestroy")]
//     internal static class PlayerTool_OnDestroy_Patch
//     {
//         [HarmonyPostfix]
//         private static void Postfix(PlayerTool __instance)
//         {
//             if (__instance is FlashLight)
//             {
//                 var light = CachedObjects.flashlightSpotlightLight;

//                 if (light != null)
//                     light.gameObject.SetActive(false);
//             }
//         }
//     }
// }