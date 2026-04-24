// using UnityEngine;
// namespace owd.SubnauticaZero.CustomFlashlight
// {
//     internal class FlashlightLightsParentWatcher : MonoBehaviour
//     {
//         private void OnEnable()
//         {
//             AdjustSpotlight.Do();
            
//             var t = CachedObjects.flashlightSpotlight;

//             if (t != null)
//                 t.gameObject.SetActive(true);
//         }

//         private void OnDisable()
//         {
//             var t = CachedObjects.flashlightSpotlight;

//             if (t != null)
//                 t.gameObject.SetActive(false);
//         }

//         private void OnDestroy()
//         {
//             var t = CachedObjects.flashlightSpotlight;

//             if (t != null)
//                 t.gameObject.SetActive(false);
//         }
//     }
// }