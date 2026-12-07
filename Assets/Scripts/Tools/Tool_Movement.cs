
using System.Collections.Generic;

public class Tool_Movement
{
    private Character_World selectedCharacter;
    private readonly List<Tile> highlightedTiles = new();

    public void HandleClick(Tile tile)
    {
        if (selectedCharacter == null)
        {
            SelectCharacter(tile);
            return;
        }

        MoveCharacter(tile);
    }

    public void CancelSelection()
    {
        ClearMovementTiles();
        ClearCharacter();
    }

    public void Exit()
    {
        CancelSelection();
    }

    private void SelectCharacter(Tile tile)
    {
        if (tile.World_Entity == null)
        {
            return;
        }

        Character_World character_World = tile.World_Entity as Character_World;

        if (character_World == null)
        {
            return;
        }

        ClearMovementTiles();

        selectedCharacter = character_World;
        selectedCharacter.Tiles.ForEach(t => t.HighlightSelection(true));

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

        highlightedTiles.AddRange(totalTiles);
    }

    private void MoveCharacter(Tile tile)
    {
        if (!Manager_Grid_2.Instance.RoomAvailable(tile, selectedCharacter.Character.EntitySize, selectedCharacter))
        {
            return;
        }

        selectedCharacter.Tiles.ForEach(t => t.HighlightSelection(false));
        selectedCharacter.SetPosition(tile);

        CancelSelection();
    }

    private void ClearMovementTiles()
    {
        highlightedTiles.ForEach(st => st.Movement(false));
        highlightedTiles.Clear();
    }

    private void ClearCharacter()
    {
        if (selectedCharacter == null)
        {
            return;
        }

        selectedCharacter.Tiles.ForEach(t => t.HighlightSelection(false));
        selectedCharacter = null;
    }
}
