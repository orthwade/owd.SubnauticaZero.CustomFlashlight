

using UnityEngine;

namespace owd.SubnauticaZero.CustomFlashlight
{
    internal static class CachedObjects
    {
        public static Transform? cam = null;

        public static SpotlightController? spotlightController = null;

        public static FMOD_StudioEventEmitter? lightsOnSound = null;
        public static FMOD_StudioEventEmitter? lightsOffSound = null;
    }
}