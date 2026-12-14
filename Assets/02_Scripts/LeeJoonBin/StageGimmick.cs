using UnityEngine;

/// <summary> 스테이지 맵 프리팹별 기믹 설정 컴포넌트 </summary>
public class StageGimmick : MonoBehaviour
{
    [Header("Control Gimmick")]
    [SerializeField] private bool _invertLeftRight;

    [Header("BlackOut Gimmick")]
    [SerializeField] private bool _enableBlackOut;
    [SerializeField] private float _brightDuration;
    [SerializeField] private float _darkDuration;
    [SerializeField] private float _fadeDuration;
    [SerializeField] private float _darkAlpha;

    public bool InvertLeftRight => _invertLeftRight;
    public bool EnableBlackOut => _enableBlackOut;
    public float BrightDuration => _brightDuration;
    public float DarkDuration => _darkDuration;
    public float FadeDuration => _fadeDuration;
    public float DarkAlpha => _darkAlpha;
}
