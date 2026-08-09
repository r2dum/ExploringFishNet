using CodeBase.Runtime.Infrastructure.AssetManagement;
using CodeBase.Runtime.Infrastructure.Debugs.Log;
using CodeBase.Runtime.Infrastructure.GameFlowStateMachine;
using CodeBase.Runtime.Infrastructure.GameFlowStateMachine.FlowStates;
using CodeBase.Runtime.Infrastructure.GameFlowStateMachine.FlowStates.Registrar;
using CodeBase.Runtime.Infrastructure.SceneLoading;
using CodeBase.Runtime.Infrastructure.StateMachine;
using CodeBase.Runtime.Network;
using VContainer;
using VContainer.Unity;

namespace CodeBase.Runtime.Infrastructure.Installers
{
  public class AppScope : LifetimeScope
  {
    protected override void Configure(IContainerBuilder builder)
    {
      builder.Register<LogService>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
      builder.Register<IAssetProvider, AssetProvider>(Lifetime.Singleton);
      builder.Register<ISceneLoader, SceneLoader>(Lifetime.Singleton);

      builder.Register<BootstrapAppFlowState>(Lifetime.Transient);
      builder.Register<GameFlowState>(Lifetime.Transient);

      builder.Register<NetworkConnectionService>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
      builder.Register<StatesFactory>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
      builder.Register<FlowStatesRegistrar>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
      builder.Register<GameStateMachine>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
    }
  }
}