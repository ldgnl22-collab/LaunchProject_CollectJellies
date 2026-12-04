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

    public Quaternion TargetRotation => _targetRotation;
    

    private void Awake() => CacheComponent();

    private void Update()
    {
        CheckSlide();
        OnRotate();
    }
    
    private void OnEnable()
    {
        _rotateAction.Enable();
    }

    private void OnDisable()
    {
        _pressPointer = null;
        _rotateAction.Disable();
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
                RightRotate();
            }
            else if (_distance.x < -_swipDistance)
            {
                LeftRotate();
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

    private void LeftRotate()
    {
        _targetRotation *= Quaternion.Euler(0f, -90f, 0f);
    }
    
    private void RightRotate()
    {
        _targetRotation *= Quaternion.Euler(0f, 90f, 0f);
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