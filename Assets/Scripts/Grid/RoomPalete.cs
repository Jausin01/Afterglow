using UnityEngine;

[CreateAssetMenu(fileName = "RoomPalete", menuName = "Scriptable Objects/RoomPalete")]
public class RoomPalete : ScriptableObject
{
    [SerializeField] private Color[] activeColors;
    [SerializeField] private Sprite[] activeSprites;
    [SerializeField, Range(0f, 0.5f)] private float brightnessJitter = 0.15f;
    [SerializeField] private Color usedColor = new Color(0.08f, 0.08f, 0.12f);
    [SerializeField] private Color exitColor = Color.white;
    [SerializeField] private Color startColor = new Color(0.2f, 1f, 0.4f);

    public Color UsedColor
    {
        get { return Opaque(usedColor); }
    }

    public Color ExitColor
    {
        get { return Opaque(exitColor); }
    }

    public Color StartColor
    {
        get { return Opaque(startColor); }
    }

    public Color GetRandomActiveColor()
    {
        if (activeColors == null || activeColors.Length == 0)
        {
            return Color.white;
        }

        int index = Random.Range(0, activeColors.Length);
        return Dim(Opaque(activeColors[index]));
    }

    public Sprite GetRandomActiveSprite()
    {
        if (activeSprites == null || activeSprites.Length == 0)
        {
            return null;
        }

        int index = Random.Range(0, activeSprites.Length);
        return activeSprites[index];
    }

    private Color Dim(Color color)
    {
        float factor = 1f - Random.Range(0f, brightnessJitter);

        return new Color(color.r * factor, color.g * factor, color.b * factor, 1f);
    }

    private Color Opaque(Color color)
    {
        color.a = 1f;
        return color;
    }
}