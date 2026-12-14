using UnityEngine;
using Zenject;

public class GameInstaller : MonoInstaller
{
    [SerializeField] private PlayerConfig _playerConfig;
    [SerializeField] private EnemyConfig _enemyConfig;
    [SerializeField] private PlayerInputView _playerInputView;
    [SerializeField] private PlayerView _playerView;

    public override void InstallBindings()
    {
        BindConfigs();
        BindPlayer();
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
        Container.BindInterfacesTo<PlayerMovementPresenter>().AsSingle();
    }
}
