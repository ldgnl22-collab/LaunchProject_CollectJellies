using GravityCollect;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary> 인게임 씬(02_Game) HUD, 결과창, 환경설정 팝업 UI 컨트롤러 </summary>
public class GameSceneUI : MonoBehaviour
{
    [Header("Managers")]
    [SerializeField] private WindowManager _windowManager;
    [SerializeField] private PopupManager _popupManager;

    [Header("1. InGame HUD UI")]
    [SerializeField] private Image _scoreBG;
    [SerializeField] private Image _scoreStarImg;
    [SerializeField] private Image _scoreValueImg;
    [SerializeField] private Text _scoreValueTxt;
    [SerializeField] private Image _stageInfoImg;
    [SerializeField] private Text _stageInfoTxt;
    [SerializeField] private Image _pauseBtnImg;
    [SerializeField] private Button _pauseBtn;

    [Header("2. Control Type UI Groups")]
    [SerializeField] private GameObject _controlType1GroupObj;
    [SerializeField] private Button _touchLeftBtn;
    [SerializeField] private Button _touchCenterBtn;
    [SerializeField] private Button _touchRightBtn;

    [SerializeField] private GameObject _controlType2GroupObj;
    [SerializeField] private Image _leftMoveBtnImg;
    [SerializeField] private Button _leftMoveBtn;
    [SerializeField] private Image _jumpBtnImg;
    [SerializeField] private Button _jumpBtn;
    [SerializeField] private Image _rightMoveBtnImg;
    [SerializeField] private Button _rightMoveBtn;

    [SerializeField] private GameObject _controlType3GroupObj;

    [Header("3. Clear Result Popup UI")]
    [SerializeField] private Image _clearResultBG;
    [SerializeField] private Image[] _arrClearStarImg;
    [SerializeField] private Image[] _arrClearStarFillImg;
    [SerializeField] private Sprite _starGoldSprite;
    [SerializeField] private Sprite _starEmptySprite;
    [SerializeField] private Image _clearScoreBG;
    [SerializeField] private Image _clearScoreImg;
    [SerializeField] private Text _clearScoreTxt;
    [SerializeField] private Image _clearJellyBG;
    [SerializeField] private Image _clearJellyIconImg;
    [SerializeField] private Image _clearJellyCntImg;
    [SerializeField] private Text _clearJellyCntTxt;
    [SerializeField] private Image _clearRetryBG;
    [SerializeField] private Button _clearRetryBtn;
    [SerializeField] private Image _clearRetryLabelImg;
    [SerializeField] private Image _clearNextBG;
    [SerializeField] private Button _clearNextBtn;
    [SerializeField] private Image _clearNextLabelImg;
    [SerializeField] private Image _clearMainBG;
    [SerializeField] private Button _clearMainBtn;
    [SerializeField] private Image _clearMainLabelImg;

    [Header("4. Fail Result Popup UI")]
    [SerializeField] private Image _failResultBG;
    [SerializeField] private Image _failTitleImg;
    [SerializeField] private Image _failScoreBG;
    [SerializeField] private Image _failScoreImg;
    [SerializeField] private Text _failScoreTxt;
    [SerializeField] private Image[] _arrFailStarFillImg;
    [SerializeField] private Image _failJellyBG;
    [SerializeField] private Image _failJellyIconImg;
    [SerializeField] private Image _failJellyCntImg;
    [SerializeField] private Text _failJellyCntTxt;
    [SerializeField] private Image _failRetryBG;
    [SerializeField] private Button _failRetryBtn;
    [SerializeField] private Image _failRetryLabelImg;
    [SerializeField] private Image _failMainBG;
    [SerializeField] private Button _failMainBtn;
    [SerializeField] private Image _failMainLabelImg;

