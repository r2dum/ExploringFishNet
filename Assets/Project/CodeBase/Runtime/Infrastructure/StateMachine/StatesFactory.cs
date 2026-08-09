using VContainer;

namespace CodeBase.Runtime.Infrastructure.StateMachine
{
  public class StatesFactory : IStatesFactory
  {
    private readonly IObjectResolver _resolver;

    public StatesFactory(IObjectResolver resolver) =>
      _resolver = resolver;

    public TState Create<TState>() where TState : IExitState =>
      _resolver.Resolve<TState>();
  }
}