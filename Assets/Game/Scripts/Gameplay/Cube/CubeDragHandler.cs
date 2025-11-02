using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zenject;
using DG.Tweening;

[RequireComponent(typeof(CubeView))]
public class CubeDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerDownHandler
{
    [Header("Ghost settings")]
    [SerializeField] private Canvas rootCanvas;
    [SerializeField] private GameObject ghostPrefab;

    private CubeView _view;
    private RectTransform _ghostRect;
    private GameObject _ghost;
    private ScrollRect _parentScrollRect;
    private bool _isDragging;
    private Vector2 _offset;

    [Inject] private CubeSpawner _spawner;
    [Inject] private TowerManager _tower;
    [Inject] private HoleZone _hole;
    [Inject] private UIManager _ui;

    void Awake()
    {
        _view = GetComponent<CubeView>();
        if (rootCanvas == null)
            rootCanvas = GetComponentInParent<Canvas>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rootCanvas.transform as RectTransform, eventData.position, rootCanvas.worldCamera, out var local);
        var worldPos = rootCanvas.transform.TransformPoint(local);
        _offset = (Vector2)worldPos - (Vector2)transform.position;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        _isDragging = true;
        _parentScrollRect = _spawner.GetScrollRect();
        if (_parentScrollRect != null) _parentScrollRect.enabled = false;
        CreateGhost(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!_isDragging || _ghostRect == null) return;

        RectTransform canvasRect = rootCanvas.transform as RectTransform;
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, eventData.position, rootCanvas.worldCamera, out localPoint);
        _ghostRect.anchoredPosition = localPoint;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        _isDragging = false;
        if (_parentScrollRect != null) _parentScrollRect.enabled = true;

        Vector2 screenPos = eventData.position;

        // Attempt to place cube in tower
        if (_tower != null && _tower.CanPlaceAtScreenPoint(_view, screenPos, rootCanvas.worldCamera))
        {
            bool placedSuccessfully = _tower.PlaceCubeFromPool(_view, screenPos, rootCanvas.worldCamera);

            if (placedSuccessfully)
            {
                _ui?.ShowMessage(LocalizationKeys.CubePlaced);
                DestroyGhost();
                return;
            }
            else
            {
                _ui?.ShowMessage(LocalizationKeys.TowerTooHigh);
                PlayMissAnimation();
            }
        }
        else
        {
            _ui?.ShowMessage(LocalizationKeys.CubeMissed);
            PlayMissAnimation();
        }
    }

    private void PlayMissAnimation()
    {
        if (_ghostRect != null)
        {
            _ghostRect.DOScale(0f, 0.35f)
                .SetEase(Ease.InBack)
                .OnComplete(DestroyGhost);
        }
        else
        {
            DestroyGhost();
        }
    }

    private void CreateGhost(PointerEventData eventData)
    {
        if (ghostPrefab == null || rootCanvas == null) return;

        _ghost = Instantiate(ghostPrefab, rootCanvas.transform);
        _ghostRect = _ghost.GetComponent<RectTransform>();

        _ghostRect.sizeDelta = _view.RectTransform.sizeDelta;

        var img = _ghost.GetComponent<Image>();
        if (img && _view.Image != null) img.sprite = _view.Image.sprite;

        RectTransform canvasRect = rootCanvas.transform as RectTransform;
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, eventData.position, rootCanvas.worldCamera, out localPoint);
        _ghostRect.anchoredPosition = localPoint;
    }

    private void DestroyGhost()
    {
        if (_ghost) Destroy(_ghost);
        _ghost = null;
        _ghostRect = null;
    }
}