using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

public sealed class MovementResult
{
    public IReadOnlyDictionary<Vector2Int, int>
        TraversalDistances
    { get; }

    public IReadOnlyList<Vector2Int>
        ReachableDestinations
    { get; }

    public IReadOnlyList<Vector2Int>
        UnreachableDestinations
    { get; }

    public IReadOnlyList<Vector2Int>
        BlockedDestinations
    { get; }

    internal MovementResult(
        Dictionary<Vector2Int, int> traversalDistances,
        List<Vector2Int> reachableDestinations,
        List<Vector2Int> unreachableDestinations,
        List<Vector2Int> blockedDestinations)
    {
        TraversalDistances =
            new ReadOnlyDictionary<Vector2Int, int>(
                traversalDistances);

        ReachableDestinations =
            reachableDestinations.AsReadOnly();

        UnreachableDestinations =
            unreachableDestinations.AsReadOnly();

        BlockedDestinations =
            blockedDestinations.AsReadOnly();
    }
}