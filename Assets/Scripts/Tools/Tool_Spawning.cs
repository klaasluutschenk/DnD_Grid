using System;

public class Tool_Spawning
{
    public event Action OnEntered;
    public event Action OnExited;

    private Character selectedCharacter;

    public void SetCharacter(Character character)
    {
        selectedCharacter = character;
    }

    public void HandleClick(Tile tile)
    {
        if (!CanSpawnInTile(tile))
        {
            return;
        }

        SpawnCharacter(tile);
    }

    public void Enter()
    {
        OnEntered?.Invoke();
    }

    public void Exit()
    {
        selectedCharacter = null;
        OnExited?.Invoke();
    }

    private bool CanSpawnInTile(Tile tile)
    {
        if (selectedCharacter == null || tile == null)
            return false;

        if (tile.HasWorldEntity)
            return false;

        return true;
    }

    private void SpawnCharacter(Tile tile)
    {
        Manager_Characters_2.Instance.SpawnCharacter(
            selectedCharacter,
            tile.transform.position
        );
    }
}