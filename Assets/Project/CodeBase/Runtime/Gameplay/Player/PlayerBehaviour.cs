using CodeBase.Runtime.Infrastructure.Input;
using FishNet.Object;
using FishNet.Object.Prediction;
using FishNet.Transporting;
using GameKit.Dependencies.Utilities;
using UnityEngine;
using VContainer;

namespace CodeBase.Runtime.Gameplay.Player
{
  public class PlayerBehaviour : NetworkBehaviour
  {
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _acceleration = 40f;
    [SerializeField] private float _jumpForce = 7f;
    [SerializeField] private Rigidbody _rigidbody;

    private IInputListener _inputListener;
    private PredictionRigidbody _predictionRigidbody;

    private bool _jumpPressed;

    [Inject]
    private void Construct(IInputListener inputListener) =>
      _inputListener = inputListener;

    private void Awake()
    {
      _rigidbody = GetComponent<Rigidbody>();
      _predictionRigidbody = ResettableObjectCaches<PredictionRigidbody>.Retrieve();
      _predictionRigidbody.Initialize(_rigidbody);
    }

    private void OnDestroy() =>
      ResettableObjectCaches<PredictionRigidbody>.StoreAndDefault(ref _predictionRigidbody);

    public override void OnStartNetwork()
    {
      TimeManager.OnTick += TimeManager_OnTick;
      TimeManager.OnPostTick += TimeManager_OnPostTick;
    }

    public override void OnStopNetwork()
    {
      TimeManager.OnTick -= TimeManager_OnTick;
      TimeManager.OnPostTick -= TimeManager_OnPostTick;
    }

    private void Update()
    {
      if (IsOwner == false)
        return;

      if (_inputListener.IsJumpPressed())
        _jumpPressed = true;
    }

    private void TimeManager_OnTick() =>
      RunInputs(BuildReplicateData());

    private void TimeManager_OnPostTick() =>
      CreateReconcile();

    private PlayerReplicateData BuildReplicateData()
    {
      if (IsOwner == false)
        return default(PlayerReplicateData);

      Vector2 moveInput = _inputListener.GetMovementInput();

      PlayerReplicateData replicateData = new(moveInput, _jumpPressed);

      _jumpPressed = false;

      return replicateData;
    }

    public override void CreateReconcile()
    {
      PlayerReconcileData reconcileData = new(_predictionRigidbody);
      ReconcileState(reconcileData);
    }

    [Replicate]
    private void RunInputs(PlayerReplicateData data, ReplicateState state = ReplicateState.Invalid, Channel channel = Channel.Unreliable)
    {
      Vector3 inputDirection = new(data.MovementInput.x, 0f, data.MovementInput.y);
      Vector3 targetVelocity = inputDirection * _moveSpeed;

      Vector3 currentVelocity = _predictionRigidbody.Rigidbody.linearVelocity;
      Vector3 currentHorizontal = new(currentVelocity.x, 0f, currentVelocity.z);

      Vector3 velocityDiff = targetVelocity - currentHorizontal;
      Vector3 force = Vector3.ClampMagnitude(velocityDiff * _acceleration, _acceleration);

      _predictionRigidbody.AddForce(force, ForceMode.Acceleration);

      if (data.Jump)
        _predictionRigidbody.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);

      _predictionRigidbody.Simulate();
    }

    [Reconcile]
    private void ReconcileState(PlayerReconcileData data, Channel channel = Channel.Unreliable) =>
      _predictionRigidbody.Reconcile(data.PredictionRigidbody);
  }
}