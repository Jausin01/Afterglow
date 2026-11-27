using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private RoomView roomView;
    [SerializeField] private RoomPalete palette;
    [SerializeField] private PlayerController player;
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private HighScoreManager highScoreManager;

    private readonly RoomGenerator generator = new RoomGenerator();
    private readonly DifficultyCurve difficulty = new DifficultyCurve();

    private RoomData currentRoom;
    private int roomIndex;

    public event Action<int, bool> GameOver;

    private void OnEnable()
    {
        player.ReachedExit += OnReachedExit;
        player.Died += OnDied;
    }

    private void OnDisable()
    {
        player.ReachedExit -= OnReachedExit;
        player.Died -= OnDied;
    }

    private void Start()
    {
        StartRun();
    }

    public void StartRun()
    {
        roomIndex = 0;
        generator.ForcedStartX = -1;
        scoreManager.ResetScore();

        BuildRoom();
    }

    private void BuildRoom()
    {
        RoomSettings settings = difficulty.GetSettings(roomIndex);

        currentRoom = generator.Generate(settings);
        roomView.Build(currentRoom, palette);
        player.Spawn(currentRoom);
    }

    private void OnReachedExit()
    {
        generator.ForcedStartX = currentRoom.ExitPos.x;
        roomIndex++;

        BuildRoom();
    }

    private void OnDied()
    {
        bool isNewRecord = highScoreManager.Submit(scoreManager.Score);

        GameOver?.Invoke(scoreManager.Score, isNewRecord);
    }
}
