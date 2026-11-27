using UnityEngine;
using UnityEngine.InputSystem;

public class RoomTester : MonoBehaviour
{
    [SerializeField] private RoomView roomView;
    [SerializeField] private RoomPalete palette;
    [SerializeField] private int width = 5;
    [SerializeField] private int height = 7;
    [SerializeField, Range(0f, 1f)] private float fillTarget = 0.7f;
    [SerializeField, Range(0f, 1f)] private float directBias = 0.8f;
    [SerializeField, Range(0f, 1f)] private float coinChance = 0.1f;
    [SerializeField] private PlayerController player;

    private RoomGenerator generator = new RoomGenerator();

    private void Start()
    {
        player.Stepped += tile => Debug.Log("Stepped " + tile.GridPos);
        player.CoinCollected += () => Debug.Log("Coin!");
        player.ReachedExit += () => Debug.Log("Exit reached");
        player.Died += () => Debug.Log("Died");

        Regenerate();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Regenerate();
        }
    }

    private void Regenerate()
    {
        RoomSettings settings = new RoomSettings(width, height, fillTarget, directBias, coinChance);
        RoomData room = generator.Generate(settings);
        roomView.Build(room, palette);

        roomView.Build(room, palette);
        player.Spawn(room);
    }
}