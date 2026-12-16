using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace Trudograd.NuclearEdition
{
    /// <summary>
    /// While the normal Alt highlight mode (Mode.Highlighter) is active, pretend the
    /// scanner is not equipped. StatusHUD.Invalidate() then calls SetScanner(false)
    /// and StopLoopSound(), so the scanner beep also stops and does not restart until
    /// the highlight mode is closed and the game returns to scanner mode.
    /// </summary>
    [HarmonyPatch(typeof(StatusHUD), "HasScanner")]
    internal sealed class StatusHUD_HasScanner
    {
        private static readonly FieldInfo SelectionModeField =
            typeof(PlayerSelection).GetField("_mode", BindingFlags.Instance | BindingFlags.NonPublic);

        static StatusHUD_HasScanner()
        {
            Debug.Log($"[{nameof(NuclearEdition)}] Apply patch: {nameof(StatusHUD_HasScanner)}");
        }

        public static Boolean Prefix(ref Boolean __result)
        {
            try
            {
                var selection = Game.World?.Player?.Selection;
                if (selection != null && SelectionModeField?.GetValue(selection) != null)
                {
                    // Mode.Highlighter = 1. Scanner mode is 0, Idle is 2.
                    Int32 mode = Convert.ToInt32(SelectionModeField.GetValue(selection));
                    if (mode == 1)
                    {
                        __result = false;
                        return HarmonyPrefixResult.SkipOriginal;
                    }
                }
            }
            catch
            {
                // Ignore and use the original scanner state.
            }

            return HarmonyPrefixResult.CallOriginal;
        }
    }
}
