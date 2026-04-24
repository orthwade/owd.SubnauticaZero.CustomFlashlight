// using UnityEngine;

// namespace owd.SubnauticaZero.CustomFlashlight
// {
//     public class HandOffsetController : MonoBehaviour
//     {
//         void LateUpdate()
//         {
//             if (!Conf.IsEnabled())
//                 return;

//             Vector3 offset = new Vector3(
//                 Conf.OffsetX(),
//                 Conf.OffsetY(),
//                 Conf.OffsetZ()
//             );

//             transform.localPosition = offset;
//         }
//     }
// }