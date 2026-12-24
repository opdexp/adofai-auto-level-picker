using System;
using System.Reflection;
using UnityEngine;
using UnityModManagerNet;

namespace AutoLevelPicker
{
    /// <summary>
    /// Watches the configured key while the game is running.
    /// In the level editor it does what Ctrl+O does; in the main menu, splash screen and
    /// Custom Levels screen it enters the editor scene and then opens the level picker.
    /// </summary>
    public class AutoLevelPickerBehaviour : MonoBehaviour
    {
        private const float RetriggerCooldownSeconds = 0.4f;
        private const float PendingTimeoutSeconds = 15f;
        private const float EditorReadyDelaySeconds = 0.5f;

        private UnityModManager.ModEntry modEntry;
        private FieldInfo showingPopupField;
        private float lastTriggerTime = float.NegativeInfinity;
        private bool guardErrorLogged;
        private bool openErrorLogged;

        // Menu -> editor transition state.
        private bool pendingEnterEditor;
        private bool pendingOpenLevelDialog;
        private float pendingDeadline;
        private float editorReadyAt;

        internal void Init(UnityModManager.ModEntry entry)
        {
            modEntry = entry;

            // Vanilla Ctrl+O is ignored while a popup is open; mirror that.
            showingPopupField = typeof(scnEditor).GetField(
                "showingPopup",
                BindingFlags.Instance | BindingFlags.NonPublic);
        }

        private void Update()
        {
            PluginSettings config = Main.Config;
            KeyBinding binding = config != null ? config.TriggerKey : null;

            bool keyPressed = binding != null
                && binding.keyCode != KeyCode.None
                && Input.GetKeyDown(binding.keyCode)
                && !AnyModifierHeld()
                && Time.unscaledTime - lastTriggerTime >= RetriggerCooldownSeconds
                && !IsUmmWindowOpen();

            if (keyPressed)
            {
                if (!TryHandleEditorTrigger())
                {
                    TryHandleMenuTrigger();
                }
            }

            ProcessPendingEditorEntry();
        }

        /// <summary>
        /// Existing behaviour: while editing a level, F1 is Ctrl+O.
        /// Returns true when the current scene is the editor, even if a guard skipped the action.
        /// </summary>
        private bool TryHandleEditorTrigger()
        {
            if (ADOBase.sceneName != "scnEditor")
            {
                return false;
            }

            scnEditor editor = scnEditor.instance;
            if (editor == null)
            {
                return false;
            }

            try
            {
                if (!editor.isActiveAndEnabled)
                {
                    return false;
                }

                // Play-test: consume the key but do nothing.
                if (editor.playMode)
                {
                    return true;
                }

                // Typing in a text field: consume the key but do nothing.
                if (editor.userIsEditingAnInputField)
                {
                    return true;
                }

                // Same panels that block the vanilla keyboard shortcuts.
                if (editor.prefsContainer != null && editor.prefsContainer.gameObject.activeSelf)
                {
                    return true;
                }

                if (editor.particleEditorContainer != null && editor.particleEditorContainer.gameObject.activeSelf)
                {
                    return true;
                }

                if (IsPopupOpen(editor))
                {
                    return true;
                }
            }
            catch (Exception e)
            {
                LogOnce(ref guardErrorLogged, "Editor state check failed; trigger skipped.", e);
                return true;
            }

            lastTriggerTime = Time.unscaledTime;
            ClearPending();
            OpenLevelPicker(editor);
            return true;
        }

        /// <summary>
        /// New behaviour: in the main menu (level select), splash screen or Custom Levels
        /// screen, enter the editor scene. The splash screen has its own automatic
        /// transition to the level select, so there we wait for it before entering.
        /// </summary>
        private bool TryHandleMenuTrigger()
        {
            string scene = ADOBase.sceneName;
            bool mainMenu = scene == "scnLevelSelect" || scnLevelSelect.instance != null;
            bool customLevels = scene == "scnCLS" || scnCLS.instance != null;
            bool splash = scene == "scnSplash";

            if (!mainMenu && !customLevels && !splash)
            {
                return false;
            }

            lastTriggerTime = Time.unscaledTime;
            pendingEnterEditor = true;
            pendingOpenLevelDialog = false;
            editorReadyAt = 0f;
            pendingDeadline = Time.unscaledTime + PendingTimeoutSeconds;

            if (mainMenu || customLevels)
            {
                RequestEditorScene();
            }

            // On the splash screen: wait for the splash's own GoToLevelSelect() to run,
            // then ProcessPendingEditorEntry() will enter the editor from the level select.
            return true;
        }

