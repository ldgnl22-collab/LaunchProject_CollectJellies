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

    private EControlType _eCurControlType;
    private EGameModeType _eCurGameModeType = EGameModeType.Normal;
    private EDifficultyType _eCurDifficultyType;
    private int _selectedStageIndex;
    private int _selectedSkinIndex;
    private float _accumulatedConnectSeconds;

    public WindowManager WindowManager => WindowManager.Instance;
    public PopupManager PopupManager => PopupManager.Instance;
    public EControlType ECurControlType => _eCurControlType;
    public EGameModeType ECurGameModeType => _eCurGameModeType;
    public EDifficultyType ECurDifficultyType => _eCurDifficultyType;
    public int SelectedStageIndex => _selectedStageIndex;
    public int SelectedSkinIndex => _selectedSkinIndex;

    /// <summary> 앱 업데이트 확인 완료 여부 (안드로이드 실기기 외에는 즉시 완료) </summary>
    public bool IsUpdateCheckDone { get; private set; }
    /// <summary> 업데이트 확인 결과 강제 업데이트가 필요한지 여부 </summary>
    public bool IsUpdateRequired { get; private set; }
    /// <summary> 업데이트 확인 완료 시 호출 (인자: 강제 업데이트 필요 여부) </summary>
    public event System.Action<bool> OnUpdateCheckFinished;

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

#if !(UNITY_ANDROID && !UNITY_EDITOR)
        IsUpdateCheckDone = true;
#endif
    }

    private void Start()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        StartCoroutine(CheckForUpdate());
#endif
    }

    private void FinishUpdateCheck(bool isUpdateRequired)
    {
        IsUpdateRequired = isUpdateRequired;
        IsUpdateCheckDone = true;

        if (isUpdateRequired && PopupManager.Instance != null)
        {
            PopupManager.Instance.ShowPopup(EPopupType.ForceUpdate);
        }

        OnUpdateCheckFinished?.Invoke(isUpdateRequired);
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
        WindowManager windowManager = WindowManager.Instance;
        if (windowManager == null)
        {
            return;
        }

        windowManager.ShowLoading();
        windowManager.SetLoadingProgress(progress);
    }

    private void HandleLoadingComplete()
    {
        WindowManager windowManager = WindowManager.Instance;
        if (windowManager == null)
        {
            return;
        }

        windowManager.HideLoading();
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
            FinishUpdateCheck(false);
            yield break;
        }

        yield return appUpdateInfoOperation;

        if (!appUpdateInfoOperation.IsSuccessful)
        {
            // 스토어 외 설치(APK 직접 설치) 등으로 확인 불가 시 게임 진행 허용
            Debug.LogWarning($"[UIManager] 업데이트 확인 실패: {appUpdateInfoOperation.Error}");
            FinishUpdateCheck(false);
            yield break;
        }

        UpdateAvailability availability = appUpdateInfoOperation.GetResult().UpdateAvailability;
        bool isUpdateRequired = availability == UpdateAvailability.UpdateAvailable
                                || availability == UpdateAvailability.DeveloperTriggeredUpdateInProgress;

        if (!isUpdateRequired)
        {
            Debug.Log("업데이트가 없습니다");
        }

        FinishUpdateCheck(isUpdateRequired);
    }
#endif
}