    [Header("5. InGame Setting Popup UI (800x820, All Image)")]
    [SerializeField] private Image _settingPopupBG;
    [SerializeField] private Image _settingTitleImg;
    [SerializeField] private Image _settingCloseBtnImg;
    [SerializeField] private Button _settingCloseBtn;
    [SerializeField] private Image _bgmIconImg;
    [SerializeField] private Button _bgmMuteBtn;
    [SerializeField] private Image _bgmGaugeBG;
    [SerializeField] private Image _bgmGaugeImg;
    [SerializeField] private Slider _bgmSlider;
    [SerializeField] private Image _bgmHandleImg;
    [SerializeField] private Image _sfxIconImg;
    [SerializeField] private Button _sfxMuteBtn;
    [SerializeField] private Image _sfxGaugeBG;
    [SerializeField] private Image _sfxGaugeImg;
    [SerializeField] private Slider _sfxSlider;
    [SerializeField] private Image _sfxHandleImg;
    [SerializeField] private Image _resumeBtnBG;
    [SerializeField] private Button _resumeBtn;
    [SerializeField] private Image _resumeLabelImg;
    [SerializeField] private Image _mainBtnBG;
    [SerializeField] private Button _mainBtn;
    [SerializeField] private Image _mainLabelImg;
    [SerializeField] private Button[] _arrSettingControlBtn;
    [SerializeField] private Sprite _settingCtrlSelectedSprite;
    [SerializeField] private Sprite _settingCtrlNormalSprite;

    [Header("Player Control Settings")]
    [SerializeField] private float _goalReachDistance = 1.2f;

    [Header("Star Fill Settings")]
    [SerializeField] private int _jelliesForThreeStars = 6; // 별 3개(6반칸) 기준 젤리 수 (기본 6개 = 1개당 반칸)

    [Header("6. Stage Gimmick UI")]
    [SerializeField] private Image _blackOutOverlayImg;

    private Transform _playerTransform;
    private Transform _endPointTransform;
    private JumpActionSample _jumpActionSample;
    private RotateAction _rotateAction;
    private JellyCollector _jellyCollector;
    private SlimeMotion _slimeMotion;

    private EControlType _eCurControlType = EControlType.BottomButton;
    private int _curScore = 0;
    private int _curJellyCount = 0;
    private bool _isGameEnded = false;
    private bool _isChallengeMode = false;
    private Vector3 _lastPlayerPos;
    private bool _hasLastPlayerPos = false;
    private float _traveledDistance = 0f;

    private bool _isBlackOutEnabled;
    private float _blackOutBrightDuration;
    private float _blackOutDarkDuration;
    private float _blackOutFadeDuration;
    private float _blackOutDarkAlpha;
    private float _blackOutTimer;

    public int CurScore => _curScore;
    public int CurJellyCount => _curJellyCount;
    public bool IsBlackOutEnabled => _isBlackOutEnabled;

    private void Awake()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.RegisterSceneManagers(_windowManager, _popupManager);
        }

        BindButtons();
        SetBlackOutAlpha(0f);
    }

    private void Start()
    {
        Time.timeScale = 1f;

        if (_popupManager != null)
        {
            _popupManager.HideAllPopups();
        }

        if (_windowManager != null)
        {
            _windowManager.HideLoading();
            _windowManager.ShowWindow(EWindowType.InGame);
        }

        _isChallengeMode = UIManager.Instance != null
            && UIManager.Instance.ECurGameModeType == EGameModeType.Infinite;
        _eCurControlType = UIManager.Instance != null ? UIManager.Instance.ECurControlType : EControlType.BottomButton;
        ApplyControlTypeUI(_eCurControlType);
        RefreshHUDTexts();

        TryBindPlayer();
    }

    private void Update()
    {
        if (!_isGameEnded && (_playerTransform == null || _slimeMotion == null))
        {
            TryBindPlayer();
        }

        // 플레이어 사망 상태 감지
        if (!_isGameEnded && _slimeMotion != null && _slimeMotion.IsDead)
        {
            TriggerFailResult();
            return;
        }

        UpdateBlackOutOverlay();

        // 챌린지 모드: 수평 이동 거리(m) 누적
        if (!_isGameEnded && _isChallengeMode && _playerTransform != null)
        {
            Vector3 curPos = _playerTransform.position;
            if (_hasLastPlayerPos)
            {
                float dx = curPos.x - _lastPlayerPos.x;
                float dz = curPos.z - _lastPlayerPos.z;
                _traveledDistance += Mathf.Sqrt(dx * dx + dz * dz);

                int meters = Mathf.FloorToInt(_traveledDistance);
                if (meters != _curScore)
                {
                    _curScore = meters;
                    RefreshHUDTexts();
                }
            }

            _lastPlayerPos = curPos;
            _hasLastPlayerPos = true;
            return;
        }

        // 골 지점 도달 감지
        if (!_isGameEnded && _playerTransform != null)
        {
            if (_endPointTransform == null)
            {
                TryBindEndPoint();
            }

            if (_endPointTransform != null &&
                Vector3.Distance(_playerTransform.position, _endPointTransform.position) <= _goalReachDistance)
            {
                TriggerClearResult(CalculateHalfStepStars());
                return;
            }
        }
    }

    private void OnDestroy()
    {
        UnbindPlayerEvents();
    }

    /// <summary> 스테이지 블랙아웃(깜빡임) 기믹 설정 </summary>
    public void ConfigureBlackOut(bool isEnabled, float brightDuration, float darkDuration, float fadeDuration, float darkAlpha)
    {
        _isBlackOutEnabled = isEnabled;
        _blackOutBrightDuration = Mathf.Max(0f, brightDuration);
        _blackOutDarkDuration = Mathf.Max(0f, darkDuration);
        _blackOutFadeDuration = Mathf.Max(0f, fadeDuration);
        _blackOutDarkAlpha = Mathf.Clamp01(darkAlpha);
        _blackOutTimer = 0f;
        SetBlackOutAlpha(0f);
    }

    private void UpdateBlackOutOverlay()
    {
        if (!_isBlackOutEnabled || _blackOutOverlayImg == null)
        {
            return;
        }

        if (_isGameEnded || Time.timeScale <= 0f)
        {
            SetBlackOutAlpha(0f);
            return;
        }

        float totalCycle = _blackOutBrightDuration + _blackOutDarkDuration + (_blackOutFadeDuration * 2f);
        if (totalCycle <= 0f)
        {
            SetBlackOutAlpha(0f);
            return;
        }

        _blackOutTimer = (_blackOutTimer + Time.deltaTime) % totalCycle;

        float t = _blackOutTimer;
        float alpha;
        if (t < _blackOutBrightDuration)
        {
            alpha = 0f;
        }
        else if (t < _blackOutBrightDuration + _blackOutFadeDuration)
        {
            float progress = (t - _blackOutBrightDuration) / _blackOutFadeDuration;
            alpha = Mathf.Lerp(0f, _blackOutDarkAlpha, progress);
        }
        else if (t < _blackOutBrightDuration + _blackOutFadeDuration + _blackOutDarkDuration)
        {
            alpha = _blackOutDarkAlpha;
        }
        else
        {
            float progress = _blackOutFadeDuration > 0f
                ? (t - (_blackOutBrightDuration + _blackOutFadeDuration + _blackOutDarkDuration)) / _blackOutFadeDuration
                : 1f;
            alpha = Mathf.Lerp(_blackOutDarkAlpha, 0f, progress);
        }

        SetBlackOutAlpha(alpha);
    }

    private void SetBlackOutAlpha(float alpha)
    {
        if (_blackOutOverlayImg == null)
        {
            return;
        }

        bool shouldBeActive = alpha > 0.001f;
        if (_blackOutOverlayImg.gameObject.activeSelf != shouldBeActive)
        {
            _blackOutOverlayImg.gameObject.SetActive(shouldBeActive);
        }

        Color c = _blackOutOverlayImg.color;
        c.a = alpha;
        _blackOutOverlayImg.color = c;
    }

    /// <summary> 씬 내의 플레이어 오브젝트를 검색하여 조작 및 수집 이벤트 바인딩 </summary>
    public void TryBindPlayer()
    {
        if (_playerTransform != null)
        {
            return;
        }

        RotateAction rotate = Object.FindFirstObjectByType<RotateAction>();
        if (rotate == null)
        {
            return;
        }

        _playerTransform = rotate.transform;
        _lastPlayerPos = _playerTransform.position;
        _hasLastPlayerPos = true;
        _rotateAction = rotate;
        _jumpActionSample = rotate.GetComponent<JumpActionSample>();
        _jellyCollector = rotate.GetComponent<JellyCollector>();
        _slimeMotion = rotate.GetComponent<SlimeMotion>();

        if (_jellyCollector != null)
        {
            _jellyCollector.OnCollected += HandleJellyCollected;
        }

        ApplyControlTypeUI(_eCurControlType);
        TryBindEndPoint();
    }

    private void TryBindEndPoint()
    {
        if (_endPointTransform != null)
        {
            return;
        }

        StageMapLoader mapLoader = Object.FindFirstObjectByType<StageMapLoader>();
        if (mapLoader != null && mapLoader.EndPointTransform != null)
        {
            _endPointTransform = mapLoader.EndPointTransform;
            return;
        }

        GameObject endObj = GameObject.Find("End_Point") ?? GameObject.Find("EndPoint");
        if (endObj != null)
        {
            _endPointTransform = endObj.transform;
        }
    }

    private void UnbindPlayerEvents()
    {
        if (_jellyCollector != null)
        {
            _jellyCollector.OnCollected -= HandleJellyCollected;
        }
    }

    /// <summary> 현재 선택된 조작법에 따라 하단/터치 UI 활성화 및 입력 모드 설정 </summary>
    public void ApplyControlTypeUI(EControlType controlType)
    {
        _eCurControlType = controlType;

        if (_controlType1GroupObj != null) _controlType1GroupObj.SetActive(controlType == EControlType.TouchThreeSplit);
        if (_controlType2GroupObj != null) _controlType2GroupObj.SetActive(controlType == EControlType.BottomButton);
        if (_controlType3GroupObj != null) _controlType3GroupObj.SetActive(controlType == EControlType.Swipe);

        // 회전 보간은 RotateAction 한 곳에서 항상 처리하고, 스와이프 입력만 조작법에 따라 토글
        if (_rotateAction != null)
        {
            _rotateAction.enabled = true;
            _rotateAction.SetSwipeInputEnabled(controlType == EControlType.Swipe);
        }

        RefreshSettingControlVisuals(controlType);
    }

    private void RefreshSettingControlVisuals(EControlType controlType)
    {
        if (_arrSettingControlBtn == null) return;
        int activeIdx = (int)controlType;
        for (int i = 0; i < _arrSettingControlBtn.Length; i++)
        {
            if (_arrSettingControlBtn[i] == null) continue;
            Image img = _arrSettingControlBtn[i].targetGraphic as Image;
            if (img == null) img = _arrSettingControlBtn[i].GetComponent<Image>();
            if (img == null) continue;

            bool isSelected = (i == activeIdx);
            Sprite sp = isSelected ? _settingCtrlSelectedSprite : _settingCtrlNormalSprite;
            if (sp != null) img.sprite = sp;
            img.color = isSelected ? Color.white : new Color(0.92f, 0.90f, 0.98f, 0.96f);
            _arrSettingControlBtn[i].transform.localScale = isSelected ? new Vector3(1.03f, 1.03f, 1f) : new Vector3(0.96f, 0.96f, 1f);
        }
    }

    private void OnClickSettingControlType(EControlType controlType)
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.SaveControlType(controlType);
        }
        ApplyControlTypeUI(controlType);
    }

    private void BindButtons()
    {
        // 1. 일시정지 및 설정 창 버튼
        if (_pauseBtn != null)
        {
            _pauseBtn.onClick.AddListener(() =>
            {
                // if (SoundManager.Instance != null) SoundManager.Instance.PlaySFX(SFXType.Button);
                Time.timeScale = 0f;
                RefreshSettingControlVisuals(_eCurControlType);
                _popupManager.ShowPopup(EPopupType.Setting);
            });
        }

        if (_arrSettingControlBtn != null)
        {
            for (int i = 0; i < _arrSettingControlBtn.Length; i++)
            {
                int idx = i;
                if (_arrSettingControlBtn[i] != null)
                {
                    _arrSettingControlBtn[i].onClick.AddListener(() => OnClickSettingControlType((EControlType)idx));
                }
            }
        }

        if (_settingCloseBtn != null)
        {
            _settingCloseBtn.onClick.AddListener(ResumeGame);
        }

        if (_resumeBtn != null)
        {
            _resumeBtn.onClick.AddListener(ResumeGame);
        }

        if (_mainBtn != null)
        {
            _mainBtn.onClick.AddListener(GoToLobby);
        }

        // 2. 조작법 1 (화면 3분할 터치) 버튼 바인딩
        if (_touchLeftBtn != null)
        {
            _touchLeftBtn.onClick.AddListener(RotateLeft);
        }

        if (_touchCenterBtn != null)
        {
            _touchCenterBtn.onClick.AddListener(DoJump);
        }

        if (_touchRightBtn != null)
        {
            _touchRightBtn.onClick.AddListener(RotateRight);
        }

        // 3. 조작법 2 (하단 좌/우/점프 버튼) 바인딩
        if (_leftMoveBtn != null)
        {
            _leftMoveBtn.onClick.AddListener(RotateLeft);
        }

        if (_jumpBtn != null)
        {
            _jumpBtn.onClick.AddListener(DoJump);
        }

        if (_rightMoveBtn != null)
        {
            _rightMoveBtn.onClick.AddListener(RotateRight);
        }

        // 4. 결과창 버튼 바인딩
        if (_clearRetryBtn != null) _clearRetryBtn.onClick.AddListener(RestartStage);
        if (_clearNextBtn != null) _clearNextBtn.onClick.AddListener(NextStage);
        if (_clearMainBtn != null) _clearMainBtn.onClick.AddListener(GoToLobby);

        if (_failRetryBtn != null) _failRetryBtn.onClick.AddListener(RestartStage);
        if (_failMainBtn != null) _failMainBtn.onClick.AddListener(GoToLobby);

        // 5. 사운드 볼륨 제어 바인딩
        if (_bgmMuteBtn != null)
        {
            _bgmMuteBtn.onClick.AddListener(() =>
            {
                if (SoundManager.Instance != null) SoundManager.Instance.MuteBGM();
            });
        }

        if (_sfxMuteBtn != null)
        {
            _sfxMuteBtn.onClick.AddListener(() =>
            {
                if (SoundManager.Instance != null) SoundManager.Instance.MuteSFX();
            });
        }

        if (_bgmSlider != null)
        {
            _bgmSlider.onValueChanged.AddListener(val =>
            {
                if (_bgmGaugeImg != null) _bgmGaugeImg.fillAmount = val;
                if (SoundManager.Instance != null) SoundManager.Instance.BGMVolume(val);
            });
        }

        if (_sfxSlider != null)
        {
            _sfxSlider.onValueChanged.AddListener(val =>
            {
                if (_sfxGaugeImg != null) _sfxGaugeImg.fillAmount = val;
                if (SoundManager.Instance != null) SoundManager.Instance.SFXVolume(val);
            });
        }
    }

    /// <summary> 좌회전 (RotateAction 단일 관리자로 위임) </summary>
    public void RotateLeft()
    {
        if (_isGameEnded || _rotateAction == null)
        {
            return;
        }

        /*
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySFX(SFXType.Button);
        }
        */

        _rotateAction.RotateLeft();
    }

    /// <summary> 우회전 (RotateAction 단일 관리자로 위임) </summary>
    public void RotateRight()
    {
        if (_isGameEnded || _rotateAction == null)
        {
            return;
        }

        /*
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySFX(SFXType.Button);
        }
        */

        _rotateAction.RotateRight();
    }

    /// <summary> 점프 실행 </summary>
    public void DoJump()
    {
        if (_isGameEnded || _jumpActionSample == null)
        {
            return;
        }

        _jumpActionSample.Jump();
    }

    /// <summary> 젤리 획득 시 HUD 및 미션 진행도 갱신 </summary>
    private void HandleJellyCollected()
    {
        if (_isGameEnded)
        {
            return;
        }

        _curJellyCount++;
        if (!_isChallengeMode)
        {
            _curScore += 100;
        }
        RefreshHUDTexts();

        /*
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySFX(SFXType.ItemDrop);
        }
        */

        if (MissionManager.Instance != null)
        {
            MissionManager.Instance.UpdateMissionProgress(MissionType.GetStageJellyCount, 1);
            MissionManager.Instance.UpdateMissionProgress(MissionType.GetItemCount, 1);
        }
    }

    /// <summary> 현재 획득 젤리 수를 별 3개 기준 0.5칸 단위로 환산 (0.0 ~ 3.0) </summary>
    public float CalculateHalfStepStars()
    {
        int target = Mathf.Max(1, _jelliesForThreeStars);
        float rawStars = Mathf.Clamp((float)_curJellyCount / target * 3f, 0f, 3f);
        return Mathf.Floor(rawStars * 2f + 0.0001f) * 0.5f;
    }

    /// <summary> 별 3개 FillAmount(0 / 0.5 / 1.0)를 클리어/실패창 공통 로직으로 적용 </summary>
    private void ApplyStarFillImages(Image[] fillImages, float starProgress)
    {
        if (fillImages == null) return;
        float clamped = Mathf.Clamp(starProgress, 0f, fillImages.Length);
        for (int i = 0; i < fillImages.Length; i++)
        {
            if (fillImages[i] == null) continue;
            float rawFill = Mathf.Clamp01(clamped - i);
            float snappedFill = Mathf.Floor(rawFill * 2f + 0.0001f) * 0.5f;
            fillImages[i].gameObject.SetActive(true);
            fillImages[i].type = Image.Type.Filled;
            fillImages[i].fillMethod = Image.FillMethod.Horizontal;
            fillImages[i].fillOrigin = (int)Image.OriginHorizontal.Left;
            fillImages[i].fillAmount = snappedFill;
        }
    }

    /// <summary> 스테이지 클리어 결과창 활성화 (정수 호환 오버로드) </summary>
    public void TriggerClearResult(int starCount)
    {
        TriggerClearResult((float)starCount);
    }

    /// <summary> 스테이지 클리어 결과창 활성화 (0.5칸 단위 별 진행도 지원) </summary>
    /// <param name="starProgress"> 획득한 별 진행도 (0.0 ~ 3.0, 0.5 단위) </param>
    public void TriggerClearResult(float starProgress)
    {
        if (_isGameEnded)
        {
            return;
        }

        _isGameEnded = true;
        Time.timeScale = 0f;
        SetBlackOutAlpha(0f);

        /*
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySFX(SFXType.Stage_Clear);
        }
        */

        float snappedStars = Mathf.Floor(Mathf.Clamp(starProgress, 0f, 3f) * 2f + 0.0001f) * 0.5f;
        int savedStarCnt = Mathf.Clamp(Mathf.FloorToInt(snappedStars), 0, 3);

        int stageIdx = UIManager.Instance != null ? UIManager.Instance.SelectedStageIndex : 0;
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SaveStage(stageIdx, true, _curScore, savedStarCnt);
        }

        if (MissionManager.Instance != null)
        {
            MissionManager.Instance.UpdateMissionProgress(MissionType.StageClearCount, 1);
            MissionManager.Instance.UpdateMissionProgress(MissionType.StageClearScore, _curScore);
        }

        if (_arrClearStarFillImg != null && _arrClearStarFillImg.Length > 0)
        {
            ApplyStarFillImages(_arrClearStarFillImg, snappedStars);
        }
        else if (_arrClearStarImg != null)
        {
            for (int i = 0; i < _arrClearStarImg.Length; i++)
            {
                if (_arrClearStarImg[i] == null) continue;
                bool earned = i < savedStarCnt;
                if (_starGoldSprite != null && _starEmptySprite != null)
                {
                    _arrClearStarImg[i].gameObject.SetActive(true);
                    _arrClearStarImg[i].sprite = earned ? _starGoldSprite : _starEmptySprite;
                }
                else
                {
                    _arrClearStarImg[i].gameObject.SetActive(earned);
                }
            }
        }

        RefreshResultTexts();

        int maxStageIndex = GetMaxStageIndex();
        bool hasNextStage = stageIdx < maxStageIndex;
        if (_clearNextBtn != null)
        {
            _clearNextBtn.gameObject.SetActive(hasNextStage);
        }

        if (_popupManager != null)
        {
            _popupManager.ShowPopup(EPopupType.ClearResult);
        }
    }

    /// <summary> 스테이지 실패 결과창 활성화 </summary>
    public void TriggerFailResult()
    {
        if (_isGameEnded)
        {
            return;
        }

        _isGameEnded = true;
        Time.timeScale = 0f;
        SetBlackOutAlpha(0f);

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySFX(SFXType.Stage_Failed);
        }

        ApplyStarFillImages(_arrFailStarFillImg, CalculateHalfStepStars());
        RefreshResultTexts();

        if (_popupManager != null)
        {
            _popupManager.ShowPopup(EPopupType.FailResult);
        }
    }

    private void RefreshHUDTexts()
    {
        if (_scoreValueTxt != null)
        {
            _scoreValueTxt.text = _isChallengeMode ? $"{_curScore:N0}m" : _curScore.ToString("N0");
        }

        if (_stageInfoTxt != null)
        {
            if (_isChallengeMode)
            {
                _stageInfoTxt.text = "CHALLENGE";
            }
            else
            {
                int stageNum = (UIManager.Instance != null ? UIManager.Instance.SelectedStageIndex : 0) + 1;
                _stageInfoTxt.text = $"STAGE {stageNum}";
            }
        }
    }

    private void RefreshResultTexts()
    {
        string scoreStr = _isChallengeMode ? $"{_curScore:N0}m" : _curScore.ToString("N0");
        string jellyStr = $"× {_curJellyCount}";

        if (_clearScoreTxt != null) _clearScoreTxt.text = scoreStr;
        if (_clearJellyCntTxt != null) _clearJellyCntTxt.text = jellyStr;
        if (_failScoreTxt != null) _failScoreTxt.text = scoreStr;
        if (_failJellyCntTxt != null) _failJellyCntTxt.text = jellyStr;
    }

    private void ResumeGame()
    {
        /*
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySFX(SFXType.Button);
        }
        */

        Time.timeScale = 1f;
        _popupManager.HidePopup(EPopupType.Setting);
    }

    private void RestartStage()
    {
        /*
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySFX(SFXType.Button);
        }
        */

        Time.timeScale = 1f;
        string sceneName = SceneManager.GetActiveScene().name;
        if (_windowManager != null)
        {
            _windowManager.LoadSceneWithLoading(sceneName);
        }
        else
        {
            SceneManager.LoadScene(sceneName);
        }
    }

    private void NextStage()
    {
        /*
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySFX(SFXType.Button);
        }
        */

        Time.timeScale = 1f;
        int maxStageIndex = GetMaxStageIndex();
        int curStage = UIManager.Instance != null ? UIManager.Instance.SelectedStageIndex : 0;
        if (curStage >= maxStageIndex)
        {
            GoToLobby();
            return;
        }

        int nextStage = Mathf.Clamp(curStage + 1, 0, maxStageIndex);
        if (UIManager.Instance != null)
        {
            UIManager.Instance.SelectStageAndDifficulty(nextStage, UIManager.Instance.ECurDifficultyType);
        }

        string sceneName = SceneManager.GetActiveScene().name;
        if (_windowManager != null)
        {
            _windowManager.LoadSceneWithLoading(sceneName);
        }
        else
        {
            SceneManager.LoadScene(sceneName);
        }
    }

    private int GetMaxStageIndex()
    {
        StageMapLoader mapLoader = Object.FindFirstObjectByType<StageMapLoader>();
        if (mapLoader != null && mapLoader.StageCount > 0)
        {
            return mapLoader.StageCount - 1;
        }
        return 15;
    }

    private void GoToLobby()
    {
        /*
        try
        {
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlaySFX(SFXType.Button);
            }
        }
        catch { }
        */

        Time.timeScale = 1f;
        if (PoolManager.Instance != null)
        {
            PoolManager.Instance.ClearPool();
        }

        if (_windowManager != null)
        {
            _windowManager.LoadSceneWithLoading("01_Lobby");
        }
        else
        {
            SceneManager.LoadScene("01_Lobby");
        }
    }
}

