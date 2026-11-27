using System.Collections.Generic;
using UnityEngine;

public class RouteExtender
{
    private struct Bump
    {
        public int Index;
        public Vector2Int First;
        public Vector2Int Second;
    }
    public void Extend(List<Vector2Int> route, RoomData room, float fillTarget)
    {
        bool[,] occupied = CreateOccupied(route, room);
        int totalTiles = room.Width * room.Height;

        while ((float)route.Count / totalTiles < fillTarget)
        {
            List<Bump> bumps = FindBumps(route, room, occupied);

            if (bumps.Count == 0)
            {
                break;
            }

            Bump chosen = bumps[Random.Range(0, bumps.Count)];
            ApplyBump(route, occupied, chosen);
        }
    }
    private bool[,] CreateOccupied(List<Vector2Int> route, RoomData room)
    {
        bool[,] occupied = new bool[room.Width, room.Height];

        for (int i = 0; i < route.Count; i++)
        {
            occupied[route[i].x, route[i].y] = true;
        }

        return occupied;
    }

    private List<Bump> FindBumps(List<Vector2Int> route, RoomData room, bool[,] occupied)
    {
        List<Bump> bumps = new List<Bump>();

        for (int i = 0; i < route.Count - 1; i++)
        {
            Vector2Int a = route[i];
            Vector2Int b = route[i + 1];
            Vector2Int[] sides = GetSides(b - a);

            for (int s = 0; s < sides.Length; s++)
            {
                Vector2Int c = a + sides[s];
                Vector2Int e = b + sides[s];

                if (IsFree(c, room, occupied) && IsFree(e, room, occupied))
                {
                    Bump bump = new Bump();
                    bump.Index = i;
                    bump.First = c;
                    bump.Second = e;
                    bumps.Add(bump);
                }
            }
        }

        return bumps;
    }

    private Vector2Int[] GetSides(Vector2Int direction)
    {
        if (direction.x != 0)
        {
            return new Vector2Int[] { Vector2Int.up, Vector2Int.down };
        }

        return new Vector2Int[] { Vector2Int.left, Vector2Int.right };
    }

    private bool IsFree(Vector2Int position, RoomData room, bool[,] occupied)
    {
        return room.IsInside(position) && !occupied[position.x, position.y];
    }

    private void ApplyBump(List<Vector2Int> route, bool[,] occupied, Bump bump)
    {
        route.Insert(bump.Index + 1, bump.First);
        route.Insert(bump.Index + 2, bump.Second);

        occupied[bump.First.x, bump.First.y] = true;
        occupied[bump.Second.x, bump.Second.y] = true;
    }
}
