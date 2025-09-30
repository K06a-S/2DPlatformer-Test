using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovementController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float _moveSpeed = 4f;
    [SerializeField] private float _acceleration = 2f;
    [SerializeField] private float _jumpControlRate = 0.1f;
    [Header("Jump")]
    [SerializeField] private Vector2 _jumpForce = new(2f, 15f);
    [SerializeField] private float _jumpCooldown = 0.3f;
    [Header("Ground Check")]
    [SerializeField] private Transform _groundCheck;
    [SerializeField] private float _groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask _groundLayer;
    [Header("Animator Parameters")]
    [SerializeField] private string _speedParameter;
    [SerializeField] private string _jumpParameter;
    [SerializeField] private string _groundedParameter;

    private Rigidbody2D _rigidbody;
    private Animator _animator;
    private Vector2 _moveDirection;
    private bool _isGrounded;
    private float _jumpReadyTime;

    public bool IsGrounded => _isGrounded;
    public Vector2 MoveDirection 
    {
        get => _moveDirection;
        set
        {
            _moveDirection = value;
            float yRot = _moveDirection.x > 0 ? 0 : 180;
            transform.localRotation = Quaternion.Euler(0, yRot, 0);
        }
    }
    public Rigidbody2D Rigidbody => _rigidbody;
    protected bool IsJumpImpossible => !_isGrounded || _jumpReadyTime > Time.time;

    protected virtual void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _animator = GetComponentInChildren<Animator>();
    }

    protected virtual void OnEnable()
    {
        _animator.SetBool(_groundedParameter, _isGrounded);
    }
    protected virtual void OnDisable()
    {
        _moveDirection = Vector2.zero;
    }

    protected virtual void FixedUpdate()
    {
        SetGrounded(Physics2D.OverlapCircle(_groundCheck.position, _groundCheckRadius, _groundLayer));

        float desiredVelocity = _moveDirection.x * _moveSpeed;
        float delta = desiredVelocity - _rigidbody.linearVelocityX;
        float t = _acceleration * Time.fixedDeltaTime;

        if (!_isGrounded)
        {
            t *= _jumpControlRate;
            var absVelX = Mathf.Abs(_rigidbody.linearVelocityX);
            if (absVelX > 1f) t /= absVelX;
        }

        _rigidbody.linearVelocityX += delta * Mathf.Min(1f, t);


        float ratio = Mathf.Abs(_rigidbody.linearVelocityX / _moveSpeed);
        _animator.SetFloat(_speedParameter, Mathf.Min(1f, ratio));
    }

    public virtual void Stop()
    {
        _moveDirection = Vector2.zero;
    }

    public void Jump()
    {
        if (IsJumpImpossible) return;
        JumpIgnoringConditions();
    }
    protected void JumpIgnoringConditions()
    {
        _jumpReadyTime = Time.time + _jumpCooldown;
        var jumpVector = new Vector2(_moveDirection.x.CompareTo(0f), 1f) * _jumpForce;
        _rigidbody.AddForce(jumpVector, ForceMode2D.Impulse);
        _animator.SetTrigger(_jumpParameter);
    }

    private void SetGrounded(bool value)
    {
        if (_isGrounded == value) return;
        _isGrounded = value;
        _animator.SetBool(_groundedParameter, value);
    }

    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(_groundCheck.position, _groundCheckRadius);
    }
}
