// using HarmonyLib;
// using UnityEngine;

// namespace owd.SubnauticaZero.CustomFlashlight.Patches
// {
//     [HarmonyPatch(typeof(PlayerTool), "OnHolster")]
//     internal static class PlayerTool_OnHolster_Patch
//     {
//         static readonly string postfix = "PlayerTool_OnHolster POSTFIX";

//         [HarmonyPostfix]
//         private static void Postfix(PlayerTool __instance)
//         {
//             if (__instance == null)
//                 return;

//             if (!(__instance is FlashLight))
//                 return;

//             var light = CachedObjects.flashlightSpotlightLight;

//             if (light != null)
//             {
//                 light.gameObject.SetActive(false);
//             }
//         }
//     }
// }