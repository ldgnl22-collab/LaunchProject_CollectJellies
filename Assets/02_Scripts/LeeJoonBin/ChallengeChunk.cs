using UnityEngine;

public enum EChallengeChunkTier
{
    Common = 0,
    Tier1 = 1,
    Tier2 = 2
}

public enum EChallengeTurnType
{
    Straight = 0,
    TurnLeft = -1,
    TurnRight = 1
}

public class ChallengeChunk : MonoBehaviour, IPoolable
{
    [Header("Socket Transforms")]
    [SerializeField] private Transform _entryPoint;
    [SerializeField] private Transform _exitPoint;

    [Header("Generator Metadata")]
    [SerializeField] private EChallengeChunkTier _tier = EChallengeChunkTier.Common;
    [SerializeField] private EChallengeTurnType _turnType = EChallengeTurnType.Straight;
    [SerializeField] private float _baseWeight = 20f;
    [SerializeField] private bool _isJumpChunk;

    [Header("Optional Jelly Spawn Points")]
    [SerializeField] private Transform[] _arrJellySpawnPoints;

    private MeshRenderer[] _cachedRenderers;

    public Transform EntryPoint => _entryPoint;
    public Transform ExitPoint => _exitPoint;
    public EChallengeChunkTier Tier => _tier;
    public EChallengeTurnType TurnType => _turnType;
    public float BaseWeight => _baseWeight;
    public bool IsJumpChunk => _isJumpChunk;
    public Transform[] JellySpawnPoints => _arrJellySpawnPoints;

    public void ApplyTheme(Material sideMat, Material topMat)
    {
        if (sideMat == null || topMat == null)
        {
            return;
        }

        if (_cachedRenderers == null)
        {
            _cachedRenderers = GetComponentsInChildren<MeshRenderer>(true);
        }

        Material[] pair = { sideMat, topMat };
        for (int i = 0; i < _cachedRenderers.Length; i++)
        {
            if (_cachedRenderers[i] != null)
            {
                _cachedRenderers[i].sharedMaterials = pair;
            }
        }
    }

   public void SnapToExit(Transform targetExit)
    {
        if (targetExit == null) return;
        
        if (_entryPoint == null)
        {
            transform.SetPositionAndRotation(targetExit.position, targetExit.rotation);
            return;
        }

        Quaternion targetRot = targetExit.rotation * Quaternion.Inverse(_entryPoint.localRotation);
        Vector3 worldEntryOffset = targetRot * _entryPoint.localPosition;
        transform.SetPositionAndRotation(targetExit.position - worldEntryOffset, targetRot);
    }

    private void OnDrawGizmosSelected()
    {
        if (_entryPoint != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(_entryPoint.position, 0.2f);
            Gizmos.DrawRay(_entryPoint.position, _entryPoint.forward * 0.8f);
        }

        if (_exitPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(_exitPoint.position, 0.2f);
            Gizmos.DrawRay(_exitPoint.position, _exitPoint.forward * 0.8f);
        }
    }

    public void OnTakePool()
    {
        
    }

    public void OnReturnPool()
    {
        
    }
}
