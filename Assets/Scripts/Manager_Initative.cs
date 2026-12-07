using UnityEngine;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;

public class Manager_Initative : MonoBehaviour
{
    public static Manager_Initative Instance;

    public static Action<List<Initiative_Turn>> OnInitiativeUpdated;
    public static Action<Initiative_Turn> OnTurnStart;
    public static Action<Initiative_Turn> OnTurnEnd;

    //public static Action<List<Character>> OnCustomInitiativeRequest;

    [SerializeField] private List<Color> initiativeColors = new List<Color>();
    [SerializeField] private List<Color> initiativeColorsPlayers = new List<Color>();

    public List<Initiative_Record> InitiativeEntries = new List<Initiative_Record>();
    public List<Initiative_Turn> InitiativeTurns = new List<Initiative_Turn>();

    public Initiative_Turn CurrentTurn;

    private List<Color> availableColors = new List<Color>();
    private List<Color> availableColorsPlayers = new List<Color>();
    //private List<Character> customInitiativesToSetup = new List<Character>();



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
        LoadColors();

        UpdateInitiativeOrder();

        //CustomInitiativeUI.OnCharacterSet += OnCharacterSet;

        Debug.Log("Initiative Loaded");

        yield return null;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow))
            NextCharacter();

        if (Input.GetKeyDown(KeyCode.Return))
            StartEncounter();
    }

    public void AddToInitiative(Character character, int customInitative = -1)
    {
        if (GetRecord(character) != null)
        {
            IncreaseCharacter(character);
            return;
        }

        AddNewCharacter(character, customInitative);
    }

    public void RemoveFromInitiative(Character character)
    {
        DecreaseCharacter(character);
    }

    private void AddNewCharacter(Character character, int customInitative = -1)
    {
        if (character.HasNoInitiative)
            return;

        //if (character.CustomInitiative && customInitative == -1)
        //{
        //    customInitiativesToSetup.Add(character);
        //    OnCustomInitiativeRequest?.Invoke(customInitiativesToSetup);
        //    return;
        //}

        Color asignedColor = Color.white;

        if (character.IsPlayer)
        {
            asignedColor = GetRandomAvailableColorPlayer();
            LockColorPlayer(asignedColor);
        }
        else
        {
            asignedColor = GetRandomAvailableColor();
            LockColor(asignedColor);
        }

        Initiative_Record newRecord = new Initiative_Record();

        newRecord.Character = character;
        newRecord.InitativeColor = asignedColor;
        newRecord.UnitCount = 1;

        InitiativeEntries.Add(newRecord);

        Initiative_Turn newTurn = new Initiative_Turn();

        newTurn.Record = newRecord;
        newTurn.Initiative = character.initiative;

        newRecord.Turns.Add(newTurn);
        InitiativeTurns.Add(newTurn);

        if (character.AdditionalInitiatives.Count > 0)
        {
            foreach (int initiative in character.AdditionalInitiatives)
            {
                Initiative_Turn additionalTurn = new Initiative_Turn();
                additionalTurn.Record = newRecord;
                additionalTurn.Initiative = initiative;

                newRecord.Turns.Add(additionalTurn);
                InitiativeTurns.Add(additionalTurn);
            }
        }

        //Character_Initiative newCharacter =
        //        new Character_Initiative(
        //            character,
        //            customInitative == -1 ? character.initiative : customInitative,
        //            asignedColor);

        UpdateInitiativeOrder();
        OnInitiativeUpdated?.Invoke(InitiativeTurns);
    }

    private void IncreaseCharacter(Character character)
    {
        Initiative_Record record = GetRecord(character);

        if (record == null)
        {
            return;
        }

        record.UnitCount++;

        OnInitiativeUpdated?.Invoke(InitiativeTurns);
    }

    private void DecreaseCharacter(Character character)
    {
        Initiative_Record record = GetRecord(character);

        if (record == null)
        {
            return;
        }

        record.UnitCount--;

        OnInitiativeUpdated?.Invoke(InitiativeTurns);
    }

    public Initiative_Record GetRecord(Character character)
    {
        foreach (Initiative_Record record in InitiativeEntries)
        {
            if (record.Character == character)
            {
                return record;
            }
        }

        return null;
    }

    private void UpdateInitiativeOrder()
    {
        InitiativeTurns = InitiativeTurns.OrderByDescending(t => t.Initiative).ToList();
        OnInitiativeUpdated?.Invoke(InitiativeTurns);
    }

    public bool IsCharacterInPlay(Character character)
    {
        Initiative_Record record = GetRecord(character);

        return record != null;
    }

    #region Colors

    private void LoadColors()
    {
        initiativeColors.ForEach(c => availableColors.Add(c));
        initiativeColorsPlayers.ForEach(c => availableColorsPlayers.Add(c));
    }

    private void LockColor(Color color)
    {
        if (!availableColors.Contains(color))
            return;

        availableColors.Remove(color);
    }

    private void LockColorPlayer(Color color)
    {
        if (!availableColorsPlayers.Contains(color))
            return;

        availableColorsPlayers.Remove(color);
    }

    private Color GetRandomAvailableColor()
    {
        int randomIndex = UnityEngine.Random.Range(0, availableColors.Count);

        Color randomColor = availableColors[randomIndex];

        return randomColor;
    }

    private Color GetRandomAvailableColorPlayer()
    {
        int randomIndex = UnityEngine.Random.Range(0, availableColorsPlayers.Count);

        Color randomColor = availableColorsPlayers[randomIndex];

        return randomColor;
    }

    #endregion

    private void StartEncounter()
    {
        if (!CanEncounterStart())
        {
            return;
        }        

        SelectTurn(InitiativeTurns.First(t => t.Record.IsActive));
    }

    private bool CanEncounterStart()
    {
        if (InitiativeTurns.Count == 0)
        {
            Debug.LogWarning("Please add at least one character to the initiative!");
            return false;
        }

        bool hasActiveTurn = InitiativeTurns.Any(t => t.Record.IsActive);

        if (!hasActiveTurn)
        {
            Debug.LogWarning("There are no active Initiative Entries available to start the Round with!");
            return false;
        }


        return true;
    }

    private void SelectTurn(Initiative_Turn turn)
    {
        if (CurrentTurn != null)
        {
            OnTurnEnd?.Invoke(CurrentTurn);
        }

        CurrentTurn = turn;
        OnTurnStart?.Invoke(CurrentTurn);
    }

    private void NextCharacter()
    {
        if (CurrentTurn == null)
        {
            StartEncounter();
            return;
        }

        if (InitiativeTurns.Count == 0)
        {
            Debug.LogWarning("There are no Initiative Turns to advance to!");
            return;
        }

        int index = 0;

        for (int i = 0; i < InitiativeTurns.Count; i++)
        {
            if (InitiativeTurns[i] == CurrentTurn)
                index = i;
        }

        if (index == InitiativeTurns.Count - 1)
            index = 0;
        else
            index++;

        int breakOff = 0;
        int breakOffLimit = InitiativeTurns.Count;

        while (!InitiativeTurns[index].Record.IsActive && breakOff < breakOffLimit)
        {
            if (index == InitiativeTurns.Count - 1)
                index = 0;
            else
                index++;

            breakOff++;
        }

        if (breakOff == breakOffLimit)
        {
            Debug.LogWarning("There are no active Initiative Entries available to Advance to!");
            return;
        }

        SelectTurn(InitiativeTurns[index]);
    }

    //private void OnCharacterSet(Character_Initiative_Custom character_Initiative_Custom)
    //{
    //    AddToInitiative(character_Initiative_Custom.Character, character_Initiative_Custom.Initiative);

    //    customInitiativesToSetup.Remove(character_Initiative_Custom.Character);
    //}
}

public class Initiative_Record
{
    public Character Character;
    public Color InitativeColor;
    public int UnitCount;

    public bool IsActive => UnitCount > 0;

    public List<Initiative_Turn> Turns = new List<Initiative_Turn>();
}

public class Initiative_Turn
{
    public Initiative_Record Record;
    public int Initiative;
}

#region Old

//private List<Character_Initiative> activeCharacters = new List<Character_Initiative>();
//private List<Initiative_Record> inactiveCharacters = new List<Initiative_Record>();
//private Character_Initiative activeCharacter;

//[Serializable]
//public class Character_Initiative
//{
//    public Character Character;

//    public int Initiative;
//    public Color InitativeColor;

//    public int unitCount;

//    public Character_Initiative(Character character, int initiative, Color initiativeColor)
//    {
//        Character = character;
//        Initiative = initiative;
//        InitativeColor = initiativeColor;
//    }
//}

//[Serializable]
//public class Character_Initiative_Custom
//{
//    public Character Character;
//    public int Initiative;

//    public Character_Initiative_Custom(Character character, int initiative)
//    {
//        Character = character;
//        Initiative = initiative;
//    }
//}

#endregion