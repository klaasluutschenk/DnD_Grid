using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Stat_UI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text_Title = default;
    [SerializeField] private TextMeshProUGUI text_Value = default;

    [SerializeField] private Image image_Icon = default;

    [SerializeField] private List<Stat_Data> data = new List<Stat_Data>();

    public void Setup_Base(CharacterStat stat, int value, int maxValue = 0)
    {
        Stat_Data data = GetStatData(stat);

        text_Title.text = data.StatName;

        if (maxValue > 0)
        {
            text_Value.text = $"{value} / {maxValue}";
        }
        else
        {
            text_Value.text = value.ToString();
        }

        image_Icon.sprite = data.StatSprite;
        image_Icon.color = data.StatColor;
    }

    public void Setup_Dynamic(CharacterStat stat, int value, int maxValue = 0)
    {
        Stat_Data data = GetStatData(stat);

        text_Title.text = data.StatName;

        if (maxValue > 0)
        {
            text_Value.text = $"{value} / {maxValue}";
        }
        else
        {
            text_Value.text = value.ToString();
        }

        image_Icon.sprite = data.StatSprite;
        image_Icon.color = data.StatColor;
    }

    private Stat_Data GetStatData(CharacterStat stat)
    {
        foreach (Stat_Data statData in data)
        {
            if (statData.CharacterStat == stat)
            {
                return statData;
            }
        }

        return null;
    }
}

public enum CharacterStat
{ 
    HealthPoints = 0,
    Armor = 1,
    Barrier = 2
}

[System.Serializable]
public class Stat_Data
{
    public string StatName;
    public CharacterStat CharacterStat;
    public Sprite StatSprite;
    public Color StatColor;
}