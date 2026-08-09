using CodeBase.Runtime.Infrastructure.Input;
using FishNet.Object;
using UnityEngine;
using VContainer;

namespace CodeBase.Runtime.Gameplay.TestRpc
{
  public class PlayerSpawnObject : NetworkBehaviour
  {
    [SerializeField] private NetworkObject _cubePrefab;

    private IInputListener _inputListener;

    [Inject]
    public void Construct(IInputListener inputListener) =>
      _inputListener = inputListener;

    private void Update()
    {
      if (IsOwner == false)
        return;

      if (_inputListener.IsInteractPressed())
        RpcSpawnCube();
    }

    [ServerRpc]
    private void RpcSpawnCube()
    {
      Vector3 position = transform.position + transform.forward * 1f;
      NetworkObject cube = Instantiate(_cubePrefab, position, Quaternion.identity);
      ServerManager.Spawn(cube);
    }
  }
}