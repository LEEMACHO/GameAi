using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 2D 횡스크롤 플레이어 이동: 좌우 이동(A/D, ←/→)과 점프(Space).
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class PlayerMovement : MonoBehaviour
{
    private const float GroundCheckWidthRatio = 0.9f;

    [Header("이동")]
    [SerializeField] private float _moveSpeed = 7f;

    [Header("점프")]
    [SerializeField] private float _jumpVelocity = 12f;
    [Tooltip("발판에서 떨어진 직후에도 점프를 허용하는 시간(초)")]
    [SerializeField] private float _coyoteTime = 0.1f;
    [Tooltip("착지 직전에 누른 점프를 기억해 두는 시간(초)")]
    [SerializeField] private float _jumpBufferTime = 0.1f;
    [Tooltip("상승 중 점프 키를 떼면 상승 속도에 곱하는 값 (짧게 누르면 낮게 점프)")]
    [SerializeField, Range(0f, 1f)] private float _jumpCutMultiplier = 0.5f;

    [Header("바닥 판정")]
    [SerializeField] private LayerMask _groundLayers = ~0;
    [SerializeField] private float _groundCheckDepth = 0.05f;

    private Rigidbody2D _rigidbody;
    private Collider2D _collider;
    private InputAction _moveAction;
    private InputAction _jumpAction;

    private readonly List<Collider2D> _overlapResults = new List<Collider2D>();
    private ContactFilter2D _groundFilter;

    private float _moveInput;
    private bool _isGrounded;
    private bool _isJumpHeld;
    private float _lastGroundedTime = float.NegativeInfinity;
    private float _lastJumpPressedTime = float.NegativeInfinity;

    public bool IsGrounded => _isGrounded;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _collider = GetComponent<Collider2D>();
        _rigidbody.freezeRotation = true;

        _moveAction = new InputAction("Move", InputActionType.Value);
        _moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/a")
            .With("Positive", "<Keyboard>/d");
        _moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/leftArrow")
            .With("Positive", "<Keyboard>/rightArrow");

        _jumpAction = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");

        _groundFilter = new ContactFilter2D { useTriggers = false };
        _groundFilter.SetLayerMask(_groundLayers);
    }

    private void OnEnable()
    {
        _moveAction.Enable();
        _jumpAction.Enable();
    }

    private void OnDisable()
    {
        _moveAction.Disable();
        _jumpAction.Disable();
    }

    private void OnDestroy()
    {
        _moveAction.Dispose();
        _jumpAction.Dispose();
    }

    private void Update()
    {
        _moveInput = _moveAction.ReadValue<float>();

        // 눌림/뗌을 직접 비교해서 판정한다. (WasPressedThisFrame은 에디터에서
        // 시뮬레이션 입력 등 다른 업데이트 타이밍에 들어온 입력을 놓칠 수 있다.)
        bool isJumpHeld = _jumpAction.IsPressed();
        if (isJumpHeld && !_isJumpHeld)
            _lastJumpPressedTime = Time.time;

        // 상승 중에 키를 떼면 점프를 짧게 끊는다.
        if (!isJumpHeld && _isJumpHeld)
            CutJump();

        _isJumpHeld = isJumpHeld;
    }

    private void FixedUpdate()
    {
        _isGrounded = CheckGrounded();
        if (_isGrounded)
            _lastGroundedTime = Time.time;

        Vector2 velocity = _rigidbody.linearVelocity;
        velocity.x = _moveInput * _moveSpeed;

        bool isJumpBuffered = Time.time - _lastJumpPressedTime <= _jumpBufferTime;
        bool canJump = Time.time - _lastGroundedTime <= _coyoteTime;
        if (isJumpBuffered && canJump && velocity.y <= 0.01f)
        {
            velocity.y = _jumpVelocity;
            _lastJumpPressedTime = float.NegativeInfinity;
            _lastGroundedTime = float.NegativeInfinity;
        }

        _rigidbody.linearVelocity = velocity;
    }

    private void CutJump()
    {
        Vector2 velocity = _rigidbody.linearVelocity;
        if (velocity.y <= 0f)
            return;

        velocity.y *= _jumpCutMultiplier;
        _rigidbody.linearVelocity = velocity;
    }

    private bool CheckGrounded()
    {
        Bounds bounds = _collider.bounds;
        Vector2 point = new Vector2(bounds.center.x, bounds.min.y - _groundCheckDepth * 0.5f);
        Vector2 size = new Vector2(bounds.size.x * GroundCheckWidthRatio, _groundCheckDepth);

        int count = Physics2D.OverlapBox(point, size, 0f, _groundFilter, _overlapResults);
        for (int i = 0; i < count; i++)
        {
            if (_overlapResults[i] != _collider)
                return true;
        }
        return false;
    }

    private void OnDrawGizmosSelected()
    {
        Collider2D targetCollider = _collider != null ? _collider : GetComponent<Collider2D>();
        if (targetCollider == null)
            return;

        Bounds bounds = targetCollider.bounds;
        Gizmos.color = _isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireCube(
            new Vector3(bounds.center.x, bounds.min.y - _groundCheckDepth * 0.5f, 0f),
            new Vector3(bounds.size.x * GroundCheckWidthRatio, _groundCheckDepth, 0f));
    }
}
