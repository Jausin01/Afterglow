using System.Collections.Generic;
using UnityEngine;

public class RoomGenerator
{
    private readonly SpawnPlanner spawnPlanner = new SpawnPlanner();
    private readonly RouteBuilder routeBuilder = new RouteBuilder();
    private readonly RouteExtender routeExtender = new RouteExtender();
    private readonly CoinPlacer coinPlacer = new CoinPlacer();

    public int ForcedStartX { get; set; } = -1;

    public RoomData Generate(RoomSettings settings)
    {
        RoomData room = new RoomData(settings.Width, settings.Height);

        spawnPlanner.Place(room, ForcedStartX);

        List<Vector2Int> route = routeBuilder.Build(room, settings.DirectBias);
        routeExtender.Extend(route, room, settings.FillTarget);

        ApplyRoute(room, route);
        coinPlacer.Place(room, settings.CoinChance);

        return room;
    }

    private void ApplyRoute(RoomData room, List<Vector2Int> route)
    {
        for (int i = 0; i < route.Count; i++)
        {
            room.SetState(route[i], TileState.Active);
        }

        room.SetState(room.ExitPos, TileState.Exit);
    }
}