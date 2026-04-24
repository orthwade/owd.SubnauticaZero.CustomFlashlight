using BepInEx.Configuration;
using UnityEngine;

namespace owd.SubnauticaZero.CustomFlashlight
{
    public static class Conf
    {
        private static ConfigEntry<bool>? enabled;
        private static ConfigEntry<KeyCode>? toggleKey;
        private static ConfigEntry<float>? spotAngle;
        private static ConfigEntry<float>? lightRotateX;
        private static ConfigEntry<float>? lightRotateY;
        private static ConfigEntry<float>? intensity;
        private static ConfigEntry<float>? range;

        private static ConfigEntry<float>? offsetX;
        private static ConfigEntry<float>? offsetZ;
        private static ConfigEntry<float>? offsetY;
        private static ConfigEntry<bool>? playerShadowEnabled;
        private static ConfigEntry<float>? hue;
        private static ConfigEntry<float>? saturation;
        public static bool PlayerShadowEnabled() => playerShadowEnabled?.Value ?? false;

        public static bool IsEnabled()
        {
            return enabled?.Value ?? true;
        }
        public static KeyCode ToggleKey() => toggleKey?.Value ?? KeyCode.None;

        public static float SpotAngle() => spotAngle?.Value ?? 0f;

        public static float OffsetX() => offsetX?.Value ?? 0f;
        public static float OffsetZ() => offsetZ?.Value ?? 0f;
        public static float OffsetY() => offsetY?.Value ?? 0f;

        public static float LightRotateX() => lightRotateX?.Value ?? 0f;
        public static float LightRotateY() => lightRotateY?.Value ?? 0f;

        public static float Intensity() => intensity?.Value ?? 0f;

        public static float Range() => range?.Value ?? 0f;
        public static float Hue() => hue?.Value ?? 0f;
        public static float Saturation() => saturation?.Value ?? 0f;

        public static void Init(ConfigFile config)
        {
            // enabled = config.Bind(
            //     "00 - General",
            //     "Enabled",
            //     true,
            //     "Enable/disable the mod"
            // );

            intensity = config.Bind(
                "02 - Light",
                "Intensity",
                0.9f,
                new ConfigDescription(
                    "Change the flashlight's intensity. Default is 0.9.",
                    new AcceptableValueRange<float>(0f, 3.0f),
                    new ConfigurationManagerAttributes { Order = -2 }
                )
            );
            intensity.SettingChanged += (s, e) =>
            {
                SpotlightController? spotlightController = CachedObjects.spotlightController;

                spotlightController?.SetIntensity(Intensity());
            };

            spotAngle = config.Bind(
                "02 - Light",
                "Spot Angle",
                100f,
                new ConfigDescription(
                    "Change the flashlight's spot angle. Default is 90.",
                    new AcceptableValueRange<float>(1f, 179f),
                    new ConfigurationManagerAttributes { Order = -3 }
                )
            );
            spotAngle.SettingChanged += (s, e) =>
            {
                SpotlightController? spotlightController = CachedObjects.spotlightController;

                if (spotlightController != null)
                {
                    spotlightController.SetSpotAngle(SpotAngle());
                }
            };
            range = config.Bind(
                "02 - Light",
                "Range",
                30f,
                new ConfigDescription(
                    "Change the flashlight's range. Default is 30.",
                    new AcceptableValueRange<float>(0f, 100f),
                    new ConfigurationManagerAttributes { Order = -4 }
                )
            );
            range.SettingChanged += (s, e) =>
            {
                SpotlightController? spotlightController = CachedObjects.spotlightController;

                spotlightController?.SetRange(Range());
            };
            offsetX = config.Bind(
                "02 - Light",
                "Offset X",
                0f,
                new ConfigDescription(
                    "Change the flashlight's local X offset. Default is 0.",
                    new AcceptableValueRange<float>(-1f, 1f),
                    new ConfigurationManagerAttributes { Order = -5 }
                )
            );
            offsetX.SettingChanged += (s, e) =>
            {
                SpotlightController? spotlightController = CachedObjects.spotlightController;

                spotlightController?.ApplyTransform();
            };
            offsetY = config.Bind(
                "02 - Light",
                "Offset Y",
                -0.1f,
                new ConfigDescription(
                    "Change the flashlight's local Y offset. Default is -0.1.",
                    new AcceptableValueRange<float>(-1f, 1f),
                    new ConfigurationManagerAttributes { Order = -6 }
                )
            );
            offsetY.SettingChanged += (s, e) =>
            {
                SpotlightController? spotlightController = CachedObjects.spotlightController;

                spotlightController?.ApplyTransform();
            };
            offsetZ = config.Bind(
                "02 - Light",
                "Offset Z",
                0.034f,
                new ConfigDescription(
                    "Change the flashlight's local Z offset. Default is 0.034.",
                    new AcceptableValueRange<float>(-1f, 1f),
                    new ConfigurationManagerAttributes { Order = -7 }
                )
            );
            offsetZ.SettingChanged += (s, e) =>
            {
                SpotlightController? spotlightController = CachedObjects.spotlightController;

                spotlightController?.ApplyTransform();
            };

            lightRotateX = config.Bind(
                "02 - Light",
                "Light Rotate X",
                -180f,
                new ConfigDescription(
                    "Change the flashlight's light rotation on the X axis. Default is -180.",
                    new AcceptableValueRange<float>(-180f, 180f),
                    new ConfigurationManagerAttributes { Order = -8 }
                )
            );
            lightRotateX.SettingChanged += (s, e) =>
            {
                SpotlightController? spotlightController = CachedObjects.spotlightController;
                spotlightController?.ApplyTransform();
            };
            lightRotateY = config.Bind(
                "02 - Light",
                "Light Rotate Y",
                0.0f,
                new ConfigDescription(
                    "Change the flashlight's light rotation on the Y axis. Default is 0.",
                    new AcceptableValueRange<float>(-180f, 180f),
                    new ConfigurationManagerAttributes { Order = -9 }
                )
            );
            lightRotateY.SettingChanged += (s, e) =>
            {
                SpotlightController? spotlightController = CachedObjects.spotlightController;
                spotlightController?.ApplyTransform();
            };
            hue = config.Bind(
                "02 - Light",
                "Hue",
                0f,
                new ConfigDescription(
                    "Flashlight hue (0–360)",
                    new AcceptableValueRange<float>(0f, 360f),
                    new ConfigurationManagerAttributes { Order = -10 }
                )
            );

            saturation = config.Bind(
                "02 - Light",
                "Saturation",
                0f,
                new ConfigDescription(
                    "Flashlight saturation (0–1)", 
                    new AcceptableValueRange<float>(0f, 1f),
                    new ConfigurationManagerAttributes { Order = -11 }
                )
            );
            hue.SettingChanged += (s, e) =>
            {
                SpotlightController? spotlightController = CachedObjects.spotlightController;

                spotlightController?.ApplyColor();
            };
            saturation.SettingChanged += (s, e) =>
            {
                SpotlightController? spotlightController = CachedObjects.spotlightController;

                spotlightController?.ApplyColor();
            };
            toggleKey = config.Bind(
                "02 - Light",
                "ToggleLightKeybind",
                KeyCode.F,
                new ConfigDescription(
                    "Keybind for toggling the flashlight", 
                    null,
                    new ConfigurationManagerAttributes { Order = -12 }
                )
            );
            playerShadowEnabled = config.Bind(
                "03 - Player Shadows",
                "Player Shadow Enabled",
                true,
                new ConfigDescription(
                    "Enable/disable player shadows. Default is true. (Requires restart)",
                    null,
                    new ConfigurationManagerAttributes { IsAdvanced = true },
                    new ConfigurationManagerAttributes { Order = -20 }
                )
            );
            playerShadowEnabled.SettingChanged += (s, e) =>
            {
                if (PlayerShadowEnabled())
                {
                    PlayerShadowHelper.RestoreShadows();
                }
                else
                {
                    PlayerShadowHelper.DisableShadows();
                }
            };
        }
    }
}