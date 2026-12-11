using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;

public class ControlPanel_Button_UI : MonoBehaviour
{
    public static Action<InputState> OnButtonClicked;

    public InputState InputState = default;

    [SerializeField] private Image image_Icon = default;
    [SerializeField] private Image image_Highlight = default;
    [SerializeField] private Image image_Background = default;

    [SerializeField] private TextMeshProUGUI text_Title = default;
    [SerializeField] private TextMeshProUGUI text_Shortcut = default;

    [SerializeField] private Button button = default;

    [SerializeField] private List<Input_Data> inputData = new List<Input_Data>();

    [SerializeField] private Color color_Default = default;
    [SerializeField] private Color color_Highlight = default;

    private bool isSelected = false;

    private void Awake()
    {
        button.onClick.AddListener(OnClicked);
        Manager_Input_2.OnInputStateUpdated += OnInputStateUpdated;

        Setup();
    }

    private void OnDestroy()
    {
        button.onClick.RemoveListener(OnClicked);
        Manager_Input_2.OnInputStateUpdated -= OnInputStateUpdated;
    }

    private void OnInputStateUpdated(InputState newInputState)
    {
        if (newInputState == InputState)
        {
            Select();
        }
        else
        {
            Deselect();
        }
    }

    public void Select()
    {
        if (isSelected == true)
        {
            return;
        }

        isSelected = true;

        image_Background.color = color_Highlight;

        image_Highlight.gameObject.SetActive(true);
    }

    public void Deselect()
    {
        if (isSelected == false)
        {
            return;
        }

        isSelected = false;

        image_Background.color = color_Default;

        image_Highlight.gameObject.SetActive(false);
    }

    private void Setup()
    {
        Input_Data data = GetInputData();

        image_Icon.sprite = data.InputSprite;
        image_Icon.color = data.InputColor;

        image_Highlight.color = data.InputColor;

        text_Title.text = data.InputName;
        
        text_Shortcut.text = data.InputShortcut;
    }

    private Input_Data GetInputData()
    {
        foreach (Input_Data data in inputData)
        {
            if (data.InputState == InputState)
            {
                return data;
            }
        }

        return null;
    }

    private void OnClicked()
    {
        if (isSelected)
        {
            OnButtonClicked?.Invoke(InputState.Default);
            return;
        }

        OnButtonClicked?.Invoke(InputState);
    }
}

[System.Serializable]
public class Input_Data
{
    public InputState InputState;
    public string InputName;
    public Sprite InputSprite;
    public string InputShortcut;
    public Color InputColor;
}