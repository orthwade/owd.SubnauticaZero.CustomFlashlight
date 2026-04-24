using HarmonyLib;
using UnityEngine;
using UnityEngine.Rendering;

namespace owd.SubnauticaZero.CustomFlashlight.Patches
{
    [HarmonyPatch(typeof(Player), "Start")]
    internal static class Player_Start_Patch
    {
        
        [HarmonyPostfix]
        private static void Postfix(Player __instance)
        {
            if (__instance == null)
            {
                PluginLogger.LogWarning("Player_Start POSTFIX instance is null");
                return;
            }

            var head = __instance?.transform.Find(
                "body/player_view_female/female_geo/base/female_base_head_geo"
            );

            if (head != null)
            {
                foreach (var r in head.GetComponentsInChildren<Renderer>(true))
                    r.enabled = false;
            }

            Transform? cam = __instance?.transform.Find("body/player_view_female/export_skeleton/head_rig/Cam");

            if (cam == null)
            {
                PluginLogger.LogWarning("CacheObjects: Cam transform not found");
                return;
            }
            else
            {
                CachedObjects.cam = cam;
            }

            if (cam.GetComponent<SpotlightController>() == null)
            {
                cam.gameObject.AddComponent<SpotlightController>();
                PluginLogger.LogInfo("Added SpotlightController to Cam");
            }
            else
            {
                PluginLogger.LogInfo("Cam already has SpotlightController");
            }
    
            PlayerShadowHelper.Cache(__instance.transform);

            if(Conf.PlayerShadowEnabled())
            {
                PlayerShadowHelper.RestoreShadows();
            }
            else
            {
                PlayerShadowHelper.DisableShadows();
            }   
        }

    }
}