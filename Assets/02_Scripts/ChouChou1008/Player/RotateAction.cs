using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class RotateAction : MonoBehaviour
{
    [Header("Touch Setting")]
    [SerializeField] private InputAction _rotateAction;          // <Pointer>/press
    [SerializeField] private float _rotationSpeed = 1000f;
    [SerializeField] private float _swipDistance = 70f;
    
    private static readonly List<RaycastResult> _uiRaycastResults = new List<RaycastResult>();

    private Transform _transform;
    private Pointer _pressPointer;
    private Vector2 _startDirection;
    private Vector2 _endDirection;
    private Vector2 _distance;
    private Quaternion _targetRotation;
    private JellyTrail _trail;
    private JumpActionSample _jump;
    private bool _isSwipeInputEnabled = true;
    private bool _isInverted;

    public Quaternion TargetRotation => _targetRotation;
    public bool IsInverted => _isInverted;

    /// <summary> 좌우 회전 방향 반전 여부 설정 (좌우 반전 맵 기믹용) </summary>
    public void SetInverted(bool isInverted)
    {
        _isInverted = isInverted;
    }
    

    private void Awake() => CacheComponent();

    private void Update()
    {
        if (_isSwipeInputEnabled)
        {
            CheckSlide();
        }
        OnRotate();
    }
    
    private void OnEnable()
    {
        if (_isSwipeInputEnabled)
        {
            _rotateAction.Enable();
        }
    }

    private void OnDisable()
    {
        _pressPointer = null;
        _rotateAction.Disable();
    }

    /// <summary> 스와이프 입력 활성 여부 설정 (회전 보간 OnRotate는 모든 조작 모드에서 계속 동작) </summary>
    public void SetSwipeInputEnabled(bool isEnabled)
    {
        _isSwipeInputEnabled = isEnabled;
        if (isEnabled && isActiveAndEnabled)
        {
            _rotateAction.Enable();
        }
        else
        {
            _pressPointer = null;
            _rotateAction.Disable();
        }
    }

    private void CheckSlide()
    {
        if (Time.timeScale <= 0f)
        {
            _pressPointer = null;
            return;
        }

        if (_rotateAction.WasPressedThisFrame())
        {
            Pointer pointer = _rotateAction.activeControl?.device as Pointer;
            if (pointer == null)
            {
                return;
            }

            Vector2 pressPos = pointer.position.ReadValue();
            if (IsPointerOverUI(pressPos))
            {
                _pressPointer = null;
                return;
            }

            _pressPointer = pointer;
            _startDirection = pressPos;
        }

        if (_rotateAction.WasReleasedThisFrame() && _pressPointer != null)
        {
            _endDirection = _pressPointer.position.ReadValue();
            _distance = _endDirection - _startDirection;
            _pressPointer = null;
            
            if (_distance.x > _swipDistance)
            {
                RotateRight();
            }
            else if (_distance.x < -_swipDistance)
            {
                RotateLeft();
            }
            else
            {
                _jump.Jump();
                //모바일 점프
            }
        }
    }

    private bool IsPointerOverUI(Vector2 screenPosition)
    {
        if (EventSystem.current == null)
        {
            return false;
        }

        PointerEventData eventData = new PointerEventData(EventSystem.current)
        {
            position = screenPosition
        };

        _uiRaycastResults.Clear();
        EventSystem.current.RaycastAll(eventData, _uiRaycastResults);
        return _uiRaycastResults.Count > 0;
    }
    
    private void OnRotate()
    {
        _transform.rotation = Quaternion.RotateTowards(
            _transform.rotation,
            _targetRotation,
            _rotationSpeed * Time.deltaTime
        );
    }

    /// <summary> 왼쪽으로 90도 회전 (모든 조작 모드 공통, 반전 맵에서는 반대 회전) </summary>
    public void RotateLeft()
    {
        if (Time.timeScale <= 0f)
        {
            return;
        }
        float angle = _isInverted ? -90f : 90f;
        _targetRotation *= Quaternion.Euler(0f, angle, 0f);
    }
    
    /// <summary> 오른쪽으로 90도 회전 (모든 조작 모드 공통, 반전 맵에서는 반대 회전) </summary>
    public void RotateRight()
    {
        if (Time.timeScale <= 0f)
        {
            return;
        }
        float angle = _isInverted ? 90f : -90f;
        _targetRotation *= Quaternion.Euler(0f, angle, 0f);
    }

    public void SetTargetRotation(Quaternion rotation)
    {
        _targetRotation = rotation;
    }
    
    private void CacheComponent()
    {
        _transform = transform;
        _targetRotation = _transform.rotation;
        _jump = GetComponent<JumpActionSample>();
    }
}