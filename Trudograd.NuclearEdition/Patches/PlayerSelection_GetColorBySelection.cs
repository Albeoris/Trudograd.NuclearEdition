using System;
using HarmonyLib;
using UnityEngine;

namespace Trudograd.NuclearEdition
{
    /// <summary>
    /// Adds a dedicated SelectionType for locked containers/doors and returns its outline color.
    /// </summary>
    [HarmonyPatch(typeof(PlayerSelection))]
    [HarmonyPatch("GetColorBySelection")]
    internal sealed class PlayerSelection_GetColorBySelection
    {
        static PlayerSelection_GetColorBySelection()
        {
            Debug.Log($"[{nameof(NuclearEdition)}] Apply patch: {nameof(PlayerSelection_GetColorBySelection)}");
        }

        public static Boolean Prefix(PlayerSelection __instance, PlayerSelection.SelectionType type, ref Color __result)
        {
            if (type != PlayerSelection_ShowOutline.Locked)
                return HarmonyPrefixResult.CallOriginal;

            // Uses the same native selection color path as gray/yellow/green/red.
            // ShowOutline multiplies this color by the breathing intensity from Update.
            __result = new Color(0.78f, 0.36f, 1.0f, 1.0f);
            return HarmonyPrefixResult.SkipOriginal;
        }
    }
}
