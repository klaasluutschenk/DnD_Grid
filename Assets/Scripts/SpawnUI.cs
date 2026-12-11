using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class SpawnUI : MonoBehaviour
{
    public Action<Character> OnClicked;
    public Character Character => character;

    [SerializeField] private TextMeshProUGUI text_Name = default;
    [SerializeField] private Image image_Sprite = default;
    [SerializeField] private Image image_Initiative = default;
    [SerializeField] private Image image_Background = default;
    [SerializeField] private Button button = default;

    [SerializeField] private Color color_default = default;
    [SerializeField] private Color color_Highlighted = default;

    private Character character;

    private void OnDestroy()
    {
        button.onClick.RemoveListener(OnButtonClicked);
    }

    public void Setup(Character character)
    {
        this.character = character;

        text_Name.text = character.Name;
        image_Sprite.sprite = character.Sprite;

        button.onClick.AddListener(OnButtonClicked);

        Initiative_Record record = Manager_Initative.Instance.GetRecord(character);

        SetInitiativeColor(record);
    }
    
    public void SetInitiativeColor(Initiative_Record record)
    {
        if (record == null)
        {
            image_Initiative.color = Color.black;
            SetCharacterImageColor(Color.black);
            return;
        }

        image_Initiative.color = record.InitativeColor;

        SetCharacterImageColor(record.InitativeColor);
    }

    private void SetCharacterImageColor(Color color)
    {
        float luminance = (0.299f * color.r) + (0.587f * color.g) + (0.114f * color.b);
        image_Sprite.color = (luminance > 0.8f) ? Color.black : Color.white;
    }

    public void Select()
    {
        image_Background.color = color_Highlighted;
    }
    
    public void Deselect()
    {
        image_Background.color = color_default;
    }

    private void OnButtonClicked()
    {
        OnClicked?.Invoke(character);
    }
}
