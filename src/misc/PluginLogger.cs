using BepInEx.Logging;
using BepInEx.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using BepInEx;

namespace owd.SubnauticaZero.CustomFlashlight
{
    /// <summary>
    /// Centralized logger for the Tools Melee Recharge plugin.
    /// </summary>
    internal static class PluginLogger
    {
        // Logging is enabled by default
        public static bool enableLogging = true;
        private static ManualLogSource logger;

        public static void Init(ConfigFile config, string name)
        {
            if (logger == null)
            {
                logger = BepInEx.Logging.Logger.CreateLogSource(name);
                LoggingInit(config);
            }
        }

        public static void LogInfo(string message)
        {
            if (!enableLogging) return;
            logger.LogInfo(message);
        }

        public static void LogWarning(string message)
        {
            if (!enableLogging) return;
            logger.LogWarning(message);
        }

        public static void LogError(string message)
        {
            if (!enableLogging) return;
            logger.LogError(message);
        }

        private static ConfigEntry<bool> LoggingEnabled;
        private static void LoggingInit(ConfigFile config)
        {
            LoggingEnabled = config.Bind(
                "00 - General",              // Section
                "Logging",       // Key
                false,                   // Default value
                 new ConfigDescription(
                    "Enable or disable logging to BepInEx log file",
                    null,
                    new ConfigurationManagerAttributes { Order = -1 }
                )
            );

            enableLogging = LoggingEnabled.Value;

            LoggingEnabled.SettingChanged += (sender, args) =>
            {
                enableLogging = LoggingEnabled.Value;
            };
        }
    }

    internal static class PatchLogger
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static string GetPrefix([CallerMemberName] string memberName = "")
        {
            // Note: We don't check enableLogging here to avoid duplication;
            // it’s already handled in the public Log* methods.
            var frame = new StackTrace().GetFrame(2);
            var method = frame?.GetMethod();
            var className = method?.DeclaringType?.Name ?? "UnknownClass";
            var methodName = memberName ?? method?.Name ?? "UnknownMethod";
            return $"[{className}.{methodName}] ";
        }

        public static void LogI(string msg, [CallerMemberName] string memberName = "")
        {
            if (!PluginLogger.enableLogging)
                return;

            PluginLogger.LogInfo($"{GetPrefix(memberName)}{msg}");
        }

        public static void LogW(string msg, [CallerMemberName] string memberName = "")
        {
            if (!PluginLogger.enableLogging)
                return;

            PluginLogger.LogWarning($"{GetPrefix(memberName)}{msg}");
        }

        public static void LogE(string msg, [CallerMemberName] string memberName = "")
        {
            if (!PluginLogger.enableLogging)
                return;

            PluginLogger.LogError($"{GetPrefix(memberName)}{msg}");
        }
    }
}