        private void RequestEditorScene()
        {
            if (ADOBase.controller == null)
            {
                return;
            }

            try
            {
                // Exactly what the game's hidden Ctrl+Shift+E shortcut does in the level select.
                ADOBase.controller.PortalTravelAction(Portal.EditorScene);
                pendingEnterEditor = false;
                pendingOpenLevelDialog = true;
                editorReadyAt = 0f;
                pendingDeadline = Time.unscaledTime + PendingTimeoutSeconds;
            }
            catch (Exception e)
            {
                LogOnce(ref openErrorLogged, "Entering the editor failed.", e);
                ClearPending();
            }
        }

        private void ProcessPendingEditorEntry()
        {
            if (!pendingEnterEditor && !pendingOpenLevelDialog)
            {
                return;
            }

            if (Time.unscaledTime > pendingDeadline)
            {
                ClearPending();
                return;
            }

            string scene = ADOBase.sceneName;

            if (pendingEnterEditor)
            {
                if (scene == "scnSplash")
                {
                    // Wait for the splash screen to finish its own transition.
                }
                else if (scene == "scnLevelSelect" || scnLevelSelect.instance != null
                    || scene == "scnCLS" || scnCLS.instance != null)
                {
                    RequestEditorScene();
                }
                else if (scene == "scnEditor")
                {
                    // Scene is loaded; wait until scnEditor.instance appears and Start() has run.
                    if (scnEditor.instance != null)
                    {
                        pendingEnterEditor = false;
                        pendingOpenLevelDialog = true;
                        editorReadyAt = 0f;
                        pendingDeadline = Time.unscaledTime + PendingTimeoutSeconds;
                    }
                }
                else
                {
                    ClearPending();
                }

                return;
            }

            if (pendingOpenLevelDialog)
            {
                if (scene != "scnEditor")
                {
                    if (scene == "scnGame" || scene == "scnCalibration" || scene == "scnIntro")
                    {
                        ClearPending();
                    }

                    return;
                }

                scnEditor editor = scnEditor.instance;
                if (editor == null || !editor.isActiveAndEnabled)
                {
                    return;
                }

                try
                {
                    if (editor.playMode || editor.userIsEditingAnInputField)
                    {
                        return;
                    }

                    if (editor.prefsContainer != null && editor.prefsContainer.gameObject.activeSelf)
                    {
                        return;
                    }

                    if (editor.particleEditorContainer != null && editor.particleEditorContainer.gameObject.activeSelf)
                    {
                        return;
                    }

                    if (IsPopupOpen(editor))
                    {
                        return;
                    }
                }
                catch (Exception e)
                {
                    // scnEditor.Start() may not have run yet (eventSystem is assigned there).
                    LogOnce(ref guardErrorLogged, "Editor is not ready yet; delaying the level picker.", e);
                    return;
                }

                if (editorReadyAt == 0f)
                {
                    editorReadyAt = Time.unscaledTime;
                    return;
                }

                if (Time.unscaledTime - editorReadyAt < EditorReadyDelaySeconds)
                {
                    return;
                }

                ClearPending();
                OpenLevelPicker(editor);
            }
        }

        private void OpenLevelPicker(scnEditor editor)
        {
            try
            {
                // Exactly what OpenLevelEditorAction (Ctrl+O) does in the current game build.
                editor.DeselectAnyUIGameObject();
                editor.OpenLevel();
            }
            catch (Exception e)
            {
                LogOnce(ref openErrorLogged, "Opening the level picker failed.", e);
            }
        }

        private static bool IsUmmWindowOpen()
        {
            UnityModManager.UI ui = UnityModManager.UI.Instance;
            return ui != null && ui.Opened;
        }

        private static bool AnyModifierHeld()
        {
            return Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)
                || Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)
                || Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);
        }

        private bool IsPopupOpen(scnEditor editor)
        {
            if (showingPopupField == null)
            {
                return false;
            }

            object value = showingPopupField.GetValue(editor);
            return value is bool showing && showing;
        }

        private void ClearPending()
        {
            pendingEnterEditor = false;
            pendingOpenLevelDialog = false;
            editorReadyAt = 0f;
        }

        private void LogOnce(ref bool alreadyLogged, string message, Exception e)
        {
            if (alreadyLogged)
            {
                return;
            }

            alreadyLogged = true;
            if (modEntry != null)
            {
                modEntry.Logger.LogException(message, e);
            }
        }
    }
}
