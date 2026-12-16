using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace Trudograd.NuclearEdition
{
    /// <summary>
    /// Mutes the scanner's looping beep. StatusHUD.Invalidate() calls
    /// CharacterComponent.PlaySound(scanner.Clip, _scannerAudioVolume, CharacterLoop)
    /// every frame while a scanner is equipped.
    /// </summary>
    [HarmonyPatch(typeof(CharacterComponent), nameof(CharacterComponent.PlaySound))]
    internal sealed class CharacterComponent_PlaySound
    {
        private static readonly FieldInfo ScannerField =
            typeof(StatusHUD).GetField("_scanner", BindingFlags.Instance | BindingFlags.NonPublic);

        private static StatusHUD? _statusHud;

        static CharacterComponent_PlaySound()
        {
            Debug.Log($"[{nameof(NuclearEdition)}] Apply patch: {nameof(CharacterComponent_PlaySound)}");
        }

        public static Boolean Prefix(CharacterComponent __instance, AudioClip sound, Single volume,
            CharacterComponent.AudioSourceType type, ref AudioSource __result)
        {
            if (!Configuration.Scanner.MuteSound || sound == null || type != CharacterComponent.AudioSourceType.CharacterLoop)
                return HarmonyPrefixResult.CallOriginal;

            if (_statusHud == null)
                _statusHud = UnityEngine.Object.FindObjectOfType<StatusHUD>();
            if (_statusHud == null)
                return HarmonyPrefixResult.CallOriginal;

            var scanner = ScannerField?.GetValue(_statusHud) as ScannerProto;
            if (scanner == null || scanner.Clip == null || sound != scanner.Clip)
                return HarmonyPrefixResult.CallOriginal;

            // Stop the already-playing loop and suppress this frame's PlaySound call.
            var audioSources = typeof(CharacterComponent)
                .GetField("_audioSource", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(__instance) as AudioSource[];
            const Int32 CharacterLoopIndex = 1;
            if (audioSources != null && audioSources.Length > CharacterLoopIndex)
                audioSources[CharacterLoopIndex]?.Stop();

            __result = null!;
            return HarmonyPrefixResult.SkipOriginal;
        }
    }
}
