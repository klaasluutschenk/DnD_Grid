using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class SpawnPanel : MonoBehaviour
{
    [SerializeField] private SpawnUI spawnUI_Prefab = default;
    [SerializeField] private Transform prefabContainer = default;
    [SerializeField] private Transform container = default;

    private List<SpawnUI> activeSpawnUIs = new List<SpawnUI>();
    private Tool_Spawning tool_Spawning;

    private void Awake()
    {
        Manager_Input_2.OnInitialized += OnInitialized;
        Manager_Initative.OnInitiativeRecordsUpdated += OnInitiativeRecordsUpdated;
    }

    private void OnDestroy()
    {
        Manager_Input_2.OnInitialized -= OnInitialized;
        Manager_Initative.OnInitiativeRecordsUpdated -= OnInitiativeRecordsUpdated;

        RemoveUI();

        if (tool_Spawning == null)
        {
            return;
        }

        tool_Spawning.OnEntered -= OnEntered;
        tool_Spawning.OnExited -= OnExited;
    }

    private void OnInitialized()
    {
        tool_Spawning = Manager_Input_2.Instance.Tool_Spawning;

        tool_Spawning.OnEntered += OnEntered;
        tool_Spawning.OnExited += OnExited;

        SpawnUI();
    }

    private void SpawnUI()
    {
        foreach (Character character in Manager_Encounter.Instance.CombatEncounter.SpawnableCharacters)
        {
            SpawnUI spawnUI = Instantiate(spawnUI_Prefab, prefabContainer);

            spawnUI.Setup(character);
            spawnUI.OnClicked += OnClicked;

            activeSpawnUIs.Add(spawnUI);
        }
    }

    private void RemoveUI()
    {
        foreach (SpawnUI spawnUI in activeSpawnUIs)
        {
            spawnUI.OnClicked -= OnClicked;
            Destroy(spawnUI.gameObject);
        }

        activeSpawnUIs.Clear();
    }

    private void SetSelectedUI(Character character)
    {
        foreach (SpawnUI ui in activeSpawnUIs)
        {
            if (ui.Character == character)
            {
                ui.Select();
            }
            else
            {
                ui.Deselect();
            }
        }
    }

    private void OnInitiativeRecordsUpdated(List<Initiative_Record> records)
    {
        foreach (SpawnUI ui in activeSpawnUIs)
        {
            Initiative_Record record = records.Where(r => r.Character == ui.Character).FirstOrDefault();

            if (record == null)
            {
                continue;
            }

            ui.SetInitiativeColor(record);
        }
    }

    private void OnEntered()
    {
        container.gameObject.SetActive(true);
    }

    private void OnExited()
    {
        container.gameObject.SetActive(false);
    }

    private void OnClicked(Character character)
    {
        Manager_Input_2.Instance.SetCharacterToSpawn(character);
        SetSelectedUI(character);
    }
}
