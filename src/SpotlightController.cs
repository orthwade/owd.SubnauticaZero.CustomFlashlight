using UnityEngine;
using FMODUnity;

namespace owd.SubnauticaZero.CustomFlashlight
{
    internal class SpotlightController : MonoBehaviour
    {
        private GameObject? _lightGO = null;
        private Light? _light = null;

        private bool _isOn;

        private void Awake()
        {
            CreateLight();
        }

        private void CreateLight()
        {
            if (_lightGO != null)
                return;

            _lightGO = new GameObject("CustomFlashlight");
            _lightGO.transform.SetParent(transform, false);
            _lightGO.transform.localPosition = Vector3.zero;
            _lightGO.transform.localRotation = Quaternion.identity;

            _light = _lightGO.AddComponent<Light>();
            _light.type = LightType.Spot;

            _light.range = 30f;
            _light.intensity = 0.9f;
            _light.spotAngle = Conf.SpotAngle();

            // no player shadow artifacts
            _light.shadows = LightShadows.Soft;

            _lightGO.SetActive(false);

            CachedObjects.spotlightController = this;

            RefreshAllSettings();
        }

        private const string FlashOn = "event:/tools/flashlight/turn_on";
        private const string FlashOff = "event:/tools/flashlight/turn_off";

        private void PlayToggleSound(bool isOn)
        {
            string eventPath = isOn ? FlashOn : FlashOff;

            RuntimeManager.PlayOneShot(eventPath, transform.position);
        }

        private void Update()
        {
            if (_lightGO != null && Conf.ToggleKey() != KeyCode.None && Input.GetKeyDown(Conf.ToggleKey()))
            {
                _isOn = !_isOn;
                _lightGO.SetActive(_isOn);
                PlayToggleSound(_isOn);
                PluginLogger.LogInfo($"Toggled flashlight: {(_isOn ? "ON" : "OFF")}");
            }
        }

        public void SetRotateX(float x)
        {
            if (_lightGO == null)
                return;

            Vector3 rot = _lightGO.transform.localEulerAngles;
            rot.x = x;
            _lightGO.transform.localEulerAngles = rot;
        }

        public void SetRotateY(float y)
        {
            if (_lightGO == null)
                return;

            Vector3 rot = _lightGO.transform.localEulerAngles;
            rot.y = y;
            _lightGO.transform.localEulerAngles = rot;
        }

        public void SetOffsetZ(float z)
        {
            if (_lightGO == null)
                return;

            Vector3 pos = _lightGO.transform.localPosition;
            pos.z = z;
            _lightGO.transform.localPosition = pos;
        }

        public void SetSpotAngle(float angle)
        {
            if (_light == null)
                return;

            _light.spotAngle = angle;
        }

        public void SetIntensity(float intensity)
        {
            if (_light == null)
                return;

            _light.intensity = intensity;
        }
        public void SetRange(float range)
        {
            if (_light == null)
                return;

            _light.range = range;
        }

        public void ApplyTransform()
        {
            if (_lightGO == null)
                return;

            // base = camera
            _lightGO.transform.position = transform.position;
            _lightGO.transform.rotation = transform.rotation;

            // apply your offsets (same meaning as before)
            _lightGO.transform.rotation *= Quaternion.Euler(
                Conf.LightRotateX(),  // pitch
                Conf.LightRotateY(),  // yaw
                0f
            );

            // push forward (CRITICAL)
            _lightGO.transform.position += _lightGO.transform.forward * Conf.OffsetZ();
            _lightGO.transform.position += _lightGO.transform.up * Conf.OffsetY();
            _lightGO.transform.position += _lightGO.transform.right * Conf.OffsetX();
        }

        private static Color ColorFromHSV(float h, float s, float v)
        {
            h = Mathf.Repeat(h, 360f) / 360f;

            int i = Mathf.FloorToInt(h * 6f);
            float f = h * 6f - i;

            v = Mathf.Clamp01(v);
            s = Mathf.Clamp01(s);

            float p = v * (1f - s);
            float q = v * (1f - f * s);
            float t = v * (1f - (1f - f) * s);

            return i switch
            {
                0 => new Color(v, t, p),
                1 => new Color(q, v, p),
                2 => new Color(p, v, t),
                3 => new Color(p, q, v),
                4 => new Color(t, p, v),
                _ => new Color(v, p, q),
            };
        }

        public void ApplyColor()
        {
            if (_light == null)
                return;

            _light.color = ColorFromHSV(
                Conf.Hue(),
                Conf.Saturation(),
                1f // brightness handled by intensity already
            );
        }

        public void RefreshAllSettings()
        {
            if (_lightGO == null || _light == null)
                return;

            ApplyTransform();

            SetSpotAngle(Conf.SpotAngle());
            SetIntensity(Conf.Intensity());
            SetRange(Conf.Range());
            ApplyColor();
        }
    }
}