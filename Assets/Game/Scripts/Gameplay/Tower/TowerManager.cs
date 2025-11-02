using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using Zenject;

public class TowerManager : MonoBehaviour
{
    private const string SAVE_KEY = "tower_state";

    [Header("Area & settings")]
    [SerializeField] private RectTransform towerArea;
    [SerializeField] private RectTransform towerContainer;
    [SerializeField] private float cubeSide = 100f;
    [SerializeField] private float horizontalMaxOffsetFactor = 0.5f;
    [SerializeField] private GameObject ghostPrefabReference;
    [SerializeField] private GameObject cubePrefabReference;

    [Header("Placement zone settings")]
    [SerializeField] private float placementZoneHeight = 100f;
    [SerializeField] private float placementZoneWidthMultiplier = 1.5f;

    [Header("Placement rules")]
    [SerializeField] private PlacementRuleType currentRuleType = PlacementRuleType.Any;

    private readonly List<CubeView> _stacked = new();
    private IPlacementRule _currentPlacementRule;

    [Inject] private DiContainer _container;
    [Inject] private HoleZone _hole;
    [Inject] private UIManager _ui;
    [Inject] private ISaveManager _saveManager;
    [Inject] private GameConfig _config;

    public enum PlacementRuleType
    {
        Any,
        SameColor
    }

    private void Start()
    {
        SetPlacementRule(currentRuleType);
        LoadTowerState();
    }

    public void SetPlacementRule(PlacementRuleType ruleType)
    {
        currentRuleType = ruleType;
        _currentPlacementRule = ruleType switch
        {
            PlacementRuleType.SameColor => new SameColorPlacementRule(),
            _ => new AnyCubePlacementRule()
        };
    }

    public void SaveTowerState()
    {
        var data = new TowerSaveData();
        foreach (var cube in _stacked)
        {
            data.cubes.Add(new TowerSaveData.CubeData
            {
                spriteIndex = cube.spriteIndex,
                posX = cube.RectTransform.anchoredPosition.x,
                posY = cube.RectTransform.anchoredPosition.y
            });
        }
        _saveManager.Save(SAVE_KEY, JsonUtility.ToJson(data));
    }

    public void LoadTowerState()
    {
        string json = _saveManager.Load(SAVE_KEY);
        if (string.IsNullOrEmpty(json)) return;

        var data = JsonUtility.FromJson<TowerSaveData>(json);
        if (data?.cubes == null || data.cubes.Count == 0) return;

        _stacked.Clear();
        foreach (var cubeData in data.cubes)
        {
            if (cubeData.spriteIndex < 0 || cubeData.spriteIndex >= _config.bottomSprites.Count) continue;

            Sprite sprite = _config.bottomSprites[cubeData.spriteIndex];
            if (sprite == null) continue;

            var go = _container.InstantiatePrefab(cubePrefabReference, towerContainer);
            var view = go.GetComponent<CubeView>();
            view.Setup(sprite, cubeData.spriteIndex, _config.cubeSize);
            view.RectTransform.anchoredPosition = new Vector2(cubeData.posX, cubeData.posY);

            var towerDrag = go.AddComponent<TowerCubeDragHandler>();
            towerDrag.ManualInject(_hole, this, _ui, ghostPrefabReference);
            _stacked.Add(view);
        }
    }

    public bool CanPlaceAtScreenPoint(CubeView draggedCube, Vector2 screenPoint, Camera cam)
    {
        if (_stacked.Count == 0)
            return RectTransformUtility.RectangleContainsScreenPoint(towerArea, screenPoint, cam);

        var top = _stacked[^1];

        RectTransformUtility.ScreenPointToLocalPointInRectangle(towerContainer, screenPoint, cam, out Vector2 localPoint);

        Vector2 topSize = top.RectTransform.sizeDelta;
        Vector2 topPosition = top.RectTransform.anchoredPosition;

        var placementZone = new Rect(
            topPosition.x - topSize.x * placementZoneWidthMultiplier / 2,
            topPosition.y,
            topSize.x * placementZoneWidthMultiplier,
            placementZoneHeight
        );

        bool isInZone = placementZone.Contains(localPoint);
        bool satisfiesRule = _currentPlacementRule.CanPlace(draggedCube, top);

        return isInZone && satisfiesRule;
    }

    public bool PlaceCubeFromPool(CubeView poolCubeView, Vector2 screenPoint, Camera cam)
    {
        var go = _container.InstantiatePrefab(poolCubeView.gameObject, towerContainer);
        var view = go.GetComponent<CubeView>();

        int originalIndex = poolCubeView.spriteIndex;
        if (_config.bottomSprites.Count > originalIndex && originalIndex >= 0)
        {
            view.Setup(_config.bottomSprites[originalIndex], originalIndex, _config.cubeSize);
        }

        RectTransformUtility.ScreenPointToLocalPointInRectangle(towerContainer, screenPoint, cam, out Vector2 local);

        float targetX, targetY;

        if (_stacked.Count == 0)
        {
            // First cube placement
            targetX = local.x;
            targetY = local.y;
        }
        else
        {
            // Calculate position with offset constraints
            var previousCube = _stacked[^1];
            var baseCube = _stacked[0];

            float previousX = previousCube.RectTransform.anchoredPosition.x;
            float baseX = baseCube.RectTransform.anchoredPosition.x;
            float maxRelativeOffset = cubeSide * horizontalMaxOffsetFactor;
            float maxTotalOffsetFromBase = cubeSide * horizontalMaxOffsetFactor;
            float randomOffset = Random.Range(-maxRelativeOffset, maxRelativeOffset);
            float desiredX = previousX + randomOffset;
            float minAllowedX = baseX - maxTotalOffsetFromBase;
            float maxAllowedX = baseX + maxTotalOffsetFromBase;

            targetX = Mathf.Clamp(desiredX, minAllowedX, maxAllowedX);
            targetY = previousCube.RectTransform.anchoredPosition.y + cubeSide;
        }

        // Screen bounds check
        if (IsCubeAboveScreen(targetY))
        {
            Destroy(go);
            return false;
        }

        // Setup drag components
        var towerDrag = go.AddComponent<TowerCubeDragHandler>();
        towerDrag.ManualInject(_hole, this, _ui, ghostPrefabReference);

        Destroy(go.GetComponent<CubeDragHandler>());

        // Animate placement
        view.RectTransform.anchoredPosition = new Vector2(targetX, targetY + 60f);
        view.RectTransform.localScale = Vector3.one * 0.9f;

        view.RectTransform.DOAnchorPosY(targetY, 0.35f).SetEase(Ease.OutBounce)
            .OnComplete(() => SaveTowerState());

        view.RectTransform.DOScale(Vector3.one, 0.2f);
        _stacked.Add(view);
        return true;
    }

    private bool IsCubeAboveScreen(float cubeBottomY)
    {
        float cubeTopY = cubeBottomY + cubeSide;
        Vector3 screenTopPosition = Camera.main.WorldToScreenPoint(
            towerContainer.TransformPoint(new Vector3(0, cubeTopY, 0)));
        return screenTopPosition.y > Screen.height - cubeSide * 0.1f;
    }

    public void RemoveCube(CubeView view)
    {
        int index = _stacked.IndexOf(view);
        if (index == -1) return;

        Destroy(view.gameObject);
        var sequence = DOTween.Sequence();

        // Animate cubes above downward
        for (int i = index + 1; i < _stacked.Count; i++)
        {
            var above = _stacked[i];
            float newY = above.RectTransform.anchoredPosition.y - cubeSide;
            sequence.Join(above.RectTransform.DOAnchorPosY(newY, 0.35f).SetEase(Ease.InOutSine));
        }

        _stacked.RemoveAt(index);
        _ui?.ShowMessage(LocalizationKeys.CubeRemoved);
        sequence.OnComplete(SaveTowerState);
    }

    public bool TryRemoveTopByPredicate(System.Predicate<CubeView> predicate)
    {
        for (int i = _stacked.Count - 1; i >= 0; i--)
        {
            if (predicate(_stacked[i]))
            {
                Destroy(_stacked[i].gameObject);
                var sequence = DOTween.Sequence();

                for (int j = i + 1; j < _stacked.Count; j++)
                {
                    var cube = _stacked[j];
                    float newY = cube.RectTransform.anchoredPosition.y - cubeSide;
                    sequence.Join(cube.RectTransform.DOAnchorPosY(newY, 0.35f).SetEase(Ease.InOutSine));
                }

                _stacked.RemoveAt(i);
                sequence.OnComplete(SaveTowerState);
                return true;
            }
        }
        return false;
    }

    public int StackedCount => _stacked.Count;
}