using UnityEngine;

/// <summary> 스테이지 맵 프리팹별 기믹 설정 컴포넌트 </summary>
public class StageGimmick : MonoBehaviour
{
    [Header("Control Gimmick")]
    [SerializeField] private bool _invertLeftRight;

    public bool InvertLeftRight => _invertLeftRight;
}
