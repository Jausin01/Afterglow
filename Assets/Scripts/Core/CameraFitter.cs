using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFitter : MonoBehaviour
{
    [SerializeField] private RoomView roomView;
    [SerializeField] private float padding = 0.5f;
    [SerializeField, Range(0f, 0.4f)] private float topMargin = 0.15f;
    [SerializeField, Range(0f, 0.4f)] private float bottomMargin = 0.05f;

    private Camera cam;

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    private void OnEnable()
    {
        roomView.Built += Fit;
    }

    private void OnDisable()
    {
        roomView.Built -= Fit;
    }

    private void Fit()
    {
        Bounds bounds = roomView.WorldBounds;
        float freeFraction = 1f - topMargin - bottomMargin;

        float heightForRoom = (bounds.size.y + padding * 2f) / freeFraction;
        float heightForWidth = (bounds.size.x + padding * 2f) / cam.aspect;
        float visibleHeight = Mathf.Max(heightForRoom, heightForWidth);

        cam.orthographicSize = visibleHeight / 2f;

        float shift = (bottomMargin - topMargin) * visibleHeight / 2f;
        Vector3 position = transform.position;
        position.x = bounds.center.x;
        position.y = bounds.center.y - shift;
        transform.position = position;
    }
}
