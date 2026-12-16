using System;
using HarmonyLib;
using UnityEngine;

namespace Trudograd.NuclearEdition
{
    /// <summary>
    /// The scanner computes outline brightness from PlayerSelection.GetLootCost().
    /// Locked containers/doors and non-container highlightable objects have cost 0,
    /// so the scanner would fade them out. Give them a positive scan weight instead.
    /// Empty unlocked containers keep cost 0 and stay undisplayed.
    /// </summary>
    [HarmonyPatch(typeof(PlayerSelection), "GetLootCost")]
    internal sealed class PlayerSelection_GetLootCost
    {
        static PlayerSelection_GetLootCost()
        {
            Debug.Log($"[{nameof(NuclearEdition)}] Apply patch: {nameof(PlayerSelection_GetLootCost)}");
        }

        public static void Postfix(EntityComponent entity, ref Int32 __result)
        {
            if (entity == null || __result != 0)
                return;

            if (entity is DoorComponent doorComponent)
            {
                if (doorComponent.door != null && doorComponent.door.lockLevel != 0)
                    __result = 100;
                return;
            }

            if (entity is ChestComponent chestComponent)
            {
                if (chestComponent.chest != null && chestComponent.chest.lockLevel != 0)
                    __result = 100;
                return;
            }

            if (entity is CharacterComponent)
                return;

            // Non-container highlightable objects (signs, statues, etc.) and zero-value items.
            if (entity is InteractiveComponent || entity is ItemComponent)
                __result = 100;
        }
    }
}
