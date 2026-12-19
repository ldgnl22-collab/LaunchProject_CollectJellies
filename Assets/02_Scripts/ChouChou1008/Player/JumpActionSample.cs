using GravityCollect;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class JumpActionSample : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputAction _jumpAction;            // 테스트용 <Keyboard>/space
    
    [Header("Jump Setting")]
    [SerializeField] private float _jumpHeight = 1.7f;           // 실제로 뜨는 높이 (m)

    private Rigidbody _rigidbody;
    private SlimeMotion _motion;
    private JellyTrail _trail;
    private FootChecker _footChecker;
    private float _jumpTimer;
    
    public bool IsGrounded { get; private set; }
    public bool IsJumping => _jumpTimer > 0f;

    private void Awake() => CacheComponent();
    
    private void OnEnable()
    {
        _jumpAction.Enable();
        BindInputEvent();
    }

    private void OnDisable()
    {
        _jumpAction.Disable();
        UnbindInputEvent();
    }

    private void FixedUpdate()
    {
        IsGrounded = CheckGround();
        if (_jumpTimer > 0f)
        {
            _jumpTimer -= Time.fixedDeltaTime;
        }
    }

    private void BindInputEvent()
    {
        _jumpAction.performed += OnJump;
    }

    private void UnbindInputEvent()
    {
        _jumpAction.performed -= OnJump;
    }
    
    private void OnJump(InputAction.CallbackContext context)
    {
        Jump();
    }

    public void Jump()
    {
        if (_motion.IsDead || !IsGrounded)
        {
            return;
            // 죽었거나 공중이면 점프 안 함
        }

        Vector3 up = transform.up;
        float jumpSpeed = Mathf.Sqrt(2f * Physics.gravity.magnitude * _jumpHeight);

        _rigidbody.linearVelocity += up * jumpSpeed;
        IsGrounded = false;
        _jumpTimer = 2f * jumpSpeed / Physics.gravity.magnitude + 0.1f;
        

        _motion.Jump();
        _trail.RecordJump();

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySFX(SFXType.Jump);
        }
    }

    private bool CheckGround()
    {
        _footChecker.Check();
        return _footChecker.IsGrounded;
        // 발밑 박스(FootChecker)로 바닥 판정
    }

    private void CacheComponent()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _motion = GetComponent<SlimeMotion>();
        _trail = GetComponent<JellyTrail>();
        _footChecker = GetComponent<FootChecker>();
    }
}