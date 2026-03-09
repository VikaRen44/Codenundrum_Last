using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using UnityEngine.EventSystems;

public class SaveSlotRowUI : MonoBehaviour, IPointerClickHandler, ISubmitHandler
{
    [Header("UI")]
    public Button button;

    public TMP_Text slotNumberText;
    public TMP_Text playerNameText;
    public TMP_Text saveLabelText;
    public TMP_Text timeText;

    public RawImage thumbnail;

    [Header("Safety")]
    [Tooltip("Prevents double-trigger if both Button.onClick and PointerClick fire in the same frame.")]
    public bool debounceSameFrame = true;

    [Tooltip("Debug logs to verify whether the slot is receiving pointer/submit and whether the action is null.")]
    public bool debugClicks = false;

    // =========================================================
    // ✅ Controller Navigation Fix (NEW)
    // =========================================================
    [Header("Controller Navigation Fix (NEW)")]
    [Tooltip("Forces Button.navigation = Automatic (fixes many 'can't move selection' issues on spawned lists).")]
    public bool forceAutomaticNavigation = true;

    [Tooltip("If true, when slots spawn and nothing is selected, the first interactable slot will auto-select itself.")]
    public bool autoSelectIfNothingSelected = true;

    [Tooltip("Extra safety: if a parent CanvasGroup disables interaction, log it.")]
    public bool debugCanvasGroupBlocks = false;

    private Action _onClick;
    private bool _hooked;
    private int _lastInvokeFrame = -9999;

    // ensures only ONE row auto-selects per frame
    private static int s_lastAutoSelectFrame = -9999;

    private void Awake()
    {
        if (button == null)
            button = GetComponentInChildren<Button>(true);

        HookButtonOnce();
        ApplyNavigationSettings();
    }

    private void OnEnable()
    {
        HookButtonOnce();
        ApplyNavigationSettings();

        // If these rows appear and EventSystem has no selection, take focus.
        TryAutoSelectIfNeeded();
    }

    // =========================================================
    // Hooking
    // =========================================================
    private void HookButtonOnce()
    {
        if (_hooked) return;
        if (button == null) return;

        // Add ONE listener that always calls the current Action reference
        button.onClick.AddListener(InvokeActionSafe);
        _hooked = true;
    }

    // =========================================================
    // ✅ Navigation setup
    // =========================================================
    private void ApplyNavigationSettings()
    {
        if (!forceAutomaticNavigation) return;
        if (button == null) return;

        var nav = button.navigation;
        nav.mode = Navigation.Mode.Automatic;
        nav.wrapAround = false;
        button.navigation = nav;
    }

    private void TryAutoSelectIfNeeded()
    {
        if (!autoSelectIfNothingSelected) return;
        if (button == null) return;
        if (!button.gameObject.activeInHierarchy) return;
        if (!button.IsInteractable()) return;

        // prevent multiple rows fighting in the same frame
        int f = Time.frameCount;
        if (s_lastAutoSelectFrame == f) return;

        var es = EventSystem.current;
        if (es == null) return;

        // If something is already selected, don't steal focus.
        if (es.currentSelectedGameObject != null) return;

        // Optional debug: detect if a parent CanvasGroup blocks interaction
        if (debugCanvasGroupBlocks)
        {
            var groups = GetComponentsInParent<CanvasGroup>(true);
            for (int i = 0; i < groups.Length; i++)
            {
                if (groups[i] == null) continue;
                if (!groups[i].interactable || !groups[i].blocksRaycasts)
                {
                    Debug.LogWarning($"[SaveSlotRowUI] '{name}' parent CanvasGroup may be blocking interaction (interactable={groups[i].interactable}, blocksRaycasts={groups[i].blocksRaycasts}).", groups[i]);
                    break;
                }
            }
        }

        s_lastAutoSelectFrame = f;

        if (debugClicks)
            Debug.Log($"[SaveSlotRowUI] '{name}' auto-selecting because EventSystem selection is null.");

        es.SetSelectedGameObject(null);
        es.SetSelectedGameObject(button.gameObject);
    }

    // =========================================================
    // Robust invocation (shared by Button + Pointer + Submit)
    // =========================================================
    private void InvokeActionSafe()
    {
        // Respect interactable state the same way Button would
        if (button != null && !button.IsInteractable())
        {
            if (debugClicks) Debug.Log($"[SaveSlotRowUI] '{name}' click ignored (button not interactable).");
            return;
        }

        if (debounceSameFrame)
        {
            int f = Time.frameCount;
            if (_lastInvokeFrame == f)
            {
                if (debugClicks) Debug.Log($"[SaveSlotRowUI] '{name}' click debounced (same frame).");
                return;
            }
            _lastInvokeFrame = f;
        }

        if (debugClicks)
            Debug.Log($"[SaveSlotRowUI] '{name}' InvokeActionSafe() actionNull={_onClick == null}");

        _onClick?.Invoke();
    }

    // =========================================================
    // Mouse path
    // =========================================================
    public void OnPointerClick(PointerEventData eventData)
    {
        // Only respond to left click
        if (eventData != null && eventData.button != PointerEventData.InputButton.Left)
            return;

        if (debugClicks)
            Debug.Log($"[SaveSlotRowUI] '{name}' OnPointerClick()");

        InvokeActionSafe();
    }

    // =========================================================
    // Keyboard/Gamepad submit path
    // =========================================================
    public void OnSubmit(BaseEventData eventData)
    {
        if (debugClicks)
            Debug.Log($"[SaveSlotRowUI] '{name}' OnSubmit()");

        InvokeActionSafe();
    }

    // =========================================================
    // Binding
    // =========================================================
    public void Bind(int slotIndex, SaveData data, bool clickable)
    {
        if (slotNumberText) slotNumberText.text = slotIndex.ToString();

        if (data == null)
        {
            if (playerNameText) playerNameText.text = "(Empty)";
            if (saveLabelText) saveLabelText.text = "";
            if (timeText) timeText.text = "";
            if (thumbnail) thumbnail.texture = null;
        }
        else
        {
            if (playerNameText) playerNameText.text = string.IsNullOrEmpty(data.playerName) ? "(No Name)" : data.playerName;
            if (saveLabelText) saveLabelText.text = data.saveLabel;

            if (timeText)
            {
                var dt = DateTimeOffset.FromUnixTimeSeconds(data.realWorldUnixSeconds).LocalDateTime;
                timeText.text = dt.ToString("yyyy-MM-dd HH:mm");
            }

            if (thumbnail)
            {
                var tex = SaveSystem.LoadThumbnail(slotIndex);
                thumbnail.texture = tex;
            }
        }

        if (button) button.interactable = clickable;

        // ✅ In case prefab nav got reset / button got recreated
        ApplyNavigationSettings();

        // ✅ If list just finished binding and nothing is selected, grab focus
        TryAutoSelectIfNeeded();
    }

    public void SetOnClick(Action action)
    {
        _onClick = action;

        if (debugClicks)
            Debug.Log($"[SaveSlotRowUI] '{name}' SetOnClick() actionNull={_onClick == null}");
    }
}