using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class CharacterInformationPanel : MonoBehaviour
{
    [SerializeField] private Image image_UnitIcon = default;
    [SerializeField] private Image image_InitiativeColor = default;

    [SerializeField] private TextMeshProUGUI text_Name = default;
    [SerializeField] private TextMeshProUGUI text_Description = default;
    [SerializeField] private TextMeshProUGUI text_Team = default;

    [SerializeField] private TextMeshProUGUI text_HealthPoints = default;
    [SerializeField] private TextMeshProUGUI text_Armor = default;
    [SerializeField] private TextMeshProUGUI text_Barrier = default;

    [SerializeField] private Transform abilityContainer = default;
    [SerializeField] private PlayerAbility_UI abilityPrefab = default;

    private List<PlayerAbility_UI> activeUIs = new List<PlayerAbility_UI>();

    private void Awake()
    {
        Manager_Initative.OnTurnStart += OnTurnStart;
    }

    private void OnTurnStart(Initiative_Turn turn)
    {
        SetupCharacter(turn.Record.Character);
    }

    private void SetupCharacter(Character character)
    {
        Initiative_Record record = Manager_Initative.Instance.GetRecord(character);

        image_UnitIcon.sprite = character.Sprite;
        image_UnitIcon.color = GetUnitIconColor(record.InitativeColor);
        image_InitiativeColor.color = record.InitativeColor;

        text_Name.text = character.Name;
        text_Description.text = character.Description;

        text_Team.text = character.IsPlayerTeam ? "Players" : "Enemies";

        text_HealthPoints.text = $"{character.HealthPoints} / {character.HealthPoints}";

        text_Armor.text = character.Armor.ToString();
        text_Barrier.text = character.Barier.ToString();

        activeUIs.ForEach(aUI => Destroy(aUI.gameObject));
        activeUIs.Clear();

        foreach (Ability ability in character.Abilities)
        {
            PlayerAbility_UI newUI = Instantiate(abilityPrefab, abilityContainer);

            newUI.Setup(ability);

            activeUIs.Add(newUI);
        }

        StartCoroutine(RefreshContainer());
    }

    private Color GetUnitIconColor(Color color)
    {
        float luminance = (0.299f * color.r) + (0.587f * color.g) + (0.114f * color.b);
        return (luminance > 0.8f) ? Color.black : Color.white;
    }

    // Very Hacky solution to circumvent the dynamic size breaking.
    private IEnumerator RefreshContainer()
    {
        abilityContainer.gameObject.SetActive(false);

        yield return null;

        abilityContainer.gameObject.SetActive(true);

        yield return null;

        abilityContainer.gameObject.SetActive(false);

        yield return null;

        abilityContainer.gameObject.SetActive(true);

        yield return null;

        abilityContainer.gameObject.SetActive(false);

        yield return null;

        abilityContainer.gameObject.SetActive(true);
    }

}
