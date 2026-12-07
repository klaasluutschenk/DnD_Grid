using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class Manager_Input_2 : MonoBehaviour
{
    public static Manager_Input_2 Instance;

    public static Action OnSpawnRequest;
    public static Action OnStopSpawnRequest;

    private List<Tile> movementTiles = new List<Tile>();
    private Character_World movementCharacter;
    private Character characterToSpawn;

    private Tile highlightedTile;

    private InputState inputState = InputState.Default;

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        Tile.OnTileEntered += OnTileEntered;
        Tile.OnTileClicked -= OnTileClicked;
        Tile.OnTileClickedAlternate -= OnTileClickedAlternate;
    }

    public Coroutine Initialize()
    {
        return StartCoroutine(InitializeRoutine());
    }

    private IEnumerator InitializeRoutine()
    {
        ToggleInputState(InputState.Default);

        Tile.OnTileEntered += OnTileEntered;
        Tile.OnTileClicked += OnTileClicked;
        Tile.OnTileClickedAlternate += OnTileClickedAlternate;

        Debug.Log("Input Loaded");

        yield return null;
    }

    private void Update()
    {
        Controls();
        HardReset();
    }

    private void OnTileClicked(Tile tile)
    {
        switch (inputState)
        {
            case InputState.Default:
                ApplyDefaultEffect(tile);
                break;
            case InputState.Movement:
                OnTileClicked_Movement(tile);
                break;
            case InputState.Armor:
                ApplyDefaultEffect(tile);
                break;
            case InputState.Barrier:
                ApplyDefaultEffect(tile);
                break;
            case InputState.Bleed:
                ApplyDefaultEffect(tile);
                break;
            case InputState.Blinded:
                ApplyDefaultEffect(tile);
                break;
            case InputState.Burn:
                ApplyDefaultEffect(tile);
                break;
            case InputState.Reload:
                ApplyDefaultEffect(tile);
                break;
            case InputState.Root:
                ApplyDefaultEffect(tile);
                break;
            case InputState.Slowed:
                ApplyDefaultEffect(tile);
                break;
            case InputState.Stun:
                ApplyDefaultEffect(tile);
                break;
            case InputState.Venom:
                ApplyDefaultEffect(tile);
                break;
            case InputState.Initiative:
                OnTileClicked_Initiative(tile);
                break;
            case InputState.Spawning:
                OnTileClicked_Spawning(tile);
                break;
            case InputState.TrueDamage:
                ApplyDefaultEffect(tile);
                break;
            case InputState.CustomImage:
                OnTileClicked_CustomImage(tile);
                break;
            case InputState.SpellPierce:
                ApplyDefaultEffect(tile);
                break;
            case InputState.ArmorPierce:
                ApplyDefaultEffect(tile);
                break;
            default:
                break;
        }
    }

    private void OnTileClickedAlternate(Tile tile)
    {
        switch (inputState)
        {
            case InputState.Default:
                ApplyAlternateEffect(tile);
                break;
            case InputState.Movement:
                break;
            case InputState.Armor:
                ApplyAlternateEffect(tile);
                break;
            case InputState.Barrier:
                ApplyAlternateEffect(tile);
                break;
            case InputState.Bleed:
                ApplyAlternateEffect(tile);
                break;
            case InputState.Blinded:
                ApplyAlternateEffect(tile);
                break;
            case InputState.Burn:
                ApplyAlternateEffect(tile);
                break;
            case InputState.Reload:
                ApplyAlternateEffect(tile);
                break;
            case InputState.Root:
                ApplyAlternateEffect(tile);
                break;
            case InputState.Slowed:
                ApplyAlternateEffect(tile);
                break;
            case InputState.Stun:
                ApplyAlternateEffect(tile);
                break;
            case InputState.Venom:
                ApplyAlternateEffect(tile);
                break;
            case InputState.Initiative:
                break;
            case InputState.Spawning:
                break;
            case InputState.TrueDamage:
                ApplyAlternateEffect(tile);
                break;
            case InputState.CustomImage:
                break;
            case InputState.SpellPierce:
                ApplyAlternateEffect(tile);
                break;
            case InputState.ArmorPierce:
                ApplyAlternateEffect(tile);
                break;
            default:
                break;
        }
    }

    private void ToggleInputState(InputState newInputState)
    {
        if (inputState != newInputState)
            inputState = newInputState;
        else
            inputState = InputState.Default;

        Manager_Cursor.Instance.SetCursor(inputState);
    }

    private void ResetInputState()
    {
        ToggleInputState(InputState.Default);
        Manager_Cursor.Instance.ResetCursor();
    }

    private void Controls()
    {
        MovementControls();
        
        if (inputState == InputState.Movement)
        {
            return;
        }

        InitiativeControls();

        if (inputState == InputState.Initiative)
        {
            return;
        }

        CustomImageControls();

        if (inputState == InputState.CustomImage)
        {
            return;
        }

        SpawningControls();

        if (inputState == InputState.Spawning)
        {
            return;
        }

        EffectsControls();

        TooltipControls();
    }

    private void HardReset()
    {
        if (!Input.GetKeyDown(KeyCode.Equals))
        {
            return;
        }

        inputState = InputState.Default;

        ClearMovementCharacter();
        ClearMovementTiles();

        characterToSpawn = null;

        Manager_Cursor.Instance.ResetCursor();
    }

    #region Movement

    private void MovementControls()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift) && inputState == InputState.Default)
        {
            ToggleInputState(InputState.Movement);
        }

        if (Input.GetKeyUp(KeyCode.LeftShift) && inputState == InputState.Movement)
        {
            ResetInputState();
            ClearMovementTiles();
        }

        if (Input.GetMouseButtonDown(1) && inputState == InputState.Movement)
        {
            ClearMovementTiles();
        }
    }

    private void OnTileClicked_Movement(Tile tile)
    {
        if (movementCharacter == null)
        {
            SetNewMovement(tile);
            return;
        }

        ActivateMovement(tile);
    }

    private void SetNewMovement(Tile tile)
    {
        if (tile.World_Entity == null)
        {
            return;
        }

        Character_World character_World = (Character_World)tile.World_Entity;

        if (character_World == null)
        {
            return;
        }

        ClearMovementTiles();

        movementCharacter = character_World;
        movementCharacter.Tiles.ForEach(t => t.HighlightSelection(true));

        List<Tile> totalTiles = new List<Tile>();

        for (int tileIndex = 0; tileIndex < character_World.Tiles.Count; tileIndex++)
        {
            List<Tile> tiles = new List<Tile>();
            tiles.Add(character_World.Tiles[tileIndex]);

            int movement = character_World.GetMovement();

            int currentRadiusCheck = 0;
            while (currentRadiusCheck < movement && currentRadiusCheck < 50)
            {
                List<Tile> tiles2 = new List<Tile>();

                for (int i = 0; i < tiles.Count; i++)
                {
                    List<Tile> surroundingTiles = Manager_Grid_2.Instance.GetSurroundingAlliedTile(tiles[i], character_World.Character.IsPlayerTeam);

                    foreach (Tile surroundingTile in surroundingTiles)
                    {
                        if (!tiles2.Contains(surroundingTile))
                        {
                            tiles2.Add(surroundingTile);
                        }
                    }
                }

                foreach (Tile tile2 in tiles2)
                {
                    if (!tiles.Contains(tile2))
                    {
                        tiles.Add(tile2);
                    }
                }

                currentRadiusCheck++;
            }

            totalTiles.AddRange(tiles);
        }

        for (int i = totalTiles.Count - 1; i > 0; i--)
        {
            if (totalTiles[i].World_Entity != null)
            {
                totalTiles.RemoveAt(i);
            }
        }

        totalTiles.ForEach(st => st.Movement(true));

        movementTiles.AddRange(totalTiles);
    }

    private void ActivateMovement(Tile tile)
    {
        if (!Manager_Grid_2.Instance.RoomAvailable(tile, movementCharacter.Character.EntitySize, movementCharacter))
        {
            return;
        }

        movementCharacter.Tiles.ForEach(t => t.HighlightSelection(false));
        movementCharacter.SetPosition(tile);

        ClearMovementTiles();
        ClearMovementCharacter();
    }

    private void ClearMovementTiles()
    {
        movementTiles.ForEach(st => st.Movement(false));
        movementTiles.Clear();
        ClearMovementCharacter();
    }

    private void ClearMovementCharacter()
    {
        if (movementCharacter == null)
        {
            return;
        }

        movementCharacter.Tiles.ForEach(t => t.HighlightSelection(false));
        movementCharacter = null;
    }

    #endregion

    #region Effects

    private void EffectsControls()
    {
        EffectsInput();
    }

    private void EffectsInput()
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

    private void ApplyDefaultEffect(Tile tile)
    {
        Character_World character_World = tile.World_Entity as Character_World;

        if (character_World == null)
            return;

        switch (inputState)
        {
            case InputState.Default:
                int damageValue = Input.GetKey(KeyCode.LeftControl) ? 5 : 1;
                character_World.Damage(damageValue);
                break;
            case InputState.Armor:
                character_World.ApplyArmor();
                break;
            case InputState.Barrier:
                character_World.ApplyBarrier();
                break;
            case InputState.Bleed:
                character_World.ApplyBleed();
                break;
            case InputState.Blinded:
                character_World.ApplyBlinded();
                break;
            case InputState.Burn:
                character_World.ApplyBurn();
                break;
            case InputState.Reload:
                character_World.ApplyReloading();
                break;
            case InputState.Root:
                character_World.ApplyRooted();
                break;
            case InputState.Slowed:
                character_World.ApplySlowed();
                break;
            case InputState.Stun:
                character_World.ApplyStunned();
                break;
            case InputState.Venom:
                character_World.ApplyVenom();
                break;
            case InputState.TrueDamage:
                int trueDamageValue = Input.GetKey(KeyCode.LeftControl) ? 5 : 1;
                character_World.Damage(trueDamageValue, true, true);
                break;
            case InputState.SpellPierce:
                int SpellPierceDamageValue = Input.GetKey(KeyCode.LeftControl) ? 5 : 1;
                character_World.Damage(SpellPierceDamageValue, true, false);
                break;
            case InputState.ArmorPierce:
                int ArmorPierceDamageValue = Input.GetKey(KeyCode.LeftControl) ? 5 : 1;
                character_World.Damage(ArmorPierceDamageValue, false, true);
                break;
            default:
                break;
        }
    }

    private void ApplyAlternateEffect(Tile tile)
    {
        Character_World character_World = tile.World_Entity as Character_World;

        if (character_World == null)
            return;

        switch (inputState)
        {
            case InputState.Default:
                int healingValue = Input.GetKey(KeyCode.LeftControl) ? 5 : 1;
                character_World.Heal(healingValue);
                break;
            case InputState.Bleed:
                character_World.CleanseBleed();
                break;
            case InputState.Blinded:
                character_World.CleanseBlinded();
                break;
            case InputState.Burn:
                character_World.CleanseBurn();
                break;
            case InputState.Reload:
                character_World.CleanseReload();
                break;
            case InputState.Root:
                character_World.CleanseRoot();
                break;
            case InputState.Slowed:
                character_World.CleanseSlowed();
                break;
            case InputState.Stun:
                character_World.CleanseStunned();
                break;
            case InputState.Venom:
                character_World.CleanseVenom();
                break;
            default:
                break;
        }
    }

    #endregion

    #region Spawning

    private void SpawningControls()
    {
        if (Input.GetKeyDown(KeyCode.Z) && inputState == InputState.Default)
        {
            ToggleInputState(InputState.Spawning);
            OnSpawnRequest?.Invoke();
        }

        if (Input.GetMouseButtonDown(1) && inputState == InputState.Spawning)
        {
            OnStopSpawnRequest?.Invoke();
            ResetInputState();
        }
    }

    private void OnTileClicked_Spawning(Tile tile)
    {
        if (characterToSpawn == null)
        {
            return;
        }

        if (tile.HasWorldEntity)
        {
            return;
        }

        Manager_Characters_2.Instance.SpawnCharacter(characterToSpawn, tile.transform.position);
    }

    public void SetCharacterToSpawn(Character character)
    {
        characterToSpawn = character;
    }

    #endregion

    #region Tooltip

    private void OnTileEntered(Tile tile)
    {
        highlightedTile = tile;
    }

    private void TooltipControls()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            Manager_Tooltip.Instance.SetToolTip(highlightedTile);
        }
        else
        {
            Manager_Tooltip.Instance.ClearTooltip();
        }
    }

    #endregion

    #region Initiative

    private void InitiativeControls()
    {
        if (Input.GetKeyDown(KeyCode.LeftAlt) && inputState == InputState.Default)
        {
            ToggleInputState(InputState.Initiative);
        }

        if (Input.GetKeyUp(KeyCode.LeftAlt) && inputState == InputState.Initiative)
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
        if (Input.GetKeyDown(KeyCode.RightAlt) && inputState == InputState.Default)
        {
            ToggleInputState(InputState.CustomImage);
        }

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
}