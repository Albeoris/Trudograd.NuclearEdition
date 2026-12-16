using System;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Trudograd.NuclearEdition
{
    /// <summary>
    /// Enables tracking of the character while holding (vanilla) or toggling the
    /// "Move camera to the character" key, depending on Camera.ToggleFollow.
    /// </summary>
    [HarmonyPatch(typeof(PlayerControl))]
    [HarmonyPatch("get_" + nameof(PlayerControl.CameraAlwaysSnap))]
    internal sealed class PlayerSelection_GetCameraAlwaysSnap
    {
        private static Boolean _cameraFollowEnabled;
        private static Int32 _lastToggleFrame = -1;

        static PlayerSelection_GetCameraAlwaysSnap()
        {
            Debug.Log($"[{nameof(NuclearEdition)}] Apply patch: {nameof(PlayerSelection_GetCameraAlwaysSnap)}");
            SceneManager.sceneLoaded += (scene, mode) =>
            {
                _cameraFollowEnabled = false;
                _lastToggleFrame = -1;
            };
        }

        public static void Postfix(ref Boolean __result)
        {
            if (__result)
                return;

            if (Configuration.Camera.ToggleFollow)
            {
                if (InputManager.GetKeyDown(InputManager.Action.Cam2Player) && _lastToggleFrame != Time.frameCount)
                {
                    _lastToggleFrame = Time.frameCount;
                    _cameraFollowEnabled = !_cameraFollowEnabled;
                }

                if (_cameraFollowEnabled)
                    __result = true;
            }
            else if (InputManager.GetKey(InputManager.Action.Cam2Player))
            {
                __result = true;
            }
        }
    }
}
