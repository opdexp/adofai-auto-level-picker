using System;
using HarmonyLib;
using UnityEngine;
using UnityModManagerNet;

namespace AutoLevelPicker
{
    /// <summary>
    /// UMM entry point. Keeps a single persistent behaviour alive for the whole session.
    /// </summary>
    public static class Main
    {
        internal static UnityModManager.ModEntry ModEntry;
        internal static PluginSettings Config;
        internal static GameObject Host;
        internal static AutoLevelPickerBehaviour Behaviour;
        internal static Harmony HarmonyInstance;

        public static bool Load(UnityModManager.ModEntry modEntry)
        {
            ModEntry = modEntry;

            try
            {
                Config = UnityModManager.ModSettings.Load<PluginSettings>(modEntry);
                Config.Normalize();
            }
            catch (Exception e)
            {
                modEntry.Logger.LogException("Could not read Settings.xml; falling back to defaults.", e);
                Config = new PluginSettings();
                Config.Normalize();
            }

            if (Host != null)
            {
                UnityEngine.Object.Destroy(Host);
            }

            try
            {
                HarmonyInstance = new Harmony("AutoLevelPicker");
                HarmonyInstance.PatchAll(typeof(Main).Assembly);
            }
            catch (Exception e)
            {
                modEntry.Logger.LogException(
                    "Could not apply the auto-lock patch; the rest of the mod will still work.",
                    e);

                if (HarmonyInstance != null)
                {
                    try
                    {
                        HarmonyInstance.UnpatchAll(HarmonyInstance.Id);
                    }
                    catch
                    {
                        // Ignore cleanup failures.
                    }
                }

                HarmonyInstance = null;
            }

            Host = new GameObject("AutoLevelPicker");
            UnityEngine.Object.DontDestroyOnLoad(Host);
            Behaviour = Host.AddComponent<AutoLevelPickerBehaviour>();
            Behaviour.Init(modEntry);

            modEntry.OnGUI = OnGUI;
            modEntry.OnSaveGUI = OnSaveGUI;
            modEntry.OnToggle = OnToggle;
            modEntry.OnUnload = OnUnload;

            modEntry.Logger.Log(
                "Loaded. Trigger key: " + Config.TriggerKey
                + "; auto-lock opened charts: " + (Config.AutoLockOnOpen ? "on" : "off") + ".");
            return true;
        }

        private static void OnGUI(UnityModManager.ModEntry modEntry)
        {
            UnityModManager.UI.DrawFields(
                ref Config,
                modEntry,
                DrawFieldMask.OnlyDrawAttr,
                OnSettingsChanged);
        }

        private static void OnSettingsChanged()
        {
            try
            {
                Config.Normalize();
                Config.Save(ModEntry);
            }
            catch (Exception e)
            {
                ModEntry.Logger.LogException("Could not save settings.", e);
            }
        }

        private static void OnSaveGUI(UnityModManager.ModEntry modEntry)
        {
            try
            {
                Config.Normalize();
                Config.Save(modEntry);
            }
            catch (Exception e)
            {
                modEntry.Logger.LogException("Could not save settings.", e);
            }
        }

        private static bool OnToggle(UnityModManager.ModEntry modEntry, bool value)
        {
            if (Behaviour != null)
            {
                Behaviour.enabled = value;
            }

            return true;
        }

        private static bool OnUnload(UnityModManager.ModEntry modEntry)
        {
            if (HarmonyInstance != null)
            {
                try
                {
                    HarmonyInstance.UnpatchAll(HarmonyInstance.Id);
                }
                catch
                {
                    // Ignore cleanup failures.
                }

                HarmonyInstance = null;
            }

            if (Host != null)
            {
                UnityEngine.Object.Destroy(Host);
            }

            Host = null;
            Behaviour = null;
            return true;
        }
    }
}
