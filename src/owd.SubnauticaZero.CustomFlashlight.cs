using BepInEx;
using HarmonyLib;

namespace owd.SubnauticaZero.CustomFlashlight
{
    internal static class PluginInfo
    {
        public const string ID = "owd.SubnauticaZero.CustomFlashlight";
        public const string Name = "CustomFlashlight";
        public const string Version = "0.0.1";
    }
    [BepInPlugin(PluginInfo.ID, PluginInfo.Name, PluginInfo.Version)]
    internal partial class Plugin : BaseUnityPlugin
    {
        private void Awake()
        {
            PluginLogger.Init(Config, PluginInfo.Name);
            
            Conf.Init(Config);

            var harmony = new Harmony(PluginInfo.ID);
            harmony.PatchAll();

            bool loggingEnabledBuffer = PluginLogger.enableLogging;
            PluginLogger.enableLogging = true;
            PluginLogger.LogInfo($"Plugin {PluginInfo.Name} has loaded!");
            PluginLogger.enableLogging = loggingEnabledBuffer;
        }
    }
}