using FishNet.Object;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CodeBase.Runtime.Gameplay.TestRpc
{
  public class InteractiveCube : NetworkBehaviour, IPointerClickHandler
  {
    [SerializeField] private ParticleSystem _destroyVfxPrefab;

    public void OnPointerClick(PointerEventData eventData) =>
      RpcInteract();

    [ServerRpc(RequireOwnership = false)]
    private void RpcInteract()
    {
      RpcPlayEffect(transform.position);
      ServerManager.Despawn(gameObject);
    }

    [ObserversRpc]
    private void RpcPlayEffect(Vector3 position)
    {
      ParticleSystem vfx = Instantiate(_destroyVfxPrefab, position, _destroyVfxPrefab.transform.rotation);
      Destroy(vfx.gameObject, vfx.main.duration);
    }
  }
}