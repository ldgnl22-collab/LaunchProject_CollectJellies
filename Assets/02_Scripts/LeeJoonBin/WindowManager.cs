using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if UNITY_ANDROID
using Google.Play.AppUpdate;
using Google.Play.Common;
#endif

/// <summary> 전체 화면(Window) 전환 및 로딩 화면을 관리하는 매니저 </summary>
public class WindowManager : MonoBehaviour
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

    private EWindowType _eCurWindowType = EWindowType.None;
    private bool _isLoadingScene = false;
    public EWindowType ECurWindowType => _eCurWindowType;

    private void Awake()
    {
        HideLoading();
    }

    /// <summary> 지정한 윈도우를 활성화하고 나머지 윈도우를 비활성화 </summary>
    public void ShowWindow(EWindowType windowType)
    {
        _eCurWindowType = windowType;

        if (_titleWindowObj != null) _titleWindowObj.SetActive(windowType == EWindowType.Title);
        if (_controlSelectWindowObj != null) _controlSelectWindowObj.SetActive(windowType == EWindowType.ControlSelect);
        if (_lobbyWindowObj != null) _lobbyWindowObj.SetActive(windowType == EWindowType.Lobby);
        if (_skinWindowObj != null) _skinWindowObj.SetActive(windowType == EWindowType.Skin);
        if (_stageWindowObj != null) _stageWindowObj.SetActive(windowType == EWindowType.Stage);
        if (_inGameWindowObj != null) _inGameWindowObj.SetActive(windowType == EWindowType.InGame);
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

        StartCoroutine(CheckForUpdate());
        StartCoroutine(CoLoadScene(sceneName));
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
    
#if UNITY_ANDROID
    IEnumerator CheckForUpdate()
    {
        Debug.Log("업뎃");
        yield return new WaitForSeconds(0.5f);
    
        AppUpdateManager appUpdateManager = new AppUpdateManager();
 
        PlayAsyncOperation<AppUpdateInfo, AppUpdateErrorCode> appUpdateInfoOperation = appUpdateManager.GetAppUpdateInfo();
 
        yield return appUpdateInfoOperation; //업데이트 가능한지 체크 중
 
        if (appUpdateInfoOperation.IsSuccessful)
        {
            var appUpdateInfoResult = appUpdateInfoOperation.GetResult();
 
            if(appUpdateInfoResult.UpdateAvailability == UpdateAvailability.UpdateAvailable)
            {
                var appUpdateOptions = AppUpdateOptions.ImmediateAppUpdateOptions();
 
                var startUpdateRequest = appUpdateManager.StartUpdate(appUpdateInfoResult,appUpdateOptions);
                
                while(!startUpdateRequest.IsDone)
                {
                    if(startUpdateRequest.Status == AppUpdateStatus.Downloading)
                    {
                        Debug.Log("업데이트 다운로드 진행중");
 
                    }
                    else if(startUpdateRequest.Status == AppUpdateStatus.Downloaded)
                    {
                        Debug.Log("다운로드가 완료");
                    }
 
                    yield return null;
                }
 
                var result = appUpdateManager.CompleteUpdate();
 
                while(!result.IsDone)
                {
                    yield return new WaitForEndOfFrame();
                }
 
                yield return (int)startUpdateRequest.Status;
            }
            else if(appUpdateInfoResult.UpdateAvailability == UpdateAvailability.UpdateNotAvailable)
            {
                Debug.Log("업데이트가 없습니다");
            }
        }
        else
        {
            Debug.Log("업데이트 에러");
            yield return null;
        }
    }
#endif
}
