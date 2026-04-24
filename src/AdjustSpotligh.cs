
// using HarmonyLib;
// using UnityEngine;

// namespace owd.SubnauticaZero.CustomFlashlight
// {
//     internal static class AdjustSpotlight
//     {
//         private static void DisableShadowCasting(Transform root)
//         {
//             foreach (var r in root.GetComponentsInChildren<Renderer>(true))
//             {
//                 r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
//             }
//         }
//         private static bool _playerShadowFixed;

//         public static void Do()
//         {
//             Transform? spotlightTransform = CachedObjects.flashlightSpotlight;

//             Light? spotlightLight = CachedObjects.flashlightSpotlightLight;

//             if (spotlightLight != null)
//             {
//                 spotlightLight.spotAngle = Conf.SpotAngle();

//                 // OPTIONAL: ensure flashlight itself does not cast unwanted shadows
//                 spotlightLight.shadows = LightShadows.Soft;
//                 spotlightLight.intensity = Conf.Intensity();
//             }
//             else
//             {
//                 PluginLogger.LogWarning("AdjustSpotlight: flashlightSpotlightLight is null");
//             }

//             Transform? cam = CachedObjects.cam;

//             if (cam != null && spotlightTransform != null)
//             {
//                 spotlightTransform.SetParent(cam, false);

//                 Quaternion rotation = spotlightTransform.localRotation;

//                 spotlightTransform.localRotation = Quaternion.Euler(
//                     Conf.LightRotateX(),
//                     Conf.LightRotateY(),
//                     rotation.eulerAngles.z
//                 );

//                 Vector3 localPosition = spotlightTransform.localPosition;
//                 spotlightTransform.localPosition = new Vector3(
//                     localPosition.x,
//                     localPosition.y,
//                     Conf.OffsetZ()
//                 );
//             }

//             if (!_playerShadowFixed && CachedObjects.playerInstance != null && spotlightLight != null)
//             {
//                 var playerRoot = CachedObjects.playerInstance.transform;

//                 DisableShadowCasting(playerRoot);

//                 _playerShadowFixed = true;

//                 PluginLogger.LogInfo("Player shadow casting disabled for flashlight");
//             }
//         }
//     }
// }