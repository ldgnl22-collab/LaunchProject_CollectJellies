using UnityEngine;
using UnityEngine.UI;

/// <summary> 인게임 블랙아웃(깜빡임) 기믹의 타이머 및 오버레이 알파를 전담하는 컨트롤러 </summary>
public sealed class GameBlackOutController
{
    private readonly Image _overlayImg;

    private bool _isEnabled;
    private float _brightDuration;
    private float _darkDuration;
    private float _fadeDuration;
    private float _darkAlpha;
    private float _timer;
    private float _lastAppliedAlpha = -1f;

    public bool IsEnabled => _isEnabled;

    public GameBlackOutController(Image overlayImg)
    {
        _overlayImg = overlayImg;
        SetAlpha(0f);
    }

    public void Configure(bool isEnabled, float brightDuration, float darkDuration, float fadeDuration, float darkAlpha)
    {
        _isEnabled = isEnabled;
        _brightDuration = Mathf.Max(0f, brightDuration);
        _darkDuration = Mathf.Max(0f, darkDuration);
        _fadeDuration = Mathf.Max(0f, fadeDuration);
        _darkAlpha = Mathf.Clamp01(darkAlpha);
        _timer = 0f;
        SetAlpha(0f);
    }

    public void Tick(bool isGameEnded)
    {
        if (!_isEnabled || _overlayImg == null)
        {
            return;
        }

        if (isGameEnded || Time.timeScale <= 0f)
        {
            SetAlpha(0f);
            return;
        }

        float cycleDuration = _brightDuration + _fadeDuration + _darkDuration + _fadeDuration;
        if (cycleDuration <= 0.001f)
        {
            SetAlpha(_darkAlpha);
            return;
        }

        _timer = (_timer + Time.deltaTime) % cycleDuration;

        float t = _timer;
        float alpha;
        if (t < _brightDuration)
        {
            alpha = 0f;
        }
        else if (t < _brightDuration + _fadeDuration)
        {
            float progress = _fadeDuration > 0f ? (t - _brightDuration) / _fadeDuration : 1f;
            alpha = Mathf.Lerp(0f, _darkAlpha, progress);
        }
        else if (t < _brightDuration + _fadeDuration + _darkDuration)
        {
            alpha = _darkAlpha;
        }
        else
        {
            float progress = _fadeDuration > 0f ? (t - (_brightDuration + _fadeDuration + _darkDuration)) / _fadeDuration : 1f;
            alpha = Mathf.Lerp(_darkAlpha, 0f, progress);
        }

        SetAlpha(alpha);
    }

    public void SetAlpha(float alpha)
    {
        if (_overlayImg == null)
        {
            return;
        }

        if (Mathf.Approximately(_lastAppliedAlpha, alpha))
        {
            return;
        }

        _lastAppliedAlpha = alpha;
        bool shouldBeActive = alpha > 0.001f;
        if (_overlayImg.gameObject.activeSelf != shouldBeActive)
        {
            _overlayImg.gameObject.SetActive(shouldBeActive);
        }

        if (shouldBeActive)
        {
            Color c = _overlayImg.color;
            c.a = alpha;
            _overlayImg.color = c;
        }
    }
}
