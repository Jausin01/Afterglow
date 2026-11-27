using UnityEngine;

[CreateAssetMenu(fileName = "RoomPalete", menuName = "Scriptable Objects/RoomPalete")]
public class RoomPalete : ScriptableObject
{
    [SerializeField] private Color[] activeColors;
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
        return Opaque(activeColors[index]);
    }

    private Color Opaque(Color color)
    {
        color.a = 1f;
        return color;
    }
}
