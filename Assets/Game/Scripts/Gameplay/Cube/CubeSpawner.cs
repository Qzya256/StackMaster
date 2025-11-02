using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class CubeSpawner : MonoBehaviour
{
    [Header("Prefab & UI")]
    [SerializeField] private GameObject cubePrefab;
    [SerializeField] private RectTransform contentParent;
    [SerializeField] private ScrollRect scrollRect;

    [Header("Sprites for cubes")]
    [SerializeField] private List<Sprite> cubeSprites;

    [Inject] private GameConfig _config;
    [Inject] private DiContainer _container;

    private readonly List<GameObject> _spawned = new();

    void Start()
    {
        if (_config == null) return;
        FillPool();
    }

    public void FillPool()
    {
        ClearPool();

        int count = Mathf.Max(1, _config.bottomCount);
        var size = _config.cubeSize;

        for (int i = 0; i < count; i++)
        {
            var go = _container.InstantiatePrefab(cubePrefab, contentParent);
            var view = go.GetComponent<CubeView>();

            if (cubeSprites.Count > 0)
            {
                var sprite = cubeSprites[i % cubeSprites.Count];
                view.Setup(sprite, i % cubeSprites.Count, size);
            }

            _spawned.Add(go);
        }

        float itemSpacing = 10f;
        float totalWidth = count * (size.x + itemSpacing) + itemSpacing;
        contentParent.sizeDelta = new Vector2(totalWidth, contentParent.sizeDelta.y);
    }

    public void ClearPool()
    {
        foreach (var g in _spawned)
            if (g) Destroy(g);
        _spawned.Clear();
    }

    public ScrollRect GetScrollRect() => scrollRect;
}
