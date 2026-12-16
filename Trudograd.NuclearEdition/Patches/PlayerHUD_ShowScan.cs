using System;
using HarmonyLib;
using UnityEngine;

namespace Trudograd.NuclearEdition
{
    /// <summary>
    /// Scales the scanner wave ring brightness. The wave alpha flows through
    /// PlayerHUD.ShowScan -> ScanEffect.WaveAlpha -> material _FadeOut.
    /// </summary>
    [HarmonyPatch(typeof(PlayerHUD), nameof(PlayerHUD.ShowScan))]
    internal sealed class PlayerHUD_ShowScan
    {
        static PlayerHUD_ShowScan()
        {
            Debug.Log($"[{nameof(NuclearEdition)}] Apply patch: {nameof(PlayerHUD_ShowScan)}");
        }

        public static Boolean Prefix(PlayerHUD __instance, ref Single waveAlpha)
        {
            Int32 brightness = Configuration.Scanner.WaveBrightness;
            if (brightness == 10)
                return HarmonyPrefixResult.CallOriginal;

            if (brightness <= 0)
            {
                __instance.HideScan();
                return HarmonyPrefixResult.SkipOriginal;
            }

            waveAlpha *= brightness / 10.0f;
            return HarmonyPrefixResult.CallOriginal;
        }
    }
}
