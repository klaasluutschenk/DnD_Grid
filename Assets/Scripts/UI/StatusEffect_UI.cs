using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatusEffect_UI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text_Value = default;

    [SerializeField] private Image image_Icon = default;

    [SerializeField] private List<StatusEffect_Data> data = new List<StatusEffect_Data>();

    public void Setup_Base(StatusEffect statusEffect, int value)
    {
        StatusEffect_Data data = GetStatusEffectData(statusEffect);

        text_Value.text = value.ToString();

        image_Icon.sprite = data.StatusEffectSprite;
        image_Icon.color = data.StatusEffectColor;
    }

    private StatusEffect_Data GetStatusEffectData(StatusEffect statusEffect)
    {
        foreach (StatusEffect_Data data in data)
        {
            if (data.StatusEffect == statusEffect)
            {
                return data;
            }
        }

        return null;
    }
}

public enum StatusEffect
{
    Poison = 0,
    Burning = 1,
    Bleeding = 2,
    Stun = 3,
    Slowed = 4,
    Rooted = 5,
    Reloading = 6,
    Blineded = 7,
    Restoration = 8
}

[System.Serializable]
public class StatusEffect_Data
{
    public StatusEffect StatusEffect;
    public Sprite StatusEffectSprite;
    public Color StatusEffectColor;
}
