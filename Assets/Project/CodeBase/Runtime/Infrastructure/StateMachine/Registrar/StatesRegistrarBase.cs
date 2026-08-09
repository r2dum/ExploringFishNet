using System;
using System.Collections.Generic;

namespace CodeBase.Runtime.Infrastructure.StateMachine.Registrar
{
  public abstract class StatesRegistrarBase : IStatesRegistrar
  {
    private readonly StateMachine _stateMachine;
    private readonly IStatesFactory _statesFactory;

    private readonly List<Type> _registeredTypes = new();

    protected StatesRegistrarBase(StateMachine stateMachine, IStatesFactory statesFactory)
    {
      _stateMachine = stateMachine;
      _statesFactory = statesFactory;
    }

    protected void Register<TState>() where TState : class, IExitState
    {
      _stateMachine.RegisterState(_statesFactory.Create<TState>());
      _registeredTypes.Add(typeof(TState));
    }

    public abstract void RegisterStates();

    public void Dispose()
    {
      foreach (Type stateType in _registeredTypes)
        _stateMachine.UnregisterState(stateType);

      _registeredTypes.Clear();
    }
  }
}