using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image), typeof(RectTransform))]
public class CubeView : MonoBehaviour
{
    public int spriteIndex { get; private set; }
    private Image _image;
    private RectTransform _rect;

    void Awake()
    {
        _image = GetComponent<Image>();
        _rect = GetComponent<RectTransform>();
    }

    public void Setup(Sprite sprite, int index, Vector2 size)
    {
        spriteIndex = index;
        _image.sprite = sprite;
        _rect.sizeDelta = size;

        if (sprite != null)
        {
            _image.preserveAspect = true;
        }
    }

    public RectTransform RectTransform => _rect;
    public Image Image => _image;

    public void DestroyView() => Destroy(gameObject);
}