using System;
using System.Reflection;
using UnityEngine;

namespace Trudograd.NuclearEdition
{
    /// <summary>
    /// Implements the logic for automatically opening locked objects like doors and chests.
    /// </summary>
    internal static class LockerComponentOpener
    {
        private static readonly FieldInfo SelectionModeField =
            typeof(PlayerSelection).GetField("_mode", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo SelectionHighlightField =
            typeof(PlayerSelection).GetField("_highlightLoot", BindingFlags.Instance | BindingFlags.NonPublic);

        private static Boolean IsHighlightActive()
        {
            if (InputManager.GetKey(InputManager.Action.Highlight))
                return true;

            try
            {
                var selection = Game.World?.Player?.Selection;
                if (selection == null)
                    return false;

                if (SelectionHighlightField?.GetValue(selection) is Boolean highlight && !highlight)
                    return false;

                if (SelectionModeField?.GetValue(selection) != null)
                {
                    Int32 mode = Convert.ToInt32(SelectionModeField.GetValue(selection));
                    // Mode.Scanner = 0, Mode.Highlighter = 1
                    return mode == 0 || mode == 1;
                }
            }
            catch
            {
                // Fall back to the original key check on unexpected game internals.
            }

            return false;
        }

        public static Boolean Open(LockerComponent lockerComponent, ItemProto lockerKey, CharacterComponent character)
        {
            if (!IsHighlightActive())
                return HarmonyPrefixResult.CallOriginal;

            if (!lockerComponent.gameObject.activeInHierarchy)
                return HarmonyPrefixResult.CallOriginal;

            if (character.Character.Hallucinating.Level != ConditionLevel.Normal)
                return HarmonyPrefixResult.CallOriginal;

            if (lockerComponent.locker.lockLevel == 0)
                return HarmonyPrefixResult.CallOriginal;

            Item? keyItem = null;
            if (lockerKey != null)
            {
                Item key = (Item) lockerKey.CreateEntity();
                keyItem = key;
                if (character.Character.HasItem(key))
                    return HarmonyPrefixResult.CallOriginal;
            }

            Int32 maxLockpick = character.Character.Stats.Lockpick;
            
            foreach (CharacterComponent teammate in Game.World.GetAllTeammates())
            {
                if (keyItem != null && teammate.Character.HasItem(keyItem))
                {
                    lockerComponent.Use(teammate);
                    return HarmonyPrefixResult.SkipOriginal;
                }

                Int32 teammateLockpick = teammate.Character.Stats.Lockpick;
                if (teammate.IsHuman() && teammate.Character.Hallucinating.Level == ConditionLevel.Normal && maxLockpick < teammateLockpick)
                {
                    character = teammate;
                    maxLockpick = teammateLockpick;
                }
            }

            character.Lockpick(lockerComponent);
            return HarmonyPrefixResult.SkipOriginal;
        }
    }
}
