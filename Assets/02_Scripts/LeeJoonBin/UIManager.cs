using System.Collections;
using UnityEngine;
#if UNITY_ANDROID && !UNITY_EDITOR
using Google.Play.AppUpdate;
using Google.Play.Common;
#endif

/// <summary> 전체 UI 시스템 및 상태를 관리하는 싱글톤 매니저 </summary>
public class UIManager : Singleton<UIManager>
{
    private const string CONTROL_INIT_KEY = "IsControlInitialized";
    private const string CONTROL_TYPE_KEY = "SelectedControlType";
    private const string SELECTED_SKIN_KEY = "SelectedSkinIndex";
    private const float SECONDS_PER_MINUTE = 60f;

    [SerializeField] private WindowManager _windowManager;
    [SerializeField] private PopupManager _popupManager;

    private EControlType _eCurControlType;
    private EGameModeType _eCurGameModeType = EGameModeType.Normal;
    private EDifficultyType _eCurDifficultyType;
    private int _selectedStageIndex;
    private int _selectedSkinIndex;
    private float _accumulatedConnectSeconds;

    public WindowManager WindowManager => _windowManager;
    public PopupManager PopupManager => _popupManager;
    public EControlType ECurControlType => _eCurControlType;
    public EGameModeType ECurGameModeType => _eCurGameModeType;
    public EDifficultyType ECurDifficultyType => _eCurDifficultyType;
    public int SelectedStageIndex => _selectedStageIndex;
    public int SelectedSkinIndex => _selectedSkinIndex;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            // PopupManager/WindowManager가 같은 오브젝트에 있어 gameObject를 파괴하면 씬 UI 참조가 사라짐
            enabled = false;
            Destroy(this);
            return;
        }

        SetSingleton();
        LoadLocalUISettings();
    }

    private void Start()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        StartCoroutine(CheckForUpdate());
#endif
    }

    private void OnEnable()
    {
        BindLoadingEvents();
    }

    private void OnDisable()
    {
        UnbindLoadingEvents();
    }

    private void Update()
    {
        UpdateConnectTimeMission();
    }

    private void UpdateConnectTimeMission()
    {
        _accumulatedConnectSeconds += Time.unscaledDeltaTime;
        if (_accumulatedConnectSeconds < SECONDS_PER_MINUTE)
        {
            return;
        }

        if (MissionManager.Instance == null || !HasActiveDailyMission())
        {
            return;
        }

        int elapsedMinutes = Mathf.FloorToInt(_accumulatedConnectSeconds / SECONDS_PER_MINUTE);
        _accumulatedConnectSeconds -= elapsedMinutes * SECONDS_PER_MINUTE;
        MissionManager.Instance.UpdateMissionProgress(MissionType.TotalPlayTime, elapsedMinutes);
    }

    private bool HasActiveDailyMission()
    {
        foreach (MissionData _ in MissionManager.Instance.GetDailyMissionList())
        {
            return true;
        }

        return false;
    }

    /// <summary> 씬별 WindowManager 및 PopupManager 참조 갱신 </summary>
    public void RegisterSceneManagers(WindowManager windowManager, PopupManager popupManager)
    {
        _windowManager = windowManager;
        _popupManager = popupManager;
    }

    /// <summary> 최초 실행 시 조작법 선택 완료 여부 확인 </summary>
    public bool IsControlInitialized()
    {
        return PlayerPrefs.GetInt(CONTROL_INIT_KEY, 0) == 1;
    }

    /// <summary> 조작법 선택 저장 </summary>
    public void SaveControlType(EControlType controlType)
    {
        _eCurControlType = controlType;
        PlayerPrefs.SetInt(CONTROL_TYPE_KEY, (int)controlType);
        PlayerPrefs.SetInt(CONTROL_INIT_KEY, 1);
        PlayerPrefs.Save();
    }

    /// <summary> 스킨 장착 인덱스 저장 </summary>
    public void SaveSelectedSkin(int skinIndex)
    {
        _selectedSkinIndex = skinIndex;
        PlayerPrefs.SetInt(SELECTED_SKIN_KEY, skinIndex);
        PlayerPrefs.Save();
    }

    /// <summary> 게임 모드 설정 </summary>
    public void SelectGameMode(EGameModeType gameModeType)
    {
        _eCurGameModeType = gameModeType;
    }

    /// <summary> 선택한 스테이지 및 게임 모드 설정 </summary>
    public void SelectStageAndGameMode(int stageIndex, EGameModeType gameModeType)
    {
        _selectedStageIndex = stageIndex;
        _eCurGameModeType = gameModeType;
    }

    /// <summary> 선택한 스테이지 및 난이도 설정 (호환용) </summary>
    public void SelectStageAndDifficulty(int stageIndex, EDifficultyType difficultyType)
    {
        _selectedStageIndex = stageIndex;
        _eCurDifficultyType = difficultyType;
    }

    private void LoadLocalUISettings()
    {
        _eCurControlType = (EControlType)PlayerPrefs.GetInt(CONTROL_TYPE_KEY, (int)EControlType.TouchThreeSplit);
        _selectedSkinIndex = PlayerPrefs.GetInt(SELECTED_SKIN_KEY, 0);
    }

    private void BindLoadingEvents()
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        GameManager.Instance.OnProgressChanged += HandleProgressChanged;
        GameManager.Instance.OnLoadingComplete += HandleLoadingComplete;
    }

    private void UnbindLoadingEvents()
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        GameManager.Instance.OnProgressChanged -= HandleProgressChanged;
        GameManager.Instance.OnLoadingComplete -= HandleLoadingComplete;
    }

    private void HandleProgressChanged(float progress)
    {
        if (_windowManager == null)
        {
            return;
        }

        _windowManager.ShowLoading();
        _windowManager.SetLoadingProgress(progress);
    }

    private void HandleLoadingComplete()
    {
        if (_windowManager == null)
        {
            return;
        }

        _windowManager.HideLoading();
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    private IEnumerator CheckForUpdate()
    {
        yield return new WaitForSeconds(0.5f);

        AppUpdateManager appUpdateManager;
        PlayAsyncOperation<AppUpdateInfo, AppUpdateErrorCode> appUpdateInfoOperation;
        try
        {
            appUpdateManager = new AppUpdateManager();
            appUpdateInfoOperation = appUpdateManager.GetAppUpdateInfo();
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning($"[UIManager] 업데이트 매니저 초기화 실패: {ex.Message}");
            yield break;
        }

        yield return appUpdateInfoOperation;

        if (appUpdateInfoOperation.IsSuccessful)
        {
            AppUpdateInfo appUpdateInfoResult = appUpdateInfoOperation.GetResult();

            if (appUpdateInfoResult.UpdateAvailability == UpdateAvailability.UpdateAvailable)
            {
                AppUpdateOptions appUpdateOptions = AppUpdateOptions.ImmediateAppUpdateOptions();
                AppUpdateRequest startUpdateRequest = appUpdateManager.StartUpdate(appUpdateInfoResult, appUpdateOptions);

                while (!startUpdateRequest.IsDone)
                {
                    if (startUpdateRequest.Status == AppUpdateStatus.Downloading)
                    {
                        Debug.Log("업데이트 다운로드 진행중");
                    }
                    else if (startUpdateRequest.Status == AppUpdateStatus.Downloaded)
                    {
                        Debug.Log("다운로드가 완료");
                    }

                    yield return null;
                }

                PlayAsyncOperation<VoidResult, AppUpdateErrorCode> result = appUpdateManager.CompleteUpdate();
                while (!result.IsDone)
                {
                    yield return new WaitForEndOfFrame();
                }
            }
            else if (appUpdateInfoResult.UpdateAvailability == UpdateAvailability.UpdateNotAvailable)
            {
                Debug.Log("업데이트가 없습니다");
            }
        }
        else
        {
            Debug.LogWarning($"[UIManager] 업데이트 확인 실패: {appUpdateInfoOperation.Error}");
        }
    }
#endif
}
