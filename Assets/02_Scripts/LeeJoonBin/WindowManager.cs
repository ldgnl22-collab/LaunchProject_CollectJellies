using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary> 전체 화면(Window) 전환 및 로딩 화면을 관리하는 싱글톤 매니저 </summary>
public class WindowManager : Singleton<WindowManager>
{
    [Header("Windows")]
    [SerializeField] private GameObject _titleWindowObj;
    [SerializeField] private GameObject _controlSelectWindowObj;
    [SerializeField] private GameObject _lobbyWindowObj;
    [SerializeField] private GameObject _skinWindowObj;
    [SerializeField] private GameObject _stageWindowObj;
    [SerializeField] private GameObject _inGameWindowObj;

    [Header("Loading UI")]
    [SerializeField] private GameObject _loadingWindowObj;
    [SerializeField] private Image _loadingGaugeImg;

    private readonly Dictionary<EWindowType, IUIView> _windowMap = new Dictionary<EWindowType, IUIView>();
    private readonly List<EWindowType> _pruneKeys = new List<EWindowType>();

    private EWindowType _eCurWindowType = EWindowType.None;
    private bool _isLoadingScene = false;
    public EWindowType ECurWindowType => _eCurWindowType;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            // 씬 전환 시 새 씬의 직렬화 창/로딩 참조를 싱글톤 인스턴스에 이관한 뒤 중복 컴포넌트만 제거
            Instance.RegisterSceneWindows(this);
            Instance.RegisterLoadingUI(_loadingWindowObj, _loadingGaugeImg);
            enabled = false;
            Destroy(this);
            return;
        }

        SetSingleton();
        RegisterSceneWindows(this);
        HideLoading();
    }

    /// <summary> 윈도우 뷰를 레지스트리에 등록 </summary>
    public void RegisterWindow(EWindowType windowType, IUIView view)
    {
        if (windowType == EWindowType.None || view == null)
        {
            return;
        }

        _windowMap[windowType] = view;
    }

    /// <summary> 윈도우 뷰를 레지스트리에서 해제 </summary>
    public void UnregisterWindow(EWindowType windowType, IUIView view = null)
    {
        if (!_windowMap.TryGetValue(windowType, out IUIView current))
        {
            return;
        }

        if (view == null || ReferenceEquals(current, view))
        {
            _windowMap.Remove(windowType);
        }
    }

    /// <summary> 지정한 윈도우를 활성화하고 나머지 윈도우를 비활성화 </summary>
    public void ShowWindow(EWindowType windowType)
    {
        PruneDestroyedWindows();
        _eCurWindowType = windowType;

        foreach (KeyValuePair<EWindowType, IUIView> pair in _windowMap)
        {
            if (pair.Key == windowType)
            {
                pair.Value.Show();
            }
            else
            {
                pair.Value.Hide();
            }
        }
    }

    /// <summary> 로딩 화면 표시 </summary>
    public void ShowLoading()
    {
        if (_loadingWindowObj != null)
        {
            _loadingWindowObj.transform.SetAsLastSibling();
            if (!_loadingWindowObj.activeSelf)
            {
                _loadingWindowObj.SetActive(true);
            }
        }
    }

    /// <summary> 로딩 진행도 갱신 </summary>
    public void SetLoadingProgress(float progress)
    {
        if (_loadingGaugeImg != null)
        {
            _loadingGaugeImg.fillAmount = Mathf.Clamp01(progress);
        }
    }

    /// <summary> 로딩 화면 숨김 </summary>
    public void HideLoading()
    {
        if (_loadingWindowObj != null && _loadingWindowObj.activeSelf)
        {
            _loadingWindowObj.SetActive(false);
        }
    }

    /// <summary> 로딩 화면과 함께 지정한 씬으로 비동기 전환 </summary>
    public void LoadSceneWithLoading(string sceneName)
    {
        if (_isLoadingScene || string.IsNullOrEmpty(sceneName))
        {
            return;
        }

        StartCoroutine(CoLoadScene(sceneName));
    }

    private void RegisterSceneWindows(WindowManager source)
    {
        PruneDestroyedWindows();
        RegisterLegacyWindow(EWindowType.Title, source._titleWindowObj);
        RegisterLegacyWindow(EWindowType.ControlSelect, source._controlSelectWindowObj);
        RegisterLegacyWindow(EWindowType.Lobby, source._lobbyWindowObj);
        RegisterLegacyWindow(EWindowType.Skin, source._skinWindowObj);
        RegisterLegacyWindow(EWindowType.Stage, source._stageWindowObj);
        RegisterLegacyWindow(EWindowType.InGame, source._inGameWindowObj);
    }

    private void RegisterLegacyWindow(EWindowType windowType, GameObject windowObj)
    {
        if (windowObj == null)
        {
            return;
        }

        UIViewBase view = windowObj.GetComponent<UIViewBase>();
        _windowMap[windowType] = view != null ? (IUIView)view : new GameObjectViewAdapter(windowObj);
    }

    private void RegisterLoadingUI(GameObject loadingWindowObj, Image loadingGaugeImg)
    {
        if (loadingWindowObj != null)
        {
            _loadingWindowObj = loadingWindowObj;
        }

        if (loadingGaugeImg != null)
        {
            _loadingGaugeImg = loadingGaugeImg;
        }

        HideLoading();
    }

    private void PruneDestroyedWindows()
    {
        _pruneKeys.Clear();
        foreach (KeyValuePair<EWindowType, IUIView> pair in _windowMap)
        {
            if (!IsViewAlive(pair.Value))
            {
                _pruneKeys.Add(pair.Key);
            }
        }

        for (int i = 0; i < _pruneKeys.Count; i++)
        {
            _windowMap.Remove(_pruneKeys[i]);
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

    private IEnumerator CoLoadScene(string sceneName)
    {
        _isLoadingScene = true;
        Time.timeScale = 1f;

        ShowLoading();
        SetLoadingProgress(0.1f);

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        if (op == null)
        {
            _isLoadingScene = false;
            SceneManager.LoadScene(sceneName);
            yield break;
        }

        op.allowSceneActivation = false;

        float progress = 0.1f;
        while (op.progress < 0.9f)
        {
            progress = Mathf.MoveTowards(progress, op.progress, Time.unscaledDeltaTime);
            SetLoadingProgress(progress);
            yield return null;
        }

        while (progress < 1f)
        {
            progress = Mathf.MoveTowards(progress, 1f, Time.unscaledDeltaTime * 2f);
            SetLoadingProgress(progress);
            yield return null;
        }

        SetLoadingProgress(1f);
        op.allowSceneActivation = true;

        while (!op.isDone)
        {
            yield return null;
        }

        _isLoadingScene = false;
    }
}
