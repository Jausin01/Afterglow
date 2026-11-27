using System.Collections.Generic;
using UnityEngine;

public class SpawnPlanner
{
    private const int MinStartExitDistance = 4;
    public void Place(RoomData room, int forcedStartX)
    {
        Vector2Int start = ChooseStart(room, forcedStartX);

        room.StartPos = start;
        room.ExitPos = ChooseExit(room, start);
    }

    private Vector2Int ChooseStart(RoomData room, int forcedStartX)
    {
        int x = forcedStartX;

        if (x < 0 || x >= room.Width)
        {
            x = Random.Range(0, room.Width);
        }

        return new Vector2Int(x, 0);
    }

    private Vector2Int ChooseExit(RoomData room, Vector2Int start)
    {
        int topY = room.Height - 1;
        List<Vector2Int> topRow = new List<Vector2Int>();
        List<Vector2Int> farEnough = new List<Vector2Int>();

        for (int x = 0; x < room.Width; x++)
        {
            Vector2Int candidate = new Vector2Int(x, topY);

            topRow.Add(candidate);

            if (GridUtils.Distance(start, candidate) >= MinStartExitDistance)
            {
                farEnough.Add(candidate);
            }
        }

        List<Vector2Int> options = farEnough;

        if (options.Count == 0)
        {
            options = topRow;
        }

        return options[Random.Range(0, options.Count)];
    }

}
