using UnityEngine;

public class FootChecker : MonoBehaviour
{
    [SerializeField] private Vector3 _boxOffset = new Vector3(0f, -0.1f, 0f);       // 플레이어 기준 로컬 오프셋 (발밑)
    [SerializeField] private Vector3 _boxSize = new Vector3(0.25f, 0.15f, 0.25f);   // 박스 절반 크기 (halfExtents)
    [SerializeField] private LayerMask _stepableLayer;
    [SerializeField] private LayerMask _groundLayer;

    private const int MaxHits = 8;
    private readonly Collider[] _hits = new Collider[MaxHits];

    private Rigidbody _rigidbody;
    private LayerMask _stepLayerMask;
    private Collider _stepCollider;

    [field: SerializeField] public bool IsGrounded { get; private set; }
    [field: SerializeField] public bool IsSteped { get; private set; }

    private void Awake() => _rigidbody = GetComponent<Rigidbody>();


    public bool Check()
    {
        IsSteped = TryStep();
        return IsSteped;
    }

    private bool TryStep()
    {
        Vector3 position = transform.TransformPoint(_boxOffset);
        int count = Physics.OverlapBoxNonAlloc(position,
            _boxSize,
            _hits,
            transform.rotation,
            _stepableLayer | _groundLayer,
            QueryTriggerInteraction.Ignore);

        _stepCollider = null;
        _stepLayerMask = 0;
        IsGrounded = false;

        for (int i = 0; i < count; i++)
        {
            Collider hit = _hits[i];
            if (IsSelf(hit))
            {
                continue;
        
            }

            int hitLayerMask = 1 << hit.gameObject.layer;
            _stepCollider = hit;
            _stepLayerMask |= hitLayerMask;

            if ((hitLayerMask & _groundLayer) != 0)
            {
                IsGrounded = true;
            }
        }

        return _stepCollider != null;
    }

    private bool IsSelf(Collider hit)
    {
        if (_rigidbody != null && hit.attachedRigidbody == _rigidbody)
        {
            return true;
        }

        return hit.transform == transform || hit.transform.IsChildOf(transform);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = IsGrounded ? Color.green : Color.red;
        Gizmos.matrix = Matrix4x4.TRS(transform.TransformPoint(_boxOffset), transform.rotation, Vector3.one);
        Gizmos.DrawWireCube(Vector3.zero, _boxSize * 2f);
    }
}
