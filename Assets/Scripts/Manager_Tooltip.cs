using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;

public class Manager_Tooltip : MonoBehaviour
{
    public static Manager_Tooltip Instance;

    [SerializeField] private CharacterInformationPanel characterInformationPanel = default;

    private void Awake()
    {
        Instance = this;
    }

    public Coroutine Initialize()
    {
        return StartCoroutine(InitializeRoutine());
    }

    private IEnumerator InitializeRoutine()
    {
        Debug.Log("Initiative Loaded");

        yield return null;
    }

    public void StartToolTip(Tile tile)
    {
        Tile.OnTileEntered += SetToolTip;

        SetToolTip(tile);
    }

    public void EndTooltip()
    {
        Tile.OnTileEntered -= SetToolTip;

        ClearTooltip();
    }

    public void SetToolTip(Tile tile)
    {
        if (tile == null)
        {
            return;
        }

        Character_World character = tile.World_Entity as Character_World;

        if (character == null)
        {
            ClearTooltip();
            return;
        }

        Initiative_Record record = Manager_Initative.Instance.GetRecord(character.Character);

        CharacterPresentationData data = new()
        {
            CharacterSprite = character.Character.Sprite,
            InitiativeColor = record.InitativeColor,
            CharacterName = character.Character.Name,
            CharacterDescription = character.Character.Description,
            IsPlayerTeam = character.Character.IsPlayerTeam,
            Abilities = character.Character.Abilities,
            HPValue = (int)character.Health.StatValue,
            MaxHPValue = character.Character.HealthPoints,
            Armor = (int)character.Armor.StatValue,
            Barrier = (int)character.Barrier.StatValue,
            PoisonValue = (int)character.Poisoned.StatValue,
            BurningValue = (int)character.Burning.StatValue,
            BleedingValue = (int)character.Bleeding.StatValue,
            StunnedValue = (int)character.Stunned.StatValue,
            SlowedValue = (int)character.Slowed.StatValue,
            RootedValue = (int)character.Rooted.StatValue,
            ReloadingValue = (int)character.Reloading.StatValue,
            BlindedValue = (int)character.Blinded.StatValue
        };

        characterInformationPanel.SetupCharacter(data);
    }

    public void ClearTooltip()
    {
        characterInformationPanel.RestorePanelToDefault();
    }
}
