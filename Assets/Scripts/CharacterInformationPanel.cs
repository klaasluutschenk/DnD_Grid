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

    [SerializeField] private Transform abilityContainer = default;
    [SerializeField] private PlayerAbility_UI abilityPrefab = default;

    [SerializeField] private Transform StatContainer = default;
    [SerializeField] private Stat_UI statPrefab = default;

    [SerializeField] private Transform statusEffectContainer = default;
    [SerializeField] private StatusEffect_UI statusEffectPrefab = default;

    private List<PlayerAbility_UI> activeAbilityUIs = new List<PlayerAbility_UI>();
    private List<Stat_UI> activeStatUIs = new List<Stat_UI>();
    private List<StatusEffect_UI> activeStatusEffectUIs = new List<StatusEffect_UI>();

    

    private void Awake()
    {
        Manager_Initative.OnTurnStart += OnTurnStart;
    }

    private void OnTurnStart(Initiative_Turn turn)
    {
        SetupCharacter(turn.Record.Character);
    }

    public void RestorePanelToDefault()
    {
        SetupCharacter(Manager_Initative.Instance.CurrentTurn.Record.Character);
    }

    public void SetupCharacter(Character character)
    {
        Initiative_Record record = Manager_Initative.Instance.GetRecord(character);

        image_UnitIcon.sprite = character.Sprite;
        image_UnitIcon.color = GetUnitIconColor(record.InitativeColor);
        image_InitiativeColor.color = record.InitativeColor;

        text_Name.text = character.Name;
        text_Description.text = character.Description;

        text_Team.text = character.IsPlayerTeam ? "Players" : "Enemies";

        // Abilities

        activeAbilityUIs.ForEach(ui => Destroy(ui.gameObject));
        activeAbilityUIs.Clear();

        foreach (Ability ability in character.Abilities)
        {
            PlayerAbility_UI newUI = Instantiate(abilityPrefab, abilityContainer);

            newUI.Setup(ability);

            activeAbilityUIs.Add(newUI);
        }

        StartCoroutine(RefreshContainer());

        // Stats

        activeStatUIs.ForEach(ui => Destroy(ui.gameObject));
        activeStatUIs.Clear();

        Stat_UI hpUI = Instantiate(statPrefab, StatContainer);
        hpUI.Setup_Base(CharacterStat.HealthPoints, character.HealthPoints, character.HealthPoints);
        activeStatUIs.Add(hpUI);

        Stat_UI armorUI = Instantiate(statPrefab, StatContainer);
        armorUI.Setup_Base(CharacterStat.Armor, character.Armor);
        activeStatUIs.Add(armorUI);

        Stat_UI barrierUI = Instantiate(statPrefab, StatContainer);
        barrierUI.Setup_Base(CharacterStat.Barrier, character.Barier);
        activeStatUIs.Add(barrierUI);

        // Status Effects

        activeStatusEffectUIs.ForEach(ui => Destroy(ui.gameObject));
        activeStatusEffectUIs.Clear();

        if (character.Venom > 0)
        {
            StatusEffect_UI poisonUI = Instantiate(statusEffectPrefab, statusEffectContainer);
            poisonUI.Setup_Base(StatusEffect.Poison, character.Venom);
            activeStatusEffectUIs.Add(poisonUI);
        }

        if (character.Burn > 0)
        {
            StatusEffect_UI burningUI = Instantiate(statusEffectPrefab, statusEffectContainer);
            burningUI.Setup_Base(StatusEffect.Burning, character.Burn);
            activeStatusEffectUIs.Add(burningUI);
        }

        if (character.Bleed > 0)
        {
            StatusEffect_UI bleedingUI = Instantiate(statusEffectPrefab, statusEffectContainer);
            bleedingUI.Setup_Base(StatusEffect.Bleeding, character.Bleed);
            activeStatusEffectUIs.Add(bleedingUI);
        }

        if (character.Stun > 0)
        {
            StatusEffect_UI stunUI = Instantiate(statusEffectPrefab, statusEffectContainer);
            stunUI.Setup_Base(StatusEffect.Stun, character.Stun);
            activeStatusEffectUIs.Add(stunUI);
        }

        if (character.Slowed > 0)
        {
            StatusEffect_UI slowedUI = Instantiate(statusEffectPrefab, statusEffectContainer);
            slowedUI.Setup_Base(StatusEffect.Slowed, character.Slowed);
            activeStatusEffectUIs.Add(slowedUI);
        }

        if (character.Root > 0)
        {
            StatusEffect_UI rootedUI = Instantiate(statusEffectPrefab, statusEffectContainer);
            rootedUI.Setup_Base(StatusEffect.Rooted, character.Root);
            activeStatusEffectUIs.Add(rootedUI);
        }

        if (character.Reload > 0)
        {
            StatusEffect_UI reloadUI = Instantiate(statusEffectPrefab, statusEffectContainer);
            reloadUI.Setup_Base(StatusEffect.Reloading, character.Reload);
            activeStatusEffectUIs.Add(reloadUI);
        }

        if (character.Blinded > 0)
        {
            StatusEffect_UI blindUI = Instantiate(statusEffectPrefab, statusEffectContainer);
            blindUI.Setup_Base(StatusEffect.Blineded, character.Blinded);
            activeStatusEffectUIs.Add(blindUI);
        }
    }

    public void SetupCharacterDynamic(Character_World character_World)
    {
        Character character = character_World.Character;
        Initiative_Record record = Manager_Initative.Instance.GetRecord(character);

        image_UnitIcon.sprite = character.Sprite;
        image_UnitIcon.color = GetUnitIconColor(record.InitativeColor);
        image_InitiativeColor.color = record.InitativeColor;

        text_Name.text = character.Name;
        text_Description.text = character.Description;

        text_Team.text = character.IsPlayerTeam ? "Players" : "Enemies";

        // Abilities

        activeAbilityUIs.ForEach(ui => Destroy(ui.gameObject));
        activeAbilityUIs.Clear();

        foreach (Ability ability in character.Abilities)
        {
            PlayerAbility_UI newUI = Instantiate(abilityPrefab, abilityContainer);

            newUI.Setup(ability);

            activeAbilityUIs.Add(newUI);
        }

        StartCoroutine(RefreshContainer());

        // Stats

        activeStatUIs.ForEach(ui => Destroy(ui.gameObject));
        activeStatUIs.Clear();

        Stat_UI hpUI = Instantiate(statPrefab, StatContainer);
        hpUI.Setup_Base(CharacterStat.HealthPoints, (int)character_World.Health.StatValue, character.HealthPoints);
        activeStatUIs.Add(hpUI);

        Stat_UI armorUI = Instantiate(statPrefab, StatContainer);
        armorUI.Setup_Base(CharacterStat.Armor, (int)character_World.Armor.StatValue);
        activeStatUIs.Add(armorUI);

        Stat_UI barrierUI = Instantiate(statPrefab, StatContainer);
        barrierUI.Setup_Base(CharacterStat.Barrier, (int)character_World.Barrier.StatValue);
        activeStatUIs.Add(barrierUI);

        // Status Effects

        activeStatusEffectUIs.ForEach(ui => Destroy(ui.gameObject));
        activeStatusEffectUIs.Clear();

        if (character_World.Poisoned.StatValue > 0)
        {
            StatusEffect_UI poisonUI = Instantiate(statusEffectPrefab, statusEffectContainer);
            poisonUI.Setup_Base(StatusEffect.Poison, (int)character_World.Poisoned.StatValue);
            activeStatusEffectUIs.Add(poisonUI);
        }

        if (character_World.Burning.StatValue > 0)
        {
            StatusEffect_UI burningUI = Instantiate(statusEffectPrefab, statusEffectContainer);
            burningUI.Setup_Base(StatusEffect.Burning, (int)character_World.Burning.StatValue);
            activeStatusEffectUIs.Add(burningUI);
        }

        if (character_World.Bleeding.StatValue > 0)
        {
            StatusEffect_UI bleedingUI = Instantiate(statusEffectPrefab, statusEffectContainer);
            bleedingUI.Setup_Base(StatusEffect.Bleeding, (int)character_World.Bleeding.StatValue);
            activeStatusEffectUIs.Add(bleedingUI);
        }

        if (character_World.Stunned.StatValue > 0)
        {
            StatusEffect_UI stunUI = Instantiate(statusEffectPrefab, statusEffectContainer);
            stunUI.Setup_Base(StatusEffect.Stun, (int)character_World.Stunned.StatValue);
            activeStatusEffectUIs.Add(stunUI);
        }

        if (character_World.Slowed.StatValue > 0)
        {
            StatusEffect_UI slowedUI = Instantiate(statusEffectPrefab, statusEffectContainer);
            slowedUI.Setup_Base(StatusEffect.Slowed, (int)character_World.Slowed.StatValue);
            activeStatusEffectUIs.Add(slowedUI);
        }

        if (character_World.Rooted.StatValue > 0)
        {
            StatusEffect_UI rootedUI = Instantiate(statusEffectPrefab, statusEffectContainer);
            rootedUI.Setup_Base(StatusEffect.Rooted, (int)character_World.Rooted.StatValue);
            activeStatusEffectUIs.Add(rootedUI);
        }

        if (character_World.Reloading.StatValue > 0)
        {
            StatusEffect_UI reloadUI = Instantiate(statusEffectPrefab, statusEffectContainer);
            reloadUI.Setup_Base(StatusEffect.Reloading, (int)character_World.Reloading.StatValue);
            activeStatusEffectUIs.Add(reloadUI);
        }

        if (character_World.Blinded.StatValue > 0)
        {
            StatusEffect_UI blindUI = Instantiate(statusEffectPrefab, statusEffectContainer);
            blindUI.Setup_Base(StatusEffect.Blineded, (int)character_World.Blinded.StatValue);
            activeStatusEffectUIs.Add(blindUI);
        }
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
