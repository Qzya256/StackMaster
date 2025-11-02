using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

[RequireComponent(typeof(CubeView))]
public class TowerCubeDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private Canvas rootCanvas;
    [SerializeField] private GameObject ghostPrefab;

    private CubeView _view;
    private RectTransform _ghostRect;
    private GameObject _ghost;
    private Vector2 _startPos;

    private HoleZone _hole;
    private TowerManager _tower;
    private UIManager _ui;

    private void Awake()
    {
        _view = GetComponent<CubeView>();
        if (rootCanvas == null)
            rootCanvas = GetComponentInParent<Canvas>();
    }

    // Manual dependency injection for tower cubes
    public void ManualInject(HoleZone hole, TowerManager tower, UIManager ui, GameObject ghostPrefabRef = null)
    {
        _hole = hole;
        _tower = tower;
        _ui = ui;

        if (ghostPrefabRef != null)
            ghostPrefab = ghostPrefabRef;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        _startPos = _view.RectTransform.anchoredPosition;
        CreateGhost(eventData);
        _view.Image.DOFade(0.3f, 0.2f);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (_ghostRect == null) return;

        RectTransform canvasRect = rootCanvas.transform as RectTransform;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, eventData.position, rootCanvas.worldCamera, out var localPoint);
        _ghostRect.anchoredPosition = localPoint;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Vector2 screenPos = eventData.position;

        if (_hole == null)
        {
            ReturnToStartPosition();
            return;
        }

        if (rootCanvas?.worldCamera == null)
        {
            ReturnToStartPosition();
            return;
        }

        // Remove cube if dropped in hole
        if (_hole.IsScreenPointInside(screenPos, rootCanvas.worldCamera))
        {
            _tower?.RemoveCube(_view);
            _ui?.ShowMessage(LocalizationKeys.CubeThrownInHole);
            DestroyGhost();
            return;
        }

        ReturnToStartPosition();
    }

    private void ReturnToStartPosition()
    {
        _view.Image.DOFade(1f, 0.2f);
        _view.RectTransform.DOAnchorPos(_startPos, 0.3f).SetEase(Ease.OutBack);
        DestroyGhost();
    }

    private void CreateGhost(PointerEventData eventData)
    {
        if (ghostPrefab == null || rootCanvas == null) return;

        _ghost = Instantiate(ghostPrefab, rootCanvas.transform);
        _ghostRect = _ghost.GetComponent<RectTransform>();
        _ghostRect.sizeDelta = _view.RectTransform.sizeDelta;

        var img = _ghost.GetComponent<Image>();
        if (img && _view.Image != null)
            img.sprite = _view.Image.sprite;

        RectTransform canvasRect = rootCanvas.transform as RectTransform;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, eventData.position, rootCanvas.worldCamera, out var localPoint);
        _ghostRect.anchoredPosition = localPoint;
    }

    private void DestroyGhost()
    {
        if (_ghost) Destroy(_ghost);
        _ghost = null;
        _ghostRect = null;
    }
}