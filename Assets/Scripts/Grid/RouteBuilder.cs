using System.Collections.Generic;
using UnityEngine;

public class RouteBuilder
{
    public List<Vector2Int> Build(RoomData room, float directBias)
    {
        bool[,] visited = new bool[room.Width, room.Height];
        List<Vector2Int> route = new List<Vector2Int>();

        FindRoute(room.StartPos,room,visited,route,directBias);

        return route;
    }

    private bool FindRoute(Vector2Int current, RoomData room, bool[,] visited, List<Vector2Int> route, float directBias)
    {
        visited[current.x, current.y] = true;
        route.Add(current);

        if (current == room.ExitPos)
        {
            return true;
        }

        List<Vector2Int> neighbors = GetNeighbors(current, room, visited, directBias);

        for (int i = 0; i < neighbors.Count; ++i)
        {
            if (FindRoute(neighbors[i], room, visited, route, directBias))
            {
                return true;
            }
        }
        route.RemoveAt(route.Count - 1);
        return false;
    }

    private List<Vector2Int> GetNeighbors(Vector2Int current, RoomData room, bool[,] visited, float directBias)
    {
        List<Vector2Int> neighbors = new List<Vector2Int>();

        for (int i = 0; i < GridUtils.Directions.Length; i++)
        {
            Vector2Int next = current + GridUtils.Directions[i];

            if (room.IsInside(next) && !visited[next.x, next.y])
            {
                neighbors.Add(next);
            }
        }

        GridUtils.Shuffle(neighbors);

        if (neighbors.Count > 1 && Random.value < directBias)
        {
            MoveClosestToFront(neighbors, room.ExitPos);
        }

        return neighbors;
    }

    private void MoveClosestToFront(List<Vector2Int> neighbors, Vector2Int target)
    {
        int bestIndex = 0;
        int bestDistance = GridUtils.Distance(neighbors[0], target);

        for (int i = 1; i < neighbors.Count; i++)
        {
            int distance = GridUtils.Distance(neighbors[i], target);

            if (distance < bestDistance)
            {
                bestDistance = distance;
                bestIndex = i;
            }
        }

        Vector2Int temp = neighbors[0];
        neighbors[0] = neighbors[bestIndex];
        neighbors[bestIndex] = temp;
    }

}
