using UnityEngine;

/// <summary> UI 뷰 공통 인터페이스 </summary>
public interface IUIView
{
    bool IsVisible { get; }
    void Show();
    void Hide();
}

/// <summary>
/// UIViewBase가 아직 부착되지 않은 기존 씬 GameObject를 IUIView로 어댑팅하는 경량 래퍼
/// </summary>
internal sealed class GameObjectViewAdapter : IUIView
{
    private readonly GameObject _target;

    public GameObjectViewAdapter(GameObject target)
    {
        _target = target;
    }

    public bool IsAlive => _target != null;
    public bool IsVisible => _target != null && _target.activeSelf;

    public void Show()
    {
        if (_target != null && !_target.activeSelf)
        {
            _target.SetActive(true);
        }
    }

    public void Hide()
    {
        if (_target != null && _target.activeSelf)
        {
            _target.SetActive(false);
        }
    }
}

/// <summary>
/// Window 및 Popup 뷰의 공통 베이스 클래스.
/// 기본은 GameObject.SetActive 방식이며, 최적화 단계에서 Canvas/CanvasGroup 토글로 확장 가능.
/// </summary>
public abstract class UIViewBase : MonoBehaviour, IUIView
{
    public enum EVisibilityMode
    {
        SetActive = 0,
        CanvasGroup = 1,
        CanvasEnabled = 2
    }

    [Header("View Visibility")]
    [SerializeField] private EVisibilityMode _visibilityMode = EVisibilityMode.SetActive;
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private Canvas _subCanvas;

    public virtual bool IsVisible
    {
        get
        {
            switch (_visibilityMode)
            {
                case EVisibilityMode.CanvasGroup:
                    return gameObject.activeSelf && _canvasGroup != null && _canvasGroup.alpha > 0f;
                case EVisibilityMode.CanvasEnabled:
                    return gameObject.activeSelf && _subCanvas != null && _subCanvas.enabled;
                default:
                    return gameObject.activeSelf;
            }
        }
    }

    public virtual void Show()
    {
        ApplyVisibility(true);
        OnShow();
    }

    public virtual void Hide()
    {
        OnHide();
        ApplyVisibility(false);
    }

    protected virtual void OnShow() { }
    protected virtual void OnHide() { }

    private void ApplyVisibility(bool visible)
    {
        switch (_visibilityMode)
        {
            case EVisibilityMode.CanvasGroup:
                if (!gameObject.activeSelf && visible)
                {
                    gameObject.SetActive(true);
                }

                if (_canvasGroup == null)
                {
                    _canvasGroup = GetComponent<CanvasGroup>();
                }

                if (_canvasGroup != null)
                {
                    _canvasGroup.alpha = visible ? 1f : 0f;
                    _canvasGroup.interactable = visible;
                    _canvasGroup.blocksRaycasts = visible;
                }
                else
                {
                    gameObject.SetActive(visible);
                }
                break;

            case EVisibilityMode.CanvasEnabled:
                if (!gameObject.activeSelf && visible)
                {
                    gameObject.SetActive(true);
                }

                if (_subCanvas == null)
                {
                    _subCanvas = GetComponent<Canvas>();
                }

                if (_subCanvas != null)
                {
                    _subCanvas.enabled = visible;
                }
                else
                {
                    gameObject.SetActive(visible);
                }
                break;

            default:
                if (gameObject.activeSelf != visible)
                {
                    gameObject.SetActive(visible);
                }
                break;
        }
    }
}
