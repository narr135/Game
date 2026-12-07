using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RebindMenuUI : MonoBehaviour
{
    private const float ConfirmWindow = 3f;

    [Header("Prefab + Container")]
    [SerializeField] private RebindRowUI rowPrefab;
    [SerializeField] private Transform rowContainer;

    [Header("Buttons")]
    [SerializeField] private Button resetAllButton;
    [SerializeField] private Button backButton;
    [SerializeField] private GameObject pauseMenuPanel;

    private readonly List<RebindRowUI> spawnedRows = new List<RebindRowUI>();

    private TextMeshProUGUI resetLabel;
    private string resetDefaultText;
    private bool confirmReset;
    private float confirmDeadline;

    private void Awake()
    {
        if (resetAllButton != null)
        {
            resetLabel = resetAllButton.GetComponentInChildren<TextMeshProUGUI>();
            resetDefaultText = resetLabel != null ? resetLabel.text : "Reset All";
            resetAllButton.onClick.AddListener(OnResetAllClicked);
        }

        if (backButton != null)
            backButton.onClick.AddListener(OnBackClicked);
    }

    private void OnEnable()
    {
        ResetConfirmation();

        if (InputRebinder.Instance != null)
            InputRebinder.Instance.OnRebindsChanged += RefreshAllRows;

        BuildRowsIfNeeded();
        RefreshAllRows();
    }

    private void OnDisable()
    {
        ResetConfirmation();

        if (InputRebinder.Instance != null)
            InputRebinder.Instance.OnRebindsChanged -= RefreshAllRows;
    }

    private void Update()
    {
        if (!confirmReset || Time.unscaledTime < confirmDeadline)
            return;

        ResetConfirmation();
    }

    private void BuildRowsIfNeeded()
    {
        if (spawnedRows.Count > 0) return;

        foreach (var def in BindingCatalog.RebindRows)
        {
            var row = Instantiate(rowPrefab, rowContainer);
            row.Setup(def.Map, def.Action, def.Index, def.Label);
            spawnedRows.Add(row);
        }
    }

    public void RefreshAllRows()
    {
        foreach (var row in spawnedRows)
        {
            if (row != null) row.RefreshLabel();
        }
    }

    private void OnResetAllClicked()
    {
        if (!confirmReset)
        {
            GameAudio.Instance?.Play(Sfx.UiClick);
            confirmReset = true;
            confirmDeadline = Time.unscaledTime + ConfirmWindow;
            if (resetLabel != null) resetLabel.text = "Confirm?";
            return;
        }

        GameAudio.Instance?.Play(Sfx.Confirm);
        ResetConfirmation();

        if (InputRebinder.Instance != null)
            InputRebinder.Instance.ResetAllBindings();
    }

    private void ResetConfirmation()
    {
        confirmReset = false;
        if (resetLabel != null) resetLabel.text = resetDefaultText;
    }

    private void OnBackClicked()
    {
        GameAudio.Instance?.Play(Sfx.UiClick);
        ResetConfirmation();

        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(true);
        gameObject.SetActive(false);

        if (EventSystem.current != null && pauseMenuPanel != null)
        {
            var first = pauseMenuPanel.GetComponentInChildren<Selectable>(false);
            if (first != null)
                EventSystem.current.SetSelectedGameObject(first.gameObject);
        }
    }
}
