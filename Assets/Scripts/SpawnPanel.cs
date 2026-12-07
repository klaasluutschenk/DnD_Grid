using UnityEngine;
using System;
using System.Collections.Generic;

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
    }

    private void OnDestroy()
    {
        Manager_Input_2.OnInitialized -= OnInitialized;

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
    }

    private void OnEntered()
    {
        container.gameObject.SetActive(true);

        foreach (Character character in Manager_Encounter.Instance.CombatEncounter.SpawnableCharacters)
        {
            SpawnUI spawnUI = Instantiate(spawnUI_Prefab, prefabContainer);

            spawnUI.Setup(character);
            spawnUI.OnClicked += OnClicked;

            activeSpawnUIs.Add(spawnUI);
        }
    }

    private void OnExited()
    {
        container.gameObject.SetActive(false);

        foreach (SpawnUI spawnUI in activeSpawnUIs)
        {
            spawnUI.OnClicked -= OnClicked;
            Destroy(spawnUI.gameObject);
        }

        activeSpawnUIs.Clear();
    }

    private void OnClicked(Character character)
    {
        Manager_Input_2.Instance.SetCharacterToSpawn(character);
    }
}
