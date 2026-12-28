using System.Collections.Generic;
using UnityEngine;

/// <summary> 팝업(PopUp) 창 활성화 및 비활성화를 관리하는 싱글톤 매니저 </summary>
public class PopupManager : Singleton<PopupManager>
{
    [SerializeField] private GameObject _settingPopupObj;
    [SerializeField] private GameObject _missionPopupObj;
    [SerializeField] private GameObject _stageConfirmPopupObj;
    [SerializeField] private GameObject _noticePopupObj;
    [SerializeField] private GameObject _clearResultPopupObj;
    [SerializeField] private GameObject _failResultPopupObj;
    [SerializeField] private GameObject _forceUpdatePopupObj;

    private readonly Dictionary<EPopupType, IUIView> _popupMap = new Dictionary<EPopupType, IUIView>();
    private readonly List<EPopupType> _openPopupStack = new List<EPopupType>();
    private readonly List<EPopupType> _pruneKeys = new List<EPopupType>();

    public bool HasOpenPopup => _openPopupStack.Count > 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            // 씬 전환 시 새 씬의 직렬화 팝업 참조를 싱글톤 인스턴스에 이관한 뒤 중복 컴포넌트만 제거
            Instance.RegisterScenePopups(this);
            enabled = false;
            Destroy(this);
            return;
        }

        SetSingleton();
        RegisterScenePopups(this);
    }

    /// <summary> 팝업 뷰를 레지스트리에 등록 </summary>
    public void RegisterPopup(EPopupType popupType, IUIView view)
    {
        if (popupType == EPopupType.None || view == null)
        {
            return;
        }

        _popupMap[popupType] = view;
    }

    /// <summary> 팝업 뷰를 레지스트리에서 해제 </summary>
    public void UnregisterPopup(EPopupType popupType, IUIView view = null)
    {
        if (!_popupMap.TryGetValue(popupType, out IUIView current))
        {
            return;
        }

        if (view == null || ReferenceEquals(current, view))
        {
            _popupMap.Remove(popupType);
            _openPopupStack.Remove(popupType);
        }
    }

    /// <summary> 지정한 팝업창 열기 </summary>
    public void ShowPopup(EPopupType popupType)
    {
        PruneDestroyedPopups();

        if (!_popupMap.TryGetValue(popupType, out IUIView view) || view == null)
        {
            return;
        }

        view.Show();
        _openPopupStack.Remove(popupType);
        _openPopupStack.Add(popupType);
    }

    /// <summary> 지정한 팝업창 닫기 </summary>
    public void HidePopup(EPopupType popupType)
    {
        PruneDestroyedPopups();
        _openPopupStack.Remove(popupType);

        if (_popupMap.TryGetValue(popupType, out IUIView view) && view != null)
        {
            view.Hide();
        }
    }

    /// <summary> 가장 최근에 열린 팝업창 닫기 </summary>
    public void HideTopPopup()
    {
        PruneDestroyedPopups();
        if (_openPopupStack.Count == 0)
        {
            return;
        }

        EPopupType topType = _openPopupStack[_openPopupStack.Count - 1];
        HidePopup(topType);
    }

    /// <summary> 모든 팝업창 닫기 </summary>
    public void HideAllPopups()
    {
        PruneDestroyedPopups();
        _openPopupStack.Clear();

        foreach (KeyValuePair<EPopupType, IUIView> pair in _popupMap)
        {
            pair.Value?.Hide();
        }
    }

    /// <summary> 지정한 팝업창의 열림 여부 확인 </summary>
    public bool IsPopupOpen(EPopupType popupType)
    {
        PruneDestroyedPopups();
        return _popupMap.TryGetValue(popupType, out IUIView view) && view != null && view.IsVisible;
    }

    private void RegisterScenePopups(PopupManager source)
    {
        PruneDestroyedPopups();
        _openPopupStack.Clear();

        RegisterLegacyPopup(EPopupType.Setting, source._settingPopupObj);
        RegisterLegacyPopup(EPopupType.Mission, source._missionPopupObj);
        RegisterLegacyPopup(EPopupType.StageConfirm, source._stageConfirmPopupObj);
        RegisterLegacyPopup(EPopupType.Notice, source._noticePopupObj);
        RegisterLegacyPopup(EPopupType.ClearResult, source._clearResultPopupObj);
        RegisterLegacyPopup(EPopupType.FailResult, source._failResultPopupObj);
        RegisterLegacyPopup(EPopupType.ForceUpdate, source._forceUpdatePopupObj);
    }

    private void RegisterLegacyPopup(EPopupType popupType, GameObject popupObj)
    {
        if (popupObj == null)
        {
            return;
        }

        UIViewBase view = popupObj.GetComponent<UIViewBase>();
        _popupMap[popupType] = view != null ? (IUIView)view : new GameObjectViewAdapter(popupObj);
    }

    private void PruneDestroyedPopups()
    {
        _pruneKeys.Clear();
        foreach (KeyValuePair<EPopupType, IUIView> pair in _popupMap)
        {
            if (!IsViewAlive(pair.Value))
            {
                _pruneKeys.Add(pair.Key);
            }
        }

        for (int i = 0; i < _pruneKeys.Count; i++)
        {
            EPopupType key = _pruneKeys[i];
            _popupMap.Remove(key);
            _openPopupStack.Remove(key);
        }
    }

    private static bool IsViewAlive(IUIView view)
    {
        if (view == null)
        {
            return false;
        }

        if (view is Object unityObj)
        {
            return unityObj != null;
        }

        if (view is GameObjectViewAdapter adapter)
        {
            return adapter.IsAlive;
        }

        return true;
    }
}
