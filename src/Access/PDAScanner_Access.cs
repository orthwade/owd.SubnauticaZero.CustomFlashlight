// using HarmonyLib;
// using System.Collections.Generic;
// using System.Reflection;

// namespace owd.SubnauticaZero.CustomFlashlight.Access
// {
//     public static class PDAScanner_Access
//     {
//         private static readonly AccessTools.FieldRef<HashSet<TechType>> completeRef =
//             AccessTools.StaticFieldRefAccess<HashSet<TechType>>(
//                 AccessTools.Field(typeof(PDAScanner), "complete")
//             );

//         private static readonly AccessTools.FieldRef<Dictionary<TechType, PDAScanner.EntryData>> mappingRef =
//             AccessTools.StaticFieldRefAccess<Dictionary<TechType, PDAScanner.EntryData>>(
//                 AccessTools.Field(typeof(PDAScanner), "mapping")
//             );

//         public static HashSet<TechType>? GetComplete()
//         {
//             return completeRef();
//         }

//         public static Dictionary<TechType, PDAScanner.EntryData>? GetMapping()
//         {
//             return mappingRef();
//         }
//     }
// }