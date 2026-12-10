using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;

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

    private bool isShowingDynamicCharacter = false;
    private Character currentDefaultCharacter = null;
    private Coroutine refreshRoutine = null;

    private void Awake()
    {
        Manager_Initative.OnTurnStart += OnTurnStart;
    }

    private void OnDestroy()
    {
        Manager_Initative.OnTurnStart -= OnTurnStart;
    }

    private void OnTurnStart(Initiative_Turn turn)
    {
        if (isShowingDynamicCharacter)
        {
            return;
        }

        RestorePanelToDefault();
    }

    public void RestorePanelToDefault()
    {
        if (Manager_Initative.Instance.CurrentTurn == null)
        {
            return;
        }

        Initiative_Record record = Manager_Initative.Instance.CurrentTurn.Record;

        if (record == null || record.Character == null)
        {
            return;
        }

        if (record.Character == currentDefaultCharacter)
        {
            return;
        }

        currentDefaultCharacter = record.Character;

        CharacterPresentationData data = new()
        {
            CharacterSprite= record.Character.Sprite,
            InitiativeColor = record.InitativeColor,
            CharacterName = record.Character.Name,
            CharacterDescription = record.Character.Description,
            IsPlayerTeam = record.Character.IsPlayerTeam,
            Abilities = record.Character.Abilities,
            HPValue = record.Character.HealthPoints,
            MaxHPValue = record.Character.HealthPoints,
            Armor = record.Character.Armor,
            Barrier = record.Character.Barrier,
            PoisonValue = record.Character.Venom,
            BurningValue = record.Character.Burn,
            BleedingValue = record.Character.Bleed,
            StunnedValue = record.Character.Stun,
            SlowedValue = record.Character.Slowed,
            RootedValue = record.Character.Root,
            ReloadingValue = record.Character.Reload,
            BlindedValue = record.Character.Blinded
        };

        SetupCharacter(data);
    }

    public void SetupCharacter(CharacterPresentationData characterPresentationData,bool showDynamicCharacter = false)
    {
        isShowingDynamicCharacter = showDynamicCharacter;

        if(showDynamicCharacter)
        {
            currentDefaultCharacter = null;
        }

        image_UnitIcon.sprite = characterPresentationData.CharacterSprite;
        image_UnitIcon.color = GetUnitIconColor(characterPresentationData.InitiativeColor);
        image_InitiativeColor.color = characterPresentationData.InitiativeColor;

        text_Name.text = characterPresentationData.CharacterName;
        text_Description.text = characterPresentationData.CharacterDescription;

        text_Team.text = characterPresentationData.IsPlayerTeam ? "Players" : "Enemies";

        // Abilities

        activeAbilityUIs.ForEach(ui => Destroy(ui.gameObject));
        activeAbilityUIs.Clear();

        foreach (Ability ability in characterPresentationData.Abilities)
        {
            PlayerAbility_UI newUI = Instantiate(abilityPrefab, abilityContainer);

            newUI.Setup(ability);

            activeAbilityUIs.Add(newUI);
        }

        RefreshContainer();

        // Stats

        activeStatUIs.ForEach(ui => Destroy(ui.gameObject));
        activeStatUIs.Clear();

        Stat_UI hpUI = Instantiate(statPrefab, StatContainer);
        hpUI.Setup_Base(CharacterStat.HealthPoints, characterPresentationData.HPValue, characterPresentationData.MaxHPValue);
        activeStatUIs.Add(hpUI);

        Stat_UI armorUI = Instantiate(statPrefab, StatContainer);
        armorUI.Setup_Base(CharacterStat.Armor, characterPresentationData.Armor);
        activeStatUIs.Add(armorUI);

        Stat_UI barrierUI = Instantiate(statPrefab, StatContainer);
        barrierUI.Setup_Base(CharacterStat.Barrier, characterPresentationData.Barrier);
        activeStatUIs.Add(barrierUI);

        // Status Effects

        activeStatusEffectUIs.ForEach(ui => Destroy(ui.gameObject));
        activeStatusEffectUIs.Clear();

        if (characterPresentationData.PoisonValue > 0)
        {
            StatusEffect_UI poisonUI = Instantiate(statusEffectPrefab, statusEffectContainer);
            poisonUI.Setup_Base(StatusEffect.Poison, characterPresentationData.PoisonValue);
            activeStatusEffectUIs.Add(poisonUI);
        }

        if (characterPresentationData.BurningValue > 0)
        {
            StatusEffect_UI burningUI = Instantiate(statusEffectPrefab, statusEffectContainer);
            burningUI.Setup_Base(StatusEffect.Burning, characterPresentationData.BurningValue);
            activeStatusEffectUIs.Add(burningUI);
        }

        if (characterPresentationData.BleedingValue > 0)
        {
            StatusEffect_UI bleedingUI = Instantiate(statusEffectPrefab, statusEffectContainer);
            bleedingUI.Setup_Base(StatusEffect.Bleeding, characterPresentationData.BleedingValue);
            activeStatusEffectUIs.Add(bleedingUI);
        }

        if (characterPresentationData.StunnedValue > 0)
        {
            StatusEffect_UI stunUI = Instantiate(statusEffectPrefab, statusEffectContainer);
            stunUI.Setup_Base(StatusEffect.Stun, characterPresentationData.StunnedValue);
            activeStatusEffectUIs.Add(stunUI);
        }

        if (characterPresentationData.SlowedValue > 0)
        {
            StatusEffect_UI slowedUI = Instantiate(statusEffectPrefab, statusEffectContainer);
            slowedUI.Setup_Base(StatusEffect.Slowed, characterPresentationData.SlowedValue);
            activeStatusEffectUIs.Add(slowedUI);
        }

        if (characterPresentationData.RootedValue > 0)
        {
            StatusEffect_UI rootedUI = Instantiate(statusEffectPrefab, statusEffectContainer);
            rootedUI.Setup_Base(StatusEffect.Rooted, characterPresentationData.RootedValue);
            activeStatusEffectUIs.Add(rootedUI);
        }

        if (characterPresentationData.ReloadingValue > 0)
        {
            StatusEffect_UI reloadUI = Instantiate(statusEffectPrefab, statusEffectContainer);
            reloadUI.Setup_Base(StatusEffect.Reloading, characterPresentationData.ReloadingValue);
            activeStatusEffectUIs.Add(reloadUI);
        }

        if (characterPresentationData.BlindedValue > 0)
        {
            StatusEffect_UI blindUI = Instantiate(statusEffectPrefab, statusEffectContainer);
            blindUI.Setup_Base(StatusEffect.Blineded, characterPresentationData.BlindedValue);
            activeStatusEffectUIs.Add(blindUI);
        }
    }

    private Color GetUnitIconColor(Color color)
    {
        float luminance = (0.299f * color.r) + (0.587f * color.g) + (0.114f * color.b);
        return (luminance > 0.8f) ? Color.black : Color.white;
    }

    private void RefreshContainer()
    {
        if (refreshRoutine != null)
        {
            StopCoroutine(refreshRoutine);
            refreshRoutine = null;
        }

        refreshRoutine = StartCoroutine(RefreshContainerRoutine());
    }

    // Very Hacky solution to circumvent the dynamic size breaking.
    private IEnumerator RefreshContainerRoutine()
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

public class CharacterPresentationData
{
    public Sprite CharacterSprite;
    public Color InitiativeColor;

    public string CharacterName;
    public string CharacterDescription;

    public bool IsPlayerTeam;

    public List<Ability> Abilities = new List<Ability>();

    public int HPValue;
    public int MaxHPValue;

    public int Armor;
    public int Barrier;

    public int PoisonValue;
    public int BurningValue;
    public int BleedingValue;
    public int StunnedValue;
    public int SlowedValue;
    public int RootedValue;
    public int ReloadingValue;
    public int BlindedValue;    
}