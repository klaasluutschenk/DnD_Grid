using UnityEngine;
using System;
using System.Collections.Generic;

public class Tile : MonoBehaviour
{
    #region Old

    public World_Entity World_Entity => worldEntity;
    public bool IsSelected => isSelected;
    public bool IsHiglighted => isHighlighted;
    public bool IsMovement => isMovement;
    public Vector2 GridPosition => gridPosition;
    public Transform DetectionCube => transform_detectionCube;
    public bool HasWorldEntity => worldEntity != null;

    [SerializeField] private GameObject gameObject_Selected = default;
    [SerializeField] private GameObject gameObject_Movement = default;
    [SerializeField] private Transform transform_detectionCube = default;

    private World_Entity worldEntity;

    private bool isSelected = false;
    private bool isHighlighted = false;
    private bool isMovement = false;

    private Vector2 gridPosition;

    public void Setup(Vector2 gridPosition)
    {
        this.gridPosition = gridPosition;
    }

    public void SetWorldEntity(World_Entity worldEntity)
    {
        this.worldEntity = worldEntity;
    }

    public void ClearEntity()
    {
        worldEntity = null;
    }

    public void Select(bool temp)
    {
        OnTileClicked?.Invoke(this);
    }

    public void Movement(bool isMovement)
    {
        if (this.isMovement == isMovement)
            return;

        this.isMovement = isMovement;

        gameObject_Movement.SetActive(isMovement);
    }

    #endregion

    #region new

    public static Action<Tile> OnTileHighlighted;
    public static Action<Tile> OnTileSelected;
    public static Action<Tile> OnTileClicked;
    public static Action<Tile> OnTileClickedAlternate;
    public static Action<Tile> OnTileEntered;
    public static Action<Tile> OnTileExited;

    public Tile UpNeighbour => upNeighbour;
    public Tile RightNeighbour => rightNeighbour;
    public Tile DownNeighbour => downNeighbour;
    public Tile LeftNeighbour => leftNeighbour;
    public List<Tile> Neigbours => neighbours;

    [SerializeField] private GameObject gameObject_Highlighted = default;

    private Tile upNeighbour;
    private Tile rightNeighbour;
    private Tile downNeighbour;
    private Tile leftNeighbour;
    private List<Tile> neighbours;

    private void OnMouseEnter()
    {
        Highlight(true);

        OnTileEntered?.Invoke(this);
    }

    private void OnMouseOver()
    {
        if(Input.GetMouseButtonDown(0))
        {
            OnTileClicked?.Invoke(this);
        }

        if(Input.GetMouseButtonDown(1))
        {
            OnTileClickedAlternate?.Invoke(this);
        }
    }

    private void OnMouseExit()
    {
        Highlight(false);
        OnTileExited?.Invoke(this);
    }

    public void Highlight(bool isHighlighted)
    {
        gameObject_Highlighted.SetActive(isHighlighted);

        OnTileHighlighted?.Invoke(this);
    }

    public void HighlightSelection(bool isSelected)
    {
        gameObject_Selected.SetActive(isSelected);

        OnTileSelected?.Invoke(this);
    }

    public void SetNeighbours()
    {
        neighbours = new List<Tile>();

        upNeighbour = Manager_Grid_2.Instance.GetNeighbour(this, Vector2.up);

        if (upNeighbour != null)
            neighbours.Add(upNeighbour);

        rightNeighbour = Manager_Grid_2.Instance.GetNeighbour(this, Vector2.right);

        if (rightNeighbour != null)
            neighbours.Add(rightNeighbour);

        downNeighbour = Manager_Grid_2.Instance.GetNeighbour(this, -Vector2.up);

        if (downNeighbour != null)
            neighbours.Add(downNeighbour);

        leftNeighbour = Manager_Grid_2.Instance.GetNeighbour(this, -Vector2.right);

        if (leftNeighbour != null)
            neighbours.Add(leftNeighbour);
    }

    public void RemoveNeighbour(Tile tile)
    {
        if (neighbours.Contains(tile))
        {
            neighbours.Remove(tile);
        }

        if (upNeighbour == tile)
        {
            upNeighbour = null;
        }

        if (rightNeighbour == tile)
        {
            rightNeighbour = null;
        }

        if (downNeighbour == tile)
        {
            downNeighbour = null;
        }

        if (leftNeighbour == tile)
        {
            leftNeighbour = null;
        }

    }


    #endregion
}
