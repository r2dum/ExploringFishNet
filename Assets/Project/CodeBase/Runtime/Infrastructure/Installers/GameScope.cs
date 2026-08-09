using CodeBase.Runtime.Gameplay.Chat;
using CodeBase.Runtime.Gameplay.Player;
using CodeBase.Runtime.Gameplay.Player.Factory;
using CodeBase.Runtime.Infrastructure.GameFlowStateMachine.GameStates;
using CodeBase.Runtime.Infrastructure.GameFlowStateMachine.GameStates.Registrar;
using CodeBase.Runtime.Infrastructure.Input;
using CodeBase.Runtime.Infrastructure.StateMachine;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;
using VContainer.Unity;

namespace CodeBase.Runtime.Infrastructure.Installers
{
  public class GameScope : LifetimeScope
  {
    [SerializeField] private PlayerBehaviour _playerBehaviourPrefab;
    [SerializeField] private InputActionAsset _inputActionAsset;

    protected override void Configure(IContainerBuilder builder)
    {
      builder.Register<LobbyState>(Lifetime.Transient);
      builder.Register<StartHostState>(Lifetime.Transient);
      builder.Register<StartClientState>(Lifetime.Transient);
      builder.Register<GameLoopState>(Lifetime.Transient);

      builder.RegisterInstance(_inputActionAsset);
      builder.Register<InputListener>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();

      builder.Register<IPlayerFactory, PlayerFactory>(Lifetime.Singleton).WithParameter(_playerBehaviourPrefab);
      builder.Register<NetworkPlayerSpawner>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
      builder.Register<ChatService>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
      builder.Register<StatesFactory>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
      builder.Register<GameStatesRegistrar>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
    }
  }
}