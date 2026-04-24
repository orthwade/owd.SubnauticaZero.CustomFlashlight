// using System.Linq;
// using HarmonyLib;
// using UnityEngine;

// namespace owd.SubnauticaZero.CustomFlashlight.Patches
// {
//     [HarmonyPatch(typeof(FlashLight), nameof(FlashLight.OnDraw))]
//     internal static class FlashLight_OnDraw_Patch
//     {
//         static readonly string postfix = "FlashLight_OnDraw POSTFIX";

//         private static void CacheObjects(FlashLight __instance)
//         {
//             CachedObjects.flashlight = __instance;
//             CachedObjects.flashlightTransform = __instance.transform.Find("flashlight");
//             CachedObjects.flashlightCone = __instance.transform.Find("lights_parent/x_flashlightCone");

//             Player? playerInstance = CachedObjects.playerInstance;

//             if (playerInstance == null)
//             {
//                 PluginLogger.LogWarning("CacheObjects: Player instance is null");
//                 return;
//             }

//             Transform? neck = playerInstance?.transform.Find("body/player_view_female/export_skeleton/head_rig/neck");

//             if (neck == null)
//             {
//                 PluginLogger.LogWarning("CacheObjects: Neck transform not found");
//             }
//             else
//             {
//                 CachedObjects.neck = neck;
//             }

//             Transform? chest = playerInstance?.transform.Find("body/player_view_female/export_skeleton/head_rig/neck/chest");

//             if (chest == null)
//             {
//                 PluginLogger.LogWarning("CacheObjects: Chest transform not found");
//             }
//             else
//             {
//                 CachedObjects.chest = chest;
//             }

//             Transform? headRig = playerInstance?.transform.Find("body/player_view_female/export_skeleton/head_rig");

//             if (headRig == null)
//             {
//                 PluginLogger.LogWarning("CacheObjects: Head rig transform not found");
//             }
//             else
//             {
//                 CachedObjects.headRig = headRig;
//             }

//             Transform? cam = playerInstance?.transform.Find("body/player_view_female/export_skeleton/head_rig/Cam");
//             if (cam == null)
//             {
//                 PluginLogger.LogWarning("CacheObjects: Cam transform not found");
//             }
//             else
//             {
//                 CachedObjects.cam = cam;
//             }

//             // CachedObjects.flashlightSpotlight = __instance.transform.Find("lights_parent/flashlight spotlight");
//             CachedObjects.flashlightSpotlight = cam?.Find("flashlight spotlight");

//             if (CachedObjects.flashlightSpotlight == null)
//             {
//                 PluginLogger.LogWarning("CacheObjects: flashlightSpotlight transform not found in cam, falling back to original path");
//                 CachedObjects.flashlightSpotlight = __instance.transform.Find("lights_parent/flashlight spotlight");
//             }

//             if (CachedObjects.flashlightSpotlight != null)
//             {
//                 Light spotlightLight = CachedObjects.flashlightSpotlight.GetComponent<Light>();

//                 if (spotlightLight != null)
//                 {
//                     CachedObjects.flashlightSpotlightLight = spotlightLight;
//                 }
//                 else
//                 {
//                     PluginLogger.LogWarning("CacheObjects: flashlightSpotlight does not have a Light component");
//                 }
//             }

//             Transform? lightsParent = __instance.transform.Find("lights_parent");
//             if (lightsParent != null)
//             {
//                 CachedObjects.lightsParent = lightsParent;
//             }
//             else
//             {
//                 PluginLogger.LogWarning("CacheObjects: lights_parent transform not found");
//             }
//         }

//         private static void DisableRenderer(Transform transform)
//         {
//             foreach (var r in transform.GetComponentsInChildren<Renderer>(true))
//             {
//                 r.enabled = false;
//             }
//         }

//         private static void DisableFlashlight3dModel()
//         {
//             Transform? flashlightChild = CachedObjects.flashlightTransform;

//             if (flashlightChild != null)
//             {
//                 DisableRenderer(flashlightChild);
//             }
//             else
//             {
//                 PluginLogger.LogWarning("DisableFlashlight3dModel: flashlightTransform is null");
//             }
//         }

//         private static void DisableFlashlightCone()
//         {
//             Transform? flashlightCone = CachedObjects.flashlightCone;

//             if (flashlightCone != null)
//             {
//                 DisableRenderer(flashlightCone);
//             }
//             else
//             {
//                 PluginLogger.LogWarning("DisableFlashlightCone: flashlightCone is null");
//             }
//         }

//         private static void SetLayerRecursively(Transform root, int layer)
//         {
//             foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
//                 t.gameObject.layer = layer;
//         }


//         [HarmonyPostfix]
//         private static void Postfix(FlashLight __instance, Player p)
//         {
//             if (__instance == null)
//             {
//                 PluginLogger.LogWarning(postfix + " instance is null");
//                 return;
//             }

//             if (p == null)
//             {
//                 PluginLogger.LogWarning(postfix + " player is null");
//                 return;
//             }

//             CacheObjects(__instance);

//             var lightsParent = CachedObjects.lightsParent;

//             if (lightsParent != null && lightsParent.GetComponent<FlashlightLightsParentWatcher>() == null)
//             {
//                 lightsParent.gameObject.AddComponent<FlashlightLightsParentWatcher>();
//             }

//             DisableFlashlight3dModel();
//             DisableFlashlightCone();

//             // bool isLightOn =    __instance.toggleLights != null
//             //                 &&  __instance.toggleLights.GetLightsActive();

//             // if (isLightOn)
//             // {
//             //     AdjustSpotlight.Do();
//             //     PluginLogger.LogInfo("Flashlight is on during OnDraw, spotlight adjusted");

//             //     CachedObjects.flashlightSpotlight?.gameObject.SetActive(true);
//             // }

//             PluginLogger.LogInfo(postfix + " called");
//         }
//     }
// }