using DG.Tweening.Core.Easing;
using UnityEngine;
using Zenject;

public class GameInstaller : MonoInstaller
{
    [Header("Config / Scene references")]
    [SerializeField] private GameConfig gameConfig;
    [SerializeField] private UIManager uiManager;
    [SerializeField] private TowerManager towerManager;
    [SerializeField] private CubeSpawner cubeSpawner;
    [SerializeField] private HoleZone holeZone;
    [SerializeField] private LocalizationService localizationService;

    public override void InstallBindings()
    {
        // Config
        if (gameConfig != null) Container.BindInstance(gameConfig).AsSingle();

        // Scene singletons
        if (uiManager != null) Container.BindInstance(uiManager).AsSingle();
        if (towerManager != null) Container.BindInstance(towerManager).AsSingle();
        if (cubeSpawner != null) Container.BindInstance(cubeSpawner).AsSingle();
        if (holeZone != null) Container.BindInstance(holeZone).AsSingle();
        if (localizationService != null) Container.BindInstance(localizationService).AsSingle();

        // Core services
        Container.Bind<ISaveManager>().To<SaveManager>().AsSingle().NonLazy();

    }

}
