using UnityEngine;
using System.Collections.Generic;

public class CustomInitativePanel : MonoBehaviour
{
    [SerializeField] private CustomInitiativeUI CustomInitiativeUI_Prefab = default;
    [SerializeField] private GameObject toggleContainer;
    [SerializeField] private Transform container;

    private List<CustomInitiativeUI> activePanels = new List<CustomInitiativeUI>();

    private void Awake()
    {
        Manager_Initative.OnCustomInitiativeRequest += OnCustomInitiativeRequest;
    }

    private void OnDestroy()
    {
        Manager_Initative.OnCustomInitiativeRequest -= OnCustomInitiativeRequest;
    }

    private void OnCustomInitiativeRequest(List<Initiative_Record> records)
    {
        activePanels.ForEach(ap => Destroy(ap.gameObject));
        activePanels.Clear();

        toggleContainer.SetActive(true);

        foreach (Initiative_Record record in records)
        {
            CustomInitiativeUI newUi = Instantiate(CustomInitiativeUI_Prefab, container);

            newUi.Setup(record);

            newUi.OnRemove += Remove;

            activePanels.Add(newUi);
        }
    }

    private void Remove(CustomInitiativeUI customInitiativeUI)
    {
        customInitiativeUI.OnRemove -= Remove;

        activePanels.Remove(customInitiativeUI);
        Destroy(customInitiativeUI.gameObject);

        if (activePanels.Count == 0)
        {
            toggleContainer.SetActive(false);
        }
    }
}
