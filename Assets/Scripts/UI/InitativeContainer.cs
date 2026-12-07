using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public class InitativeContainer : MonoBehaviour
{
    [SerializeField] private Initiative_UI Initiative_UI_Prefab = default;
    [SerializeField] private Transform container = default;

    private List<Initiative_UI> activeUIs = new List<Initiative_UI>();
    private List<Initiative_Turn> initiativeTurns = new List<Initiative_Turn>();

    private void Awake()
    {
        Manager_Initative.OnInitiativeUpdated += OnInitiativeUpdated;
        Manager_Initative.OnTurnStart += OnTurnStart;
        Manager_Initative.OnTurnEnd += OnTurnEnd;

        //Manager_Initative.OnInitiativeOrderUpdated += OnInitiativeOrderUpdated;
        //Manager_Initative.OnInitiativeSelectionUpdated += OnInitiativeSelectionUpdated;
    }

    private void OnInitiativeUpdated(List<Initiative_Turn> initiativeTurns)
    {
        Setup(initiativeTurns);
        OrderUI();
    }

    private void OnTurnStart(Initiative_Turn turn)
    {
        Initiative_UI ui = GetUIByTurn(turn);

        if (ui == null)
            return;

        ui.SetInitative(true);
    }

    private void OnTurnEnd(Initiative_Turn turn)
    {
        Initiative_UI ui = GetUIByTurn(turn);

        if (ui == null)
            return;

        ui.SetInitative(false);
    }

    private Initiative_UI GetUIByTurn(Initiative_Turn turn)
    {
        foreach (Initiative_UI ui in activeUIs)
        {
            if (ui.Turn == turn)
                return ui;
        }

        return null;
    }

    //private void OnInitiativeSelectionUpdated(Character_Initiative character_Initative)
    //{
    //    activeUIs.ForEach(a => a.SetInitative(a.Character == character_Initative));
    //}

    private void Setup(List<Initiative_Turn> initiativeOrder)
    {
        List<Initiative_Turn> turnsToAdd = new List<Initiative_Turn>();
        
        foreach (Initiative_Turn turn in initiativeOrder)
        {
            if (!initiativeTurns.Contains(turn))
            {
                turnsToAdd.Add(turn);
            }
        }

        List<Initiative_Turn> turnsToRemove = new List<Initiative_Turn>();

        foreach (Initiative_Turn turnToRemove in initiativeTurns)
        {
            if (!initiativeOrder.Contains(turnToRemove))
            {
                turnsToRemove.Add(turnToRemove);
            }
        }

        foreach (Initiative_Turn turn in turnsToAdd)
        {
            SpawnInitativeUI(turn);
        }

        foreach (Initiative_Turn turn in turnsToRemove)
        {
            DestroyInitiativeUI(turn);
        }

        foreach (Initiative_UI ui in activeUIs)
        {
            ui.gameObject.SetActive(ui.Turn.Record.IsActive);
        }

    }

    private void SpawnInitativeUI(Initiative_Turn turn)
    {
        Initiative_UI newUI = Instantiate(Initiative_UI_Prefab, container);

        newUI.Setup(turn);

        activeUIs.Add(newUI);
        initiativeTurns.Add(turn);
    }

    private void DestroyInitiativeUI(Initiative_Turn turn)
    {
        Initiative_UI targetUI = null;

        foreach (Initiative_UI initiative_UI in activeUIs)
        {
            if (initiative_UI.Turn == turn)
            {
                targetUI = initiative_UI;
                break;
            }
        }

        activeUIs.Remove(targetUI);
        initiativeTurns.Remove(turn);

        Destroy(targetUI.gameObject);
    }
    
    private void OrderUI()
    {
        activeUIs = activeUIs.OrderByDescending(a => a.Turn.Initiative).ToList();

        foreach(Initiative_UI initiative_UI in activeUIs)
        {
            initiative_UI.transform.SetAsLastSibling();
        }
    }
}
