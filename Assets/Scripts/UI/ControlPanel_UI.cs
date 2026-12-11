using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;

public class ControlPanel_UI : MonoBehaviour
{
    public static Action OnDefaultButtonClicked;

    [SerializeField] private List<Input_Data> inputData = new List<Input_Data>();

    [SerializeField] private Image image_Icon = default;

    [SerializeField] private TextMeshProUGUI text_Title = default;

    [SerializeField] private Button defaultButton = default;

    private void Awake()
    {
        defaultButton.onClick.AddListener(OnButtonClicked);
        Manager_Input_2.OnInputStateUpdated += OnInputStateUpdated;

        RestoreDefault();
    }

    private void OnDestroy()
    {
        defaultButton.onClick.RemoveListener(OnButtonClicked);
        Manager_Input_2.OnInputStateUpdated -= OnInputStateUpdated;
    }

    private void OnInputStateUpdated(InputState newInputState)
    {
        if (newInputState == InputState.Default)
        {
            RestoreDefault();
            return;
        }

        Input_Data data = GetInputData(newInputState);

        if (data == null)
        {
            return;
        }

        text_Title.text = data.InputName;

        image_Icon.gameObject.SetActive(true);

        image_Icon.sprite = data.InputSprite;
        image_Icon.color = data.InputColor;
    }

    private void RestoreDefault()
    {
        image_Icon.gameObject.SetActive(false);

        text_Title.text = "Damage / Healing";
    }

    public void OnButtonClicked()
    {
        OnDefaultButtonClicked?.Invoke();
    }

    private Input_Data GetInputData(InputState inputState)
    {
        foreach (Input_Data data in inputData)
        {
            if (data.InputState == inputState)
            {
                return data;
            }
        }

        return null;
    }
}
