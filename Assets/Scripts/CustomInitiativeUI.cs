using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class CustomInitiativeUI : MonoBehaviour
{
    public static Action<Initiative_Turn> OnTurnSet;
    
    public Action<CustomInitiativeUI> OnRemove;

    [SerializeField] private TextMeshProUGUI characterName = default;
    [SerializeField] private Image characterSprite = default;

    [SerializeField] private InitiativeButton buttonPrefab = default;
    [SerializeField] private Transform buttonContainer = default;

    private Initiative_Record record;

    public void Setup(Initiative_Record record)
    {
        this.record = record;

        characterName.text = record.Character.Name;
        characterSprite.sprite = record.Character.Sprite;

        SetupButtons();
    }

    private void SetupButtons()
    {
        for (int i = 0; i < 25; i++)
        {
            InitiativeButton newButton = Instantiate(buttonPrefab, buttonContainer);

            newButton.Setup(i + 1);
            newButton.OnClicked += OnButtonClicked;
        }
    }

    private void OnButtonClicked(int index)
    {
        Initiative_Turn customInitative = new Initiative_Turn();

        customInitative.Record = record;
        customInitative.Initiative = index;

        OnTurnSet?.Invoke(customInitative);
        OnRemove?.Invoke(this);
    }
}
