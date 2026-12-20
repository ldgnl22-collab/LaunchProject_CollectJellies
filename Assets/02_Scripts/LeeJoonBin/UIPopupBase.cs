using UnityEngine;

/// <summary> 팝업(Popup) UI 베이스 클래스 </summary>
public abstract class UIPopupBase : UIViewBase
{
    [SerializeField] private EPopupType _popupType = EPopupType.None;

    public EPopupType PopupType => _popupType;

    protected virtual void Awake()
    {
        if (_popupType != EPopupType.None && PopupManager.Instance != null)
        {
            PopupManager.Instance.RegisterPopup(_popupType, this);
        }
    }

    protected virtual void OnDestroy()
    {
        if (_popupType != EPopupType.None && PopupManager.Instance != null)
        {
            PopupManager.Instance.UnregisterPopup(_popupType, this);
        }
    }
}
