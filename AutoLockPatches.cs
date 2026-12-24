using System;
using HarmonyLib;

namespace AutoLevelPicker
{
    /// <summary>
    /// scnGame.LoadLevel is called by scnEditor.OpenLevelCo for every chart open
    /// (Open dialog, Open Recent, URL/zip, levelToOpenOnLoad). It is not called when
    /// creating a new blank level, so a postfix here locks exactly after a successful open.
    /// </summary>
    [HarmonyPatch(typeof(scnGame), nameof(scnGame.LoadLevel))]
    internal static class AutoLockOnChartOpenPatch
    {
        private static void Postfix(bool __result)
        {
            if (!__result)
            {
                return;
            }

            PluginSettings config = Main.Config;
            if (config == null || !config.AutoLockOnOpen)
            {
                return;
            }

            scnEditor editor = scnEditor.instance;
            if (editor == null || editor.playMode)
            {
                return;
            }

            try
            {
                // Same method the red padlock button calls.
                editor.LockPathEditing(true);
            }
            catch (Exception e)
            {
                if (Main.ModEntry != null)
                {
                    Main.ModEntry.Logger.LogException("Could not auto-lock the opened chart.", e);
                }
            }
        }
    }
}
