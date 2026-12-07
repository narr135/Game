using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class InputRebinder : MonoBehaviour
{
    public static InputRebinder Instance { get; private set; }

    [SerializeField] private InputActionAsset inputActions;

    [Header("UI Feedback")]
    [SerializeField] private GameObject rebindOverlay;
    [SerializeField] private TextMeshProUGUI rebindText;

    [Header("Settings")]
    [SerializeField] private string rebindsPrefsKey = "inputRebinds";

    public InputActionAsset Actions => inputActions;
    public bool IsRebinding => currentRebind != null;

    public event Action OnRebindsChanged;

    private InputActionRebindingExtensions.RebindingOperation currentRebind;
    private Coroutine messageRoutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (rebindOverlay != null) rebindOverlay.SetActive(false);
        LoadRebinds();
    }

    public void StartRebind(string mapName, string actionName, int bindingIndex)
    {
        var action = inputActions.FindActionMap(mapName)?.FindAction(actionName);
        if (action == null)
        {
            Debug.LogWarning($"Action not found: {mapName}/{actionName}");
            return;
        }

        currentRebind?.Cancel();
        HideOverlay();

        string playerName = mapName == "Player1" ? "Player 1"
            : mapName == "Player2" ? "Player 2"
            : mapName;

        if (rebindOverlay != null) rebindOverlay.SetActive(true);
        if (rebindText != null) rebindText.text = $"Press a key for {playerName}: {actionName}...";

        bool actionWasEnabled = action.enabled;
        string oldOverride = action.bindings[bindingIndex].overridePath;

        action.Disable();

        currentRebind = action.PerformInteractiveRebinding(bindingIndex)
            .WithControlsExcluding("<Mouse>/position")
            .WithControlsExcluding("<Mouse>/delta")
            .WithCancelingThrough("<Keyboard>/escape")
            .OnMatchWaitForAnother(0.1f)
            .OnComplete(op => FinishRebind(action, bindingIndex, op, true, actionWasEnabled, oldOverride))
            .OnCancel(op => FinishRebind(action, bindingIndex, op, false, actionWasEnabled, oldOverride))
            .Start();
    }

    public void CancelCurrentRebind()
    {
        currentRebind?.Cancel();
        if (currentRebind == null)
            HideOverlay();
    }

    private void FinishRebind(InputAction action, int bindingIndex,
                              InputActionRebindingExtensions.RebindingOperation operation,
                              bool success, bool actionWasEnabled, string oldOverride)
    {
        operation.Dispose();
        currentRebind = null;

        if (actionWasEnabled && !action.enabled)
            action.Enable();

        if (!success)
        {
            HideOverlay();
            return;
        }

        string conflictingOwner = FindConflict(action, bindingIndex);
        if (conflictingOwner != null)
        {
            RestoreBinding(action, bindingIndex, oldOverride);
            OnRebindsChanged?.Invoke();
            ShowMessage($"That key is already used by {conflictingOwner}.");
            return;
        }

        HideOverlay();
        SaveRebinds();
        OnRebindsChanged?.Invoke();
    }

    private string FindConflict(InputAction action, int bindingIndex)
    {
        if (inputActions == null)
            return null;

        var binding = action.bindings[bindingIndex];
        if (binding.isComposite)
            return null;

        string path = binding.effectivePath;
        if (string.IsNullOrEmpty(path))
            return null;

        foreach (var map in inputActions.actionMaps)
        {
            foreach (var other in map.actions)
            {
                for (int i = 0; i < other.bindings.Count; i++)
                {
                    if (ReferenceEquals(other, action) && i == bindingIndex)
                        continue;

                    var otherBinding = other.bindings[i];
                    if (otherBinding.isComposite || otherBinding.effectivePath != path)
                        continue;

                    return $"{map.name}/{other.name}";
                }
            }
        }

        return null;
    }

    private static void RestoreBinding(InputAction action, int bindingIndex, string oldOverride)
    {
        if (string.IsNullOrEmpty(oldOverride))
            action.RemoveBindingOverride(bindingIndex);
        else
            action.ApplyBindingOverride(bindingIndex, oldOverride);
    }

    private void ShowMessage(string message)
    {
        if (rebindOverlay != null) rebindOverlay.SetActive(true);
        if (rebindText != null) rebindText.text = message;

        if (messageRoutine != null)
            StopCoroutine(messageRoutine);

        messageRoutine = StartCoroutine(HideMessageAfterDelay());
    }

    private IEnumerator HideMessageAfterDelay()
    {
        yield return new WaitForSecondsRealtime(1.5f);
        messageRoutine = null;
        HideOverlay();
    }

    private void HideOverlay()
    {
        if (messageRoutine != null)
        {
            StopCoroutine(messageRoutine);
            messageRoutine = null;
        }

        if (rebindOverlay != null) rebindOverlay.SetActive(false);
    }

    public void SaveRebinds()
    {
        if (inputActions == null) return;
        string json = inputActions.SaveBindingOverridesAsJson();
        PlayerPrefs.SetString(rebindsPrefsKey, json);
        PlayerPrefs.Save();
        Debug.Log($"Saved overrides:\n{json}");
    }

    public void LoadRebinds()
    {
        if (inputActions == null) return;
        if (!PlayerPrefs.HasKey(rebindsPrefsKey)) return;

        string json = PlayerPrefs.GetString(rebindsPrefsKey);
        if (string.IsNullOrEmpty(json)) return;

        try
        {
            inputActions.LoadBindingOverridesFromJson(json);
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"Could not load saved input rebinds. Resetting them.\n{exception.Message}");
            inputActions.RemoveAllBindingOverrides();
            PlayerPrefs.DeleteKey(rebindsPrefsKey);
            PlayerPrefs.Save();
            return;
        }

        Debug.Log($"Loaded overrides:\n{json}");

        OnRebindsChanged?.Invoke();
    }

    public void ResetAllBindings()
    {
        if (inputActions == null) return;

        inputActions.RemoveAllBindingOverrides();
        PlayerPrefs.DeleteKey(rebindsPrefsKey);
        PlayerPrefs.Save();
        Debug.Log("All bindings reset to default.");

        OnRebindsChanged?.Invoke();
    }

    private static readonly Dictionary<string, string> ShortNames = new Dictionary<string, string>
    {
        { "Left Ctrl",     "L.Ctrl" },
        { "Right Ctrl",    "R.Ctrl" },
        { "Left Control",  "L.Ctrl" },
        { "Right Control", "R.Ctrl" },
        { "Left Shift",    "L.Shift" },
        { "Right Shift",   "R.Shift" },
        { "Left Alt",      "L.Alt" },
        { "Right Alt",     "R.Alt" },
        { "Left Arrow",    "Left" },
        { "Right Arrow",   "Right" },
        { "Up Arrow",      "Up" },
        { "Down Arrow",    "Down" },
        { "Page Up",       "PgUp" },
        { "Page Down",     "PgDn" },
        { "Backspace",     "Bksp" },
        { "Enter",         "Enter" },
        { "Numpad Enter",  "NumEnter" },
        { "Space",         "Space" },
    };

    public string GetBindingDisplay(string mapName, string actionName, int bindingIndex)
    {
        var action = inputActions?.FindActionMap(mapName)?.FindAction(actionName);
        if (action == null) return "?";

        string raw = action.GetBindingDisplayString(bindingIndex);

        int colon = raw.IndexOf(':');
        if (colon >= 0 && colon + 1 < raw.Length)
            raw = raw.Substring(colon + 1).Trim();

        return ShortNames.TryGetValue(raw, out var shortName) ? shortName : raw;
    }

    private void OnDestroy()
    {
        currentRebind?.Dispose();
        if (Instance == this) Instance = null;
    }
}
