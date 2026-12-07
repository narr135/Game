using System.Collections.Generic;
using UnityEngine;

public class PauseKeyGuideUI : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] private KeyGuideRowUI rowPrefab;

    [Header("Containers")]
    [SerializeField] private Transform player1Container;
    [SerializeField] private Transform player2Container;

    private readonly List<KeyGuideRowUI> allRows = new List<KeyGuideRowUI>();
    private bool built;

    private void OnEnable()
    {
        if (InputRebinder.Instance != null)
            InputRebinder.Instance.OnRebindsChanged += RefreshAll;

        BuildIfNeeded();
        RefreshAll();
    }

    private void OnDisable()
    {
        if (InputRebinder.Instance != null)
            InputRebinder.Instance.OnRebindsChanged -= RefreshAll;
    }

    private void BuildIfNeeded()
    {
        if (built) return;

        SpawnRows(BindingCatalog.Player1GuideRows, player1Container);
        SpawnRows(BindingCatalog.Player2GuideRows, player2Container);
        built = true;
    }

    private void SpawnRows(BindingRow[] defs, Transform parent)
    {
        foreach (var def in defs)
        {
            var row = Instantiate(rowPrefab, parent);
            row.Setup(def.Map, def.Action, def.Index, def.Label);
            allRows.Add(row);
        }
    }

    public void RefreshAll()
    {
        foreach (var r in allRows)
            if (r != null) r.RefreshLabel();
    }
}
