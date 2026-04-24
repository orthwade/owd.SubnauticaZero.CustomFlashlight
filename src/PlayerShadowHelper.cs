using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

internal static class PlayerShadowHelper
{
    private static readonly Dictionary<Renderer, ShadowCastingMode> _originalModes =
        new Dictionary<Renderer, ShadowCastingMode>();

    private static bool _cached = false;

    private static bool _shadowsDisabled = false;

    public static void Cache(Transform playerRoot)
    {
        if (_cached || playerRoot == null)
            return;

        _originalModes.Clear();

        foreach (var r in playerRoot.GetComponentsInChildren<Renderer>(true))
        {
            _originalModes[r] = r.shadowCastingMode;
        }

        _cached = true;
    }
    public static void DisableShadows()
    {
        if (!_cached || _originalModes.Count == 0 || _shadowsDisabled)
            return;

        foreach (KeyValuePair<Renderer, ShadowCastingMode> kvp in _originalModes)
        {
            kvp.Key.shadowCastingMode = ShadowCastingMode.Off;
        }
        _shadowsDisabled = true;
    }
    public static void RestoreShadows()
    {
        if (!_cached || _originalModes.Count == 0 || !_shadowsDisabled)
            return;

        foreach (KeyValuePair<Renderer, ShadowCastingMode> kvp in _originalModes)
        {
            kvp.Key.shadowCastingMode = kvp.Value;
        }
        _shadowsDisabled = false;
    }
}