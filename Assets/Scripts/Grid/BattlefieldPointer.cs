using System;
using UnityEngine;

public class BattlefieldPointer : MonoBehaviour
{
    [SerializeField] private Camera battlefieldCamera;

    private readonly Plane battlefieldPlane = new Plane(
        Vector3.forward,
        Vector3.zero
    );

    private BattlefieldGrid grid;

    public GridTile HoveredTile { get; private set; }

    public event Action<GridTile, GridTile> HoveredTileChanged;

    public void Initialize(BattlefieldGrid grid)
    {
        SetHoveredTile(null);

        this.grid = grid;
    }

    public GridTile GetCurrentTile()
    {
        if (!isActiveAndEnabled)
        {
            return null;
        }

        return ResolveHoveredTile();
    }

    private void LateUpdate()
    {
        SetHoveredTile(ResolveHoveredTile());
    }

    private GridTile ResolveHoveredTile()
    {
        if (grid == null)
        {
            return null;
        }

        if (!DisplayMousePosition.TryGetPosition(
                battlefieldCamera,
                out Vector2 mousePosition))
        {
            return null;
        }

        Ray ray = battlefieldCamera.ScreenPointToRay(mousePosition);

        if (!battlefieldPlane.Raycast(ray, out float distance))
        {
            return null;
        }

        Vector3 worldPosition = ray.GetPoint(distance);

        return grid.GetTile(
            new Vector2(worldPosition.x, worldPosition.y)
        );
    }

    private void SetHoveredTile(GridTile tile)
    {
        if (HoveredTile == tile)
        {
            return;
        }

        GridTile previousTile = HoveredTile;

        HoveredTile = tile;

        HoveredTileChanged?.Invoke(previousTile, HoveredTile);
    }

    private void OnDisable()
    {
        SetHoveredTile(null);
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            SetHoveredTile(null);
        }
    }
}