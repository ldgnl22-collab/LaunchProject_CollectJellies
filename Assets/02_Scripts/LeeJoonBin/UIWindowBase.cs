using UnityEngine;

/// <summary> 전체 화면(Window) UI 베이스 클래스 </summary>
public abstract class UIWindowBase : UIViewBase
{
    [SerializeField] private EWindowType _windowType = EWindowType.None;

    public EWindowType WindowType => _windowType;

    protected virtual void Awake()
    {
        if (_windowType != EWindowType.None && WindowManager.Instance != null)
        {
            WindowManager.Instance.RegisterWindow(_windowType, this);
        }
    }

    protected virtual void OnDestroy()
    {
        if (_windowType != EWindowType.None && WindowManager.Instance != null)
        {
            WindowManager.Instance.UnregisterWindow(_windowType, this);
        }
    }
}
