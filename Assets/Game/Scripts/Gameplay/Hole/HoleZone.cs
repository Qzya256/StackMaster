using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class HoleZone : MonoBehaviour
{
    private RectTransform _rect;

    void Awake()
    {
        _rect = GetComponent<RectTransform>();
    }

    public bool IsScreenPointInside(Vector2 screenPoint, Camera cam)
    {
        Vector2 local;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_rect, screenPoint, cam, out local))
        {
            return false;
        }

        Vector2 center = _rect.rect.center;
        float x = local.x - center.x;
        float y = local.y - center.y;
        float rx = _rect.rect.width * 0.5f;
        float ry = _rect.rect.height * 0.5f;

        float val = (x * x) / (rx * rx) + (y * y) / (ry * ry);
        bool inside = val <= 1f;
        return inside;
    }
}