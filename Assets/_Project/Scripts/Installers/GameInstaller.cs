using UnityEngine;
using Zenject;

public class GameInstaller : MonoInstaller
{
    private const string EnemiesGroupName = "Enemies";

    [SerializeField] private PlayerConfig _playerConfig;
    [SerializeField] private EnemyConfig _enemyConfig;
    [SerializeField] private PlayerInputView _playerInputView;
    [SerializeField] private PlayerView _playerView;
    [SerializeField] private PatrolPointsView _patrolPointsView;
    [SerializeField] private EnemyView _enemyPrefab;
    [SerializeField] private KillCounterView _killCounterView;

    public override void InstallBindings()
    {
        BindConfigs();
        BindPlayer();
        BindEnemies();
        BindHud();
    }

    private void BindConfigs()
    {
        Container.BindInstance(_playerConfig);
        Container.BindInstance(_enemyConfig);
    }

    private void BindPlayer()
    {
        Container.BindInstance(_playerInputView);
        Container.BindInstance(_playerView);
        Container.BindInterfacesAndSelfTo<PlayerModel>().AsSingle();
        Container.BindInterfacesAndSelfTo<PlayerWeapon>().AsSingle();
        Container.BindInterfacesTo<PlayerMovementPresenter>().AsSingle();
        Container.BindInterfacesTo<PlayerAttackPresenter>().AsSingle();
    }

    private void BindEnemies()
    {
        Container.BindInstance(_patrolPointsView);
        Container.BindInterfacesAndSelfTo<TargetRegistry>().AsSingle();
        Container.BindFactory<EnemyView, EnemyView.Factory>().FromComponentInNewPrefab(_enemyPrefab)
            .UnderTransformGroup(EnemiesGroupName);
        Container.BindFactory<EnemyView, PatrolRoute, EnemyPresenter, EnemyPresenter.Factory>();
        Container.BindInterfacesAndSelfTo<EnemySpawner>().AsSingle();
    }

    private void BindHud()
    {
        Container.BindInstance(_killCounterView);
        Container.BindInterfacesAndSelfTo<KillCounter>().AsSingle();
        Container.BindInterfacesTo<KillCounterPresenter>().AsSingle();
    }
}