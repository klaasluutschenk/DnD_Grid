using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Manager_Input_2 : MonoBehaviour
{
    public static Manager_Input_2 Instance;

    public static Action OnInitialized;
    public static Action<InputState> OnInputStateUpdated;
    public Tool_Spawning Tool_Spawning => tool_Spawning;

    private Tile highlightedTile;

    private InputState inputState = InputState.Default;

    private Tool_Movement tool_Movement = new();
    private Tool_Spawning tool_Spawning = new();
    private Tool_Effects tool_Effects = new();

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        Tile.OnTileEntered -= OnTileEntered;
        Tile.OnTileExited -= OnTileExited;
        Tile.OnTileClicked -= OnTileClicked;
        Tile.OnTileClickedAlternate -= OnTileClickedAlternate;

        ControlPanel_Button_UI.OnButtonClicked -= OnButtonClicked;
        ControlPanel_UI.OnDefaultButtonClicked -= OnDefaultButtonClicked;
    }

    public Coroutine Initialize()
    {
        return StartCoroutine(InitializeRoutine());
    }

    private IEnumerator InitializeRoutine()
    {
        Manager_Cursor.Instance.SetCursor(InputState.Default);

        Tile.OnTileEntered += OnTileEntered;
        Tile.OnTileExited += OnTileExited;
        Tile.OnTileClicked += OnTileClicked;
        Tile.OnTileClickedAlternate += OnTileClickedAlternate;

        ControlPanel_Button_UI.OnButtonClicked += OnButtonClicked;
        ControlPanel_UI.OnDefaultButtonClicked += OnDefaultButtonClicked;

        Debug.Log("Input Loaded");
        OnInitialized?.Invoke();

        yield return null;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Equals))
        {
            ResetInputState();
            return;
        }

        ProcessControls();
    }

    private void OnTileClicked(Tile tile)
    {
        switch (inputState)
        {
            case InputState.Default:
            case InputState.Armor:
            case InputState.Barrier:
            case InputState.Bleed:
            case InputState.Blinded:
            case InputState.Burn:
            case InputState.Reload:
            case InputState.Root:
            case InputState.Slowed:
            case InputState.Stun:
            case InputState.Venom:
            case InputState.TrueDamage:
            case InputState.SpellPierce:
            case InputState.ArmorPierce:
                int amount = Input.GetKey(KeyCode.LeftControl) ? 5 : 1;

                tool_Effects.HandlePrimaryClick(tile, inputState, amount);
                break;

            case InputState.Movement:
                tool_Movement.HandleClick(tile);
                break;

            case InputState.Initiative:
                OnTileClicked_Initiative(tile);
                break;

            case InputState.Spawning:
                tool_Spawning.HandleClick(tile);
                break;

            case InputState.CustomImage:
                OnTileClicked_CustomImage(tile);
                break;
        }
    }

    private void OnTileClickedAlternate(Tile tile)
    {
        switch (inputState)
        {
            case InputState.Default:
            case InputState.Armor:
            case InputState.Barrier:
            case InputState.Bleed:
            case InputState.Blinded:
            case InputState.Burn:
            case InputState.Reload:
            case InputState.Root:
            case InputState.Slowed:
            case InputState.Stun:
            case InputState.Venom:
            case InputState.TrueDamage:
            case InputState.SpellPierce:
            case InputState.ArmorPierce:
                int amount = Input.GetKey(KeyCode.LeftControl) ? 5 : 1;

                tool_Effects.HandleAlternateClick(tile, inputState, amount);
                break;
        }
    }

    private void SetInputState(InputState newState)
    {
        if (inputState == newState)
        {
            return;
        }

        ExitInputState(inputState);

        inputState = newState;

        EnterInputState(inputState);

        OnInputStateUpdated?.Invoke(inputState);
        Manager_Cursor.Instance.SetCursor(inputState);
    }

    private void ToggleInputState(InputState newState)
    {
        SetInputState(inputState == newState ? InputState.Default : newState);
    }

    private void ResetInputState()
    {
        SetInputState(InputState.Default);
    }

    private void ExitInputState(InputState state)
    {
        switch (state)
        {
            case InputState.Tooltip:
                Manager_Tooltip.Instance.EndTooltip();
                break;

            case InputState.Movement:
                tool_Movement.CancelSelection();
                break;

            case InputState.Spawning:
                tool_Spawning.Exit();
                break;
        }
    }

    private void EnterInputState(InputState state)
    {
        switch (state)
        {
            case InputState.Tooltip:
                Manager_Tooltip.Instance.StartToolTip(highlightedTile);
                break;

            case InputState.Spawning:
                tool_Spawning.Enter();
                break;
        }
    }

    private void OnDefaultButtonClicked()
    {
        ResetInputState();
    }

    private void OnButtonClicked(InputState newInputState)
    {
        SetInputState(newInputState);
    }

    private void ProcessControls()
    {
        switch(inputState)
        {
            case InputState.Tooltip:
                TooltipControls();
                return;

            case InputState.Movement:
                MovementControls();
                return;

            case InputState.Initiative:
                InitiativeControls();
                return;

            case InputState.CustomImage:
                CustomImageControls();
                return;

            case InputState.Spawning:
                SpawningControls();
                return;
        }

        ProcessToolShortcuts();
    }

    private void ProcessToolShortcuts()
    {
        if (inputState == InputState.Default)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                SetInputState(InputState.Tooltip);
                return;
            }

            if (Input.GetKeyDown(KeyCode.LeftShift))
            {
                SetInputState(InputState.Movement);
                return;
            }

            if (Input.GetKeyDown(KeyCode.Z))
            {
                ToggleInputState(InputState.Spawning);
                return;
            }

            if (Input.GetKeyDown(KeyCode.LeftAlt))
            {
                ToggleInputState(InputState.Initiative);
                return;
            }

            if (Input.GetKeyDown(KeyCode.RightAlt) && inputState == InputState.Default)
            {
                ToggleInputState(InputState.CustomImage);
                return;
            }
        }

        EffectsControls();
    }

    #region Movement

    private void MovementControls()
    {
        if (inputState != InputState.Movement)
        {
            return;
        }

        if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            ResetInputState();
        }
    }

    #endregion

    #region Effects

    private void EffectsControls()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            ToggleInputState(InputState.Armor);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            ToggleInputState(InputState.Barrier);
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            ToggleInputState(InputState.Bleed);
        }

        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            ToggleInputState(InputState.Blinded);
        }

        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            ToggleInputState(InputState.Burn);
        }

        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            ToggleInputState(InputState.Reload);
        }

        if (Input.GetKeyDown(KeyCode.Alpha7))
        {
            ToggleInputState(InputState.Root);
        }

        if (Input.GetKeyDown(KeyCode.Alpha8))
        {
            ToggleInputState(InputState.Slowed);
        }

        if (Input.GetKeyDown(KeyCode.Alpha9))
        {
            ToggleInputState(InputState.Stun);
        }

        if (Input.GetKeyDown(KeyCode.Alpha0))
        {
            ToggleInputState(InputState.Venom);
        }

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleInputState(InputState.TrueDamage);
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            ToggleInputState(InputState.SpellPierce);
        }

        if (Input.GetKeyDown(KeyCode.O))
        {
            ToggleInputState(InputState.ArmorPierce);
        }
    }

    #endregion

    #region Spawning

    private void SpawningControls()
    {
        if (inputState != InputState.Spawning)
        {
            return;
        }

        if (Input.GetKeyUp(KeyCode.Z))
        {
            ResetInputState();
        }
    }

    public void SetCharacterToSpawn(Character character)
    {
        tool_Spawning.SetCharacter(character);
    }

    #endregion

    #region Tooltip

    private void TooltipControls()
    {
        if (inputState != InputState.Tooltip)
        {
            return;
        }

        if (Input.GetKeyUp(KeyCode.Space))
        {
            ResetInputState();
        }
    }

    private void OnTileEntered(Tile tile)
    {
        highlightedTile = tile;
    }

    private void OnTileExited(Tile tile)
    {
        if (highlightedTile == tile)
        {
            highlightedTile = null;
        }
    }

    #endregion

    #region Initiative

    private void InitiativeControls()
    {
        if (inputState != InputState.Initiative)
        {
            return;
        }

        if (Input.GetKeyUp(KeyCode.LeftAlt))
        {
            ResetInputState();
        }
    }

    private void OnTileClicked_Initiative(Tile tile)
    {
        Character_World character_World = tile.World_Entity as Character_World;

        if (character_World == null)
            return;

        character_World.SetInitiative(false);
    }

    #endregion

    #region Initiative

    private void CustomImageControls()
    {
        if (Input.GetKeyUp(KeyCode.RightAlt) && inputState == InputState.CustomImage)
        {
            ResetInputState();
        }
    }

    private void OnTileClicked_CustomImage(Tile tile)
    {
        Character_World character_World = tile.World_Entity as Character_World;

        if (character_World == null)
            return;

        character_World.ToggleShip();
    }

    #endregion
}

public enum InputState
{
    Default = -1,
    Movement = 0,
    Armor = 1,
    Barrier = 2,
    Bleed = 3,
    Blinded = 4,
    Burn = 5,
    Reload = 6,
    Root = 7,
    Slowed = 8,
    Stun = 9,
    Venom = 10,
    Initiative = 11,
    Spawning = 12,
    TrueDamage = 13,
    CustomImage = 14,
    SpellPierce = 15,
    ArmorPierce = 16,
    Restoration = 17,
    Tooltip = 18
}