using CodeBase.Runtime.Infrastructure.GameFlowStateMachine;
using CodeBase.Runtime.Infrastructure.GameFlowStateMachine.FlowStates;
using CodeBase.Runtime.Infrastructure.GameFlowStateMachine.FlowStates.Registrar;
using CodeBase.Runtime.Infrastructure.StateMachine.Registrar;
using UnityEngine;
using VContainer;

namespace CodeBase.Runtime.Infrastructure.Bootstraps
{
  public class AppBootstrapper : MonoBehaviour
  {
    private IStatesRegistrar _statesRegistrar;
    private GameStateMachine _gameStateMachine;

    [Inject]
    private void Construct(FlowStatesRegistrar flowStatesRegistrar, GameStateMachine gameStateMachine)
    {
      _statesRegistrar = flowStatesRegistrar;
      _gameStateMachine = gameStateMachine;
    }

    private void Start()
    {
      _statesRegistrar.RegisterStates();
      _gameStateMachine.Enter<BootstrapAppFlowState>();
    }
  }
}