using UnityEngine;
using UnityModManagerNet;

namespace AutoLevelPicker
{
    /// <summary>
    /// Saved to Mods/AutoLevelPicker/Settings.xml by UMM.
    /// </summary>
    public class PluginSettings : UnityModManager.ModSettings
    {
        [Draw(
            "Trigger key",
            DrawType.KeyBindingNoMod,
            Tooltip = "In the level editor: acts as Ctrl+O. In the main menu, splash screen, or Custom Levels: enters the editor and opens the level picker. Default: F1.")]
        public KeyBinding TriggerKey = new KeyBinding { keyCode = KeyCode.F1 };

        [Draw(
            "Auto-lock opened charts",
            Tooltip = "After a chart file is successfully opened, enable the editor's path-edit lock automatically. New blank levels and failed loads are not locked. Default: on.")]
        public bool AutoLockOnOpen = true;

        public override void Save(UnityModManager.ModEntry modEntry)
        {
            Normalize();
            Save(this, modEntry);
        }

        /// <summary>
        /// Modifier keys make no sense as a standalone trigger, and stray modifiers from
        /// UMM's capture window must never leak into the stored binding.
        /// </summary>
        public void Normalize()
        {
            if (TriggerKey == null)
            {
                TriggerKey = new KeyBinding();
            }

            TriggerKey.modifiers = 0;

            if (TriggerKey.keyCode == KeyCode.None || IsModifierKey(TriggerKey.keyCode))
            {
                if (TriggerKey.keyCode != KeyCode.None && Main.ModEntry != null)
                {
                    Main.ModEntry.Logger.Warning(
                        TriggerKey.keyCode + " cannot be used as the trigger key; reset to F1.");
                }

                TriggerKey.keyCode = KeyCode.F1;
                TriggerKey.modifiers = 0;
            }
        }

        private static bool IsModifierKey(KeyCode key)
        {
            switch (key)
            {
                case KeyCode.LeftShift:
                case KeyCode.RightShift:
                case KeyCode.LeftControl:
                case KeyCode.RightControl:
                case KeyCode.LeftAlt:
                case KeyCode.RightAlt:
                case KeyCode.LeftCommand:
                case KeyCode.RightCommand:
                case KeyCode.AltGr:
                    return true;
                default:
                    return false;
            }
        }
    }
}
