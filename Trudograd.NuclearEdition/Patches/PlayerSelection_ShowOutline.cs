using System;
using HarmonyLib;
using UnityEngine;

namespace Trudograd.NuclearEdition
{
    /// <summary>
    /// Changes the highlighting for locked doors and chests.
    /// </summary>
    [HarmonyPatch(typeof(PlayerSelection))]
    [HarmonyPatch("ShowOutline")]
    internal sealed class PlayerSelection_ShowOutline
    {
        static PlayerSelection_ShowOutline()
        {
            Debug.Log($"[{nameof(NuclearEdition)}] Apply patch: {nameof(PlayerSelection_ShowOutline)}");
        }
	    
        public const PlayerSelection.SelectionType Locked = (PlayerSelection.SelectionType)5;

        public static void Prefix(PlayerSelection __instance, EntityComponent entity, ref PlayerSelection.SelectionType type, Single intensity = 0f)
        {
            // Gray for empty containers/bodies and yellow for looted ones are handled by
            // the vanilla ShowOutline. Only add a dedicated SelectionType(5) for locked
            // containers/doors so they use the same outline + breathing intensity path.
            if (type != PlayerSelection.SelectionType.Select || entity == null)
                return;

            if (Game.World.Player.CharacterComponent.Character.Hallucinating.Level != ConditionLevel.Normal)
                return;

            if (entity is ChestComponent chestComponent)
            {
                if (chestComponent.chest != null && chestComponent.chest.lockLevel != 0)
                    type = Locked;
            }
            else if (entity is DoorComponent doorComponent)
            {
                if (doorComponent.door != null && doorComponent.door.lockLevel != 0)
                    type = Locked;
            }
        }
    }
}
