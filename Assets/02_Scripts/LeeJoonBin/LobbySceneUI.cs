using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary> 로비 씬(01_Lobby) 전체 Window 및 PopUp UI 컨트롤러 </summary>
public class LobbySceneUI : MonoBehaviour
{
    [Header("Managers")]
    [SerializeField] private WindowManager _windowManager;
    [SerializeField] private PopupManager _popupManager;
    [SerializeField] private LobbyJellyShowcase _jellyShowcase;

    [Header("1. Control Select Window UI")]
    [SerializeField] private Image _controlSelectBG;
    [SerializeField] private Image _controlTitleImg;
    [SerializeField] private Image[] _arrControlBtnImg;
    [SerializeField] private Button[] _arrControlBtn;
    [SerializeField] private Image[] _arrControlLabelImg;
    [SerializeField] private Image _controlPreviewImg;
    [SerializeField] private Sprite[] _arrControlPreviewSprite;
    [SerializeField] private Sprite _controlTabSelectedSprite;
    [SerializeField] private Sprite _controlTabNormalSprite;
    [SerializeField] private Image _controlPreviewDiagramImg;
    [SerializeField] private Text _controlDescTxt;
    [SerializeField] private Image _confirmBtnBG;
    [SerializeField] private Button _confirmBtn;
    [SerializeField] private Image _confirmLabelImg;

    [Header("2. Lobby Window UI (Gold uses Text)")]
    [SerializeField] private Image _lobbyBG;
    [SerializeField] private Image _goldBG;
    [SerializeField] private Image _goldIconImg;
    [SerializeField] private Text _goldTxt;
    [SerializeField] private Image _lobbySettingBtnImg;
    [SerializeField] private Button _lobbySettingBtn;
    [SerializeField] private Image _skinBtnImg;
    [SerializeField] private Button _skinBtn;
    [SerializeField] private Image _stageBtnImg;
    [SerializeField] private Button _stageBtn;
    [SerializeField] private Image _missionBtnImg;
    [SerializeField] private Button _missionBtn;

    [Header("3. Skin Window UI")]
    [SerializeField] private Image _skinBG;
    [SerializeField] private Image _skinTitleImg;
    [SerializeField] private Image _skinSettingBtnImg;
    [SerializeField] private Button _skinSettingBtn;
    [SerializeField] private Image _skinBackBtnImg;
    [SerializeField] private Button _skinBackBtn;
    [SerializeField] private ScrollRect _skinScroll;
    [SerializeField] private Image[] _arrSkinSlotBG;
    [SerializeField] private Button[] _arrSkinSlotBtn;
    [SerializeField] private Image[] _arrSkinLockImg;
    [SerializeField] private Image _skinPreviewBG;
    [SerializeField] private Image _skinPreviewImg;
    [SerializeField] private Sprite _skinSlotNormalSprite;
    [SerializeField] private Sprite _skinSlotSelectedSprite;
    [SerializeField] private Text _skinGoldTxt;
    [SerializeField] private int[] _arrSkinPrices;

    [Header("4. Stage Window UI")]
    [SerializeField] private Image _stageBG;
    [SerializeField] private Image _stageTitleImg;
    [SerializeField] private Image _stageSettingBtnImg;
    [SerializeField] private Button _stageSettingBtn;
    [SerializeField] private Image _stageBackBtnImg;
    [SerializeField] private Button _stageBackBtn;

    [Header("Mode Selection (Normal vs Infinite)")]
    [SerializeField] private Image _normalModeBtnImg;
    [SerializeField] private Button _normalModeBtn;
    [SerializeField] private Image _normalModeLabelImg;
    [SerializeField] private Image _infiniteModeBtnImg;
    [SerializeField] private Button _infiniteModeBtn;
    [SerializeField] private Image _infiniteModeLabelImg;

    [SerializeField] private ScrollRect _stageScroll;
    [SerializeField] private LayoutElement[] _arrStageLayout;
    [SerializeField] private Image[] _arrStageItemImg;
    [SerializeField] private Button[] _arrStageItemBtn;
    [SerializeField] private Image[] _arrStageLockImg;
    [SerializeField] private Image _stageStartBtnBG;
    [SerializeField] private Button _stageStartBtn;
    [SerializeField] private Image _stageStartLabelImg;
    [SerializeField] private Sprite _stageStarGoldSprite;
    [SerializeField] private Sprite _stageStarEmptySprite;

    [Header("5. Setting Popup UI")]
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
    [SerializeField] private Image _controlChangeBtnImg;
    [SerializeField] private Button _controlChangeBtn;
    [SerializeField] private Text _settingCurControlTxt;
    [SerializeField] private Button _privacyPolicyBtn;
    [SerializeField] private string _privacyPolicyUrl = "";

    [Header("6. Mission Popup UI (Mission & Gold use Text)")]
    [SerializeField] private Image _missionPopupBG;
    [SerializeField] private Image _missionTitleImg;
    [SerializeField] private Image _missionCloseBtnImg;
    [SerializeField] private Button _missionCloseBtn;
    [SerializeField] private Image[] _arrMissionSlotBG;
    [SerializeField] private Image[] _arrMissionProgressFillImg;
    [SerializeField] private Text[] _arrMissionDetailTxt;
    [SerializeField] private Text[] _arrMissionProgressTxt;
    [SerializeField] private Text[] _arrMissionRewardGoldTxt;
    [SerializeField] private Button[] _arrMissionClaimBtn;
    [SerializeField] private int _defaultMissionRewardGold;
    [SerializeField] private int[] _arrMissionRewardById;

    [Header("7. Stage Confirm & Notice Popup UI (All Image)")]
    [SerializeField] private Image _confirmPopupBG;
    [SerializeField] private Image _confirmMsgImg;
    [SerializeField] private Text _confirmStageTitleTxt;
    [SerializeField] private Text _confirmStageDescTxt;
    [SerializeField] private Image _yesBtnImg;
    [SerializeField] private Button _yesBtn;
    [SerializeField] private Image _noBtnImg;
    [SerializeField] private Button _noBtn;
    [SerializeField] private Image _noticePopupBG;
    [SerializeField] private Image _noticeMsgImg;
    [SerializeField] private Text _noticeMsgTxt;
    [SerializeField] private Image _noticeOkBtnImg;
    [SerializeField] private Button _noticeOkBtn;

    private EControlType _ePendingControlType = EControlType.TouchThreeSplit;
    private EGameModeType _eCurGameModeType = EGameModeType.Normal;
    private EDifficultyType _eCurDifficultyType = EDifficultyType.Easy;
    private int _selectedStageIndex = 0;
    private int _pendingPurchaseSkinIndex = -1;
    private readonly List<MissionData> _displayedMissions = new List<MissionData>();
    private SaveLoadData _saveLoadData;
    private const string MISSION_CLAIMED_KEY_PREFIX = "MissionClaimed_";
    private Text _skinPreviewNameTxt;
    private Text _skinPreviewDescTxt;

    private static readonly string[] ControlModeNames =
    {
        "화면 3분할",
        "버튼 조작",
        "스와이프"
    };

    private static readonly string[] ControlGuideDescs =
    {
        "화면 좌/우를 터치하여 방향을 전환하고,\n중앙을 터치해 점프하세요!",
        "하단 좌/우 버튼으로 방향을 전환하고,\n가운데 점프 버튼으로 점프하세요!",
        "좌우로 스와이프하여 방향을 전환하고,\n화면을 탭해 점프하세요!"
    };

    private static readonly string[] SkinDisplayNames =
    {
        "Blue", "Yellow", "Mint", "Pink", "Purple", "Gray", "Gold", "Starry", "Ice"
    };

    private static readonly string[] SkinDisplayDescs =
    {
        "기본 슬라임",
        "상큼 레몬 슬라임",
        "시원 민트 슬라임",
        "달콤 피치 슬라임",
        "신비 라벤더 슬라임",
        "구름 그레이 슬라임",
        "반짝 골드 슬라임",
        "별빛 갤럭시 슬라임",
        "얼음 스카이 슬라임"
    };

    private void Awake()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.RegisterSceneManagers(_windowManager, _popupManager);
        }

        BindButtons();
    }

    private void Start()
    {
        if (_popupManager != null)
        {
            _popupManager.HideAllPopups();
        }

        bool isControlInit = UIManager.Instance != null && UIManager.Instance.IsControlInitialized();
        if (_windowManager != null)
        {
            _windowManager.HideLoading();
            _windowManager.ShowWindow(isControlInit ? EWindowType.Lobby : EWindowType.ControlSelect);
        }

        LoadGameData();
        _ePendingControlType = UIManager.Instance != null ? UIManager.Instance.ECurControlType : EControlType.TouchThreeSplit;
        RefreshControlSelectVisuals(_ePendingControlType);
        UpdateModeButtonVisuals();
        RefreshStageSelection(0);
        ApplySelectedSkinVisual(GetSavedSkinIndex(), false);

        if (MissionManager.Instance != null)
        {
            MissionManager.Instance.OnMissionUpdate += RefreshMissionUI;
        }
    }

    private void OnDestroy()
    {
        if (MissionManager.Instance != null)
        {
            MissionManager.Instance.OnMissionUpdate -= RefreshMissionUI;
        }
    }

    /// <summary> 세이브 데이터 및 로컬 UI 설정 로드 </summary>
    public void LoadGameData()
    {
        _saveLoadData = GameManager.Instance.SaveLoadManager.LoadData();

        // 게임 시작 시 일일 미션 초기화 체크
        GameManager.Instance.CheckDailyReset();

        // 1번 미션: 출석체크 (게임 접속 시 완료)
        if (MissionManager.Instance != null)
        {
            MissionManager.Instance.UpdateMissionProgress(MissionType.EnterGame, 1);
        }

        if (_saveLoadData != null)
        {
            UpdateGoldText(_saveLoadData.Gold);
            RefreshSkinSlots();
            RefreshStageSlots();
        }

        RefreshMissionUI();
    }

    /// <summary> 골드 텍스트 갱신 (Text 사용) </summary>
    public void UpdateGoldText(int goldAmount)
    {
        string formatted = goldAmount.ToString("N0");
        if (_goldTxt != null)
        {
            _goldTxt.text = formatted;
        }

        if (_skinGoldTxt != null)
        {
            _skinGoldTxt.text = formatted;
        }
    }

    private int GetCurrentGold()
    {
        if (_saveLoadData == null && GameManager.Instance != null && GameManager.Instance.SaveLoadManager != null)
        {
            _saveLoadData = GameManager.Instance.SaveLoadManager.CurData ?? GameManager.Instance.SaveLoadManager.LoadData();
        }

        return _saveLoadData != null ? _saveLoadData.Gold : 0;
    }

    private void SetAndSaveGold(int newGold)
    {
        int clamped = Mathf.Max(0, newGold);
        if (_saveLoadData != null)
        {
            _saveLoadData.Gold = clamped;
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SaveGold(clamped);
            if (_saveLoadData == null && GameManager.Instance.SaveLoadManager != null)
            {
                _saveLoadData = GameManager.Instance.SaveLoadManager.CurData;
            }
        }

        UpdateGoldText(clamped);
    }

    private int GetMissionRewardGold(MissionData data)
    {
        if (data == null)
        {
            return 0;
        }

        if (_arrMissionRewardById != null && data.Id >= 1 && data.Id <= _arrMissionRewardById.Length)
        {
            int configured = _arrMissionRewardById[data.Id - 1];
            if (configured > 0)
            {
                return configured;
            }
        }

        if (_defaultMissionRewardGold > 0)
        {
            return _defaultMissionRewardGold;
        }

        return Mathf.Max(0, data.Reward);
    }

    private string GetMissionClaimedKey(int missionId)
    {
        return $"{MISSION_CLAIMED_KEY_PREFIX}{System.DateTime.UtcNow:yyyyMMdd}_{missionId}";
    }

    private bool IsMissionRewardClaimed(int missionId)
    {
        return PlayerPrefs.GetInt(GetMissionClaimedKey(missionId), 0) == 1;
    }

    private void MarkMissionRewardClaimed(int missionId)
    {
        PlayerPrefs.SetInt(GetMissionClaimedKey(missionId), 1);
        PlayerPrefs.Save();
    }

    private int GetSkinPrice(int slotIndex)
    {
        if (_arrSkinPrices != null && slotIndex >= 0 && slotIndex < _arrSkinPrices.Length)
        {
            return Mathf.Max(0, _arrSkinPrices[slotIndex]);
        }

        return 0;
    }

    private bool IsSkinUnlocked(int slotIndex)
    {
        if (slotIndex == 0)
        {
            return true;
        }

        if (_saveLoadData != null && _saveLoadData.ListSkinSaveData != null && slotIndex >= 0 && slotIndex < _saveLoadData.ListSkinSaveData.Count)
        {
            return _saveLoadData.ListSkinSaveData[slotIndex].IsSkin;
        }

        return false;
    }

    private void CacheMissionProgressFills()
    {
        int slotCount = _arrMissionSlotBG != null ? _arrMissionSlotBG.Length : 0;
        if (slotCount == 0)
        {
            return;
        }

        if (_arrMissionProgressFillImg == null || _arrMissionProgressFillImg.Length != slotCount)
        {
            Image[] resized = new Image[slotCount];
            if (_arrMissionProgressFillImg != null)
            {
                int copyLen = Mathf.Min(_arrMissionProgressFillImg.Length, slotCount);
                for (int i = 0; i < copyLen; i++) resized[i] = _arrMissionProgressFillImg[i];
            }
            _arrMissionProgressFillImg = resized;
        }

        for (int i = 0; i < slotCount; i++)
        {
            if (_arrMissionProgressFillImg[i] != null || _arrMissionSlotBG[i] == null)
            {
                continue;
            }

            Transform fillTr = _arrMissionSlotBG[i].transform.Find("CJ_ProgressBar/Fill");
            if (fillTr != null)
            {
                _arrMissionProgressFillImg[i] = fillTr.GetComponent<Image>();
            }
        }
    }

    /// <summary> 미션 팝업 실데이터 및 진행 게이지(FillAmount) 갱신 </summary>
    public void RefreshMissionUI()
    {
        CacheMissionProgressFills();

        // 기본 Fill 초기화 (프리팹 기본값 0.4 고착 방지)
        if (_arrMissionProgressFillImg != null)
        {
            for (int i = 0; i < _arrMissionProgressFillImg.Length; i++)
            {
                if (_arrMissionProgressFillImg[i] == null) continue;
                _arrMissionProgressFillImg[i].type = Image.Type.Filled;
                _arrMissionProgressFillImg[i].fillMethod = Image.FillMethod.Horizontal;
                _arrMissionProgressFillImg[i].fillOrigin = (int)Image.OriginHorizontal.Left;
                _arrMissionProgressFillImg[i].fillAmount = 0f;
            }
        }

        if (MissionManager.Instance == null)
        {
            return;
        }

        Dictionary<int, MissionProgress> progressById = new Dictionary<int, MissionProgress>();
        foreach (MissionProgress progress in MissionManager.Instance.GetMissionProgress())
        {
            if (progress != null)
            {
                progressById[progress.MissionId] = progress;
            }
        }

        List<MissionData> activeMissions = new List<MissionData>();
        foreach (MissionData data in MissionManager.Instance.GetDailyMissionList())
        {
            if (data != null) activeMissions.Add(data);
        }

        // 일일 미션 리스트가 아직 비어 있을 경우 전체 미션 목록의 앞 항목으로 안전 폴백
        if (activeMissions.Count == 0)
        {
            foreach (MissionData data in MissionManager.Instance.GetMissionDataList())
            {
                if (data != null) activeMissions.Add(data);
            }
        }

        int slotLimit = _arrMissionDetailTxt != null ? _arrMissionDetailTxt.Length : activeMissions.Count;
        int count = Mathf.Min(activeMissions.Count, slotLimit);
        _displayedMissions.Clear();

        for (int index = 0; index < count; index++)
        {
            MissionData data = activeMissions[index];
            _displayedMissions.Add(data);
            progressById.TryGetValue(data.Id, out MissionProgress progress);

            bool isClear = progress != null && progress.IsClear;
            bool isClaimed = isClear && IsMissionRewardClaimed(data.Id);
            bool canClaim = isClear && !isClaimed;
            int curProgress = progress != null ? progress.CurProgress : 0;
            int targetValue = Mathf.Max(1, data.TargetValue);
            float fillRatio = isClear ? 1f : Mathf.Clamp01((float)curProgress / targetValue);
            int rewardGold = GetMissionRewardGold(data);

            if (_arrMissionDetailTxt != null && index < _arrMissionDetailTxt.Length && _arrMissionDetailTxt[index] != null)
            {
                _arrMissionDetailTxt[index].text = MissionManager.Instance.GetMissionDetail(data.Id);
            }

            if (_arrMissionRewardGoldTxt != null && index < _arrMissionRewardGoldTxt.Length && _arrMissionRewardGoldTxt[index] != null)
            {
                if (isClaimed)
                {
                    _arrMissionRewardGoldTxt[index].text = "완료";
                }
                else if (canClaim)
                {
                    _arrMissionRewardGoldTxt[index].text = $"받기\n{rewardGold:N0}G";
                }
                else
                {
                    _arrMissionRewardGoldTxt[index].text = rewardGold.ToString("N0") + " G";
                }
            }

            if (_arrMissionClaimBtn != null && index < _arrMissionClaimBtn.Length && _arrMissionClaimBtn[index] != null)
            {
                _arrMissionClaimBtn[index].interactable = canClaim;
                Image btnImg = _arrMissionClaimBtn[index].targetGraphic as Image;
                if (btnImg != null)
                {
                    if (canClaim)
                    {
                        btnImg.color = new Color(1f, 0.88f, 0.35f, 1f);
                    }
                    else if (isClaimed)
                    {
                        btnImg.color = new Color(0.75f, 0.75f, 0.78f, 1f);
                    }
                    else
                    {
                        btnImg.color = Color.white;
                    }
                }
            }

            if (_arrMissionProgressTxt != null && index < _arrMissionProgressTxt.Length && _arrMissionProgressTxt[index] != null)
            {
                _arrMissionProgressTxt[index].text = isClear ? "완료!" : $"{Mathf.Min(curProgress, targetValue)}/{targetValue}";
            }

            if (_arrMissionProgressFillImg != null && index < _arrMissionProgressFillImg.Length && _arrMissionProgressFillImg[index] != null)
            {
                _arrMissionProgressFillImg[index].fillAmount = fillRatio;
            }
        }
    }

    private void OnClickMissionClaim(int slotIndex)
    {
        if (MissionManager.Instance == null || slotIndex < 0 || slotIndex >= _displayedMissions.Count)
        {
            return;
        }

        MissionData data = _displayedMissions[slotIndex];
        if (data == null || IsMissionRewardClaimed(data.Id))
        {
            return;
        }

        MissionProgress progress = null;
        foreach (MissionProgress p in MissionManager.Instance.GetMissionProgress())
        {
            if (p != null && p.MissionId == data.Id)
            {
                progress = p;
                break;
            }
        }

        if (progress == null || !progress.IsClear)
        {
            return;
        }

        int rewardGold = GetMissionRewardGold(data);
        SetAndSaveGold(GetCurrentGold() + rewardGold);
        MarkMissionRewardClaimed(data.Id);
        RefreshMissionUI();
        ShowNotice($"미션 보상 {rewardGold:N0} G를\n획득했습니다!");
    }

    /// <summary> 스킨 슬롯 해금 상태 갱신 </summary>
    private void RefreshSkinSlots()
    {
        if (_arrSkinLockImg == null)
        {
            return;
        }

        for (int i = 0; i < _arrSkinLockImg.Length; i++)
        {
            if (_arrSkinLockImg[i] == null)
            {
                continue;
            }

            // 기본 스킨(0번)은 항상 해금, 그 외는 세이브 데이터 확인
            bool isUnlocked = (i == 0);
            if (_saveLoadData != null && _saveLoadData.ListSkinSaveData != null && i < _saveLoadData.ListSkinSaveData.Count)
            {
                isUnlocked = isUnlocked || _saveLoadData.ListSkinSaveData[i].IsSkin;
            }

            _arrSkinLockImg[i].gameObject.SetActive(!isUnlocked);
        }
    }

    /// <summary> 스테이지 슬롯 잠금 상태 갱신 (1~16 스테이지) </summary>
    private void RefreshStageSlots()
    {
        if (_arrStageLockImg == null)
        {
            return;
        }

        for (int i = 0; i < _arrStageLockImg.Length; i++)
        {
            if (_arrStageLockImg[i] == null)
            {
                continue;
            }

            // 1스테이지(인덱스 0)는 항상 해금, 이후는 이전 스테이지 클리어 여부 확인
            bool isUnlocked = (i == 0);
            if (!isUnlocked && _saveLoadData != null && _saveLoadData.ListStageSaveData != null)
            {
                int prevIndex = i - 1;
                if (prevIndex < _saveLoadData.ListStageSaveData.Count)
                {
                    isUnlocked = _saveLoadData.ListStageSaveData[prevIndex].IsClear;
                }
            }

            _arrStageLockImg[i].gameObject.SetActive(!isUnlocked);

            // 스테이지 클리어 별 개수 갱신
            int starCnt = 0;
            if (_saveLoadData != null && _saveLoadData.ListStageSaveData != null && i < _saveLoadData.ListStageSaveData.Count)
            {
                starCnt = _saveLoadData.ListStageSaveData[i].StarCnt;
            }
            UpdateStageCardStars(i, starCnt);
        }

        RefreshStageSelection(_selectedStageIndex);
    }

    private void BindButtons()
    {
        if (_arrControlBtn != null)
        {
            for (int i = 0; i < _arrControlBtn.Length; i++)
            {
                int index = i;
                if (_arrControlBtn[i] != null)
                {
                    _arrControlBtn[i].onClick.AddListener(() => OnClickControlOption((EControlType)index));
                }
            }
        }

        if (_confirmBtn != null)
        {
            _confirmBtn.onClick.AddListener(OnClickConfirmControl);
        }

        if (_lobbySettingBtn != null) _lobbySettingBtn.onClick.AddListener(OpenSettingPopup);
        if (_skinSettingBtn != null) _skinSettingBtn.onClick.AddListener(OpenSettingPopup);
        if (_stageSettingBtn != null) _stageSettingBtn.onClick.AddListener(OpenSettingPopup);
        if (_settingCloseBtn != null) _settingCloseBtn.onClick.AddListener(() => _popupManager.HidePopup(EPopupType.Setting));

        if (_skinBtn != null) _skinBtn.onClick.AddListener(() =>
        {
            _windowManager.ShowWindow(EWindowType.Skin);
            EnsureJellyShowcase();
            if (_jellyShowcase != null) _jellyShowcase.SetViewMode(true);
            UpdateGoldText(GetCurrentGold());
            RefreshSkinSlots();
            ApplySelectedSkinVisual(GetSavedSkinIndex(), false);
        });
        if (_stageBtn != null) _stageBtn.onClick.AddListener(() => _windowManager.ShowWindow(EWindowType.Stage));
        if (_missionBtn != null) _missionBtn.onClick.AddListener(() =>
        {
            RefreshMissionUI();
            _popupManager.ShowPopup(EPopupType.Mission);
        });
        if (_missionCloseBtn != null) _missionCloseBtn.onClick.AddListener(() => _popupManager.HidePopup(EPopupType.Mission));

        if (_skinBackBtn != null) _skinBackBtn.onClick.AddListener(() =>
        {
            _windowManager.ShowWindow(EWindowType.Lobby);
            EnsureJellyShowcase();
            if (_jellyShowcase != null) _jellyShowcase.SetViewMode(false);
        });
        if (_stageBackBtn != null) _stageBackBtn.onClick.AddListener(() => _windowManager.ShowWindow(EWindowType.Lobby));

        // 모드 선택 버튼 바인딩 (일반 모드 vs 무한 모드)
        if (_normalModeBtn != null)
        {
            _normalModeBtn.onClick.AddListener(() => OnClickModeButton(EGameModeType.Normal));
        }

        if (_infiniteModeBtn != null)
        {
            _infiniteModeBtn.onClick.AddListener(() => OnClickModeButton(EGameModeType.Infinite));
        }

        if (_controlChangeBtn != null)
        {
            _controlChangeBtn.onClick.AddListener(() =>
            {
                _popupManager.HidePopup(EPopupType.Setting);
                if (UIManager.Instance != null)
                {
                    _ePendingControlType = UIManager.Instance.ECurControlType;
                }
                RefreshControlSelectVisuals(_ePendingControlType);
                _windowManager.ShowWindow(EWindowType.ControlSelect);
            });
        }

        if (_privacyPolicyBtn != null)
        {
            _privacyPolicyBtn.onClick.AddListener(OnClickPrivacyPolicy);
        }

        if (_arrSkinSlotBtn != null)
        {
            for (int i = 0; i < _arrSkinSlotBtn.Length; i++)
            {
                int slotIndex = i;
                if (_arrSkinSlotBtn[i] != null)
                {
                    _arrSkinSlotBtn[i].onClick.AddListener(() => OnClickSkinSlot(slotIndex));
                }
            }
        }

        if (_arrMissionClaimBtn != null)
        {
            for (int i = 0; i < _arrMissionClaimBtn.Length; i++)
            {
                int slotIndex = i;
                if (_arrMissionClaimBtn[i] != null)
                {
                    _arrMissionClaimBtn[i].onClick.AddListener(() => OnClickMissionClaim(slotIndex));
                }
            }
        }

        if (_arrStageItemBtn != null)
        {
            for (int i = 0; i < _arrStageItemBtn.Length; i++)
            {
                int stageIdx = i;
                if (_arrStageItemBtn[i] != null)
                {
                    _arrStageItemBtn[i].onClick.AddListener(() => OnClickStageItem(stageIdx));
                }
            }
        }

        if (_stageStartBtn != null)
        {
            _stageStartBtn.onClick.AddListener(() =>
            {
                _pendingPurchaseSkinIndex = -1;
                UpdateStageConfirmPopup(_selectedStageIndex);
                _popupManager.ShowPopup(EPopupType.StageConfirm);
            });
        }

        if (_yesBtn != null)
        {
            _yesBtn.onClick.AddListener(OnClickStageConfirmYes);
        }

        if (_noBtn != null)
        {
            _noBtn.onClick.AddListener(() =>
            {
                _popupManager.HidePopup(EPopupType.StageConfirm);
                if (_pendingPurchaseSkinIndex >= 0)
                {
                    _pendingPurchaseSkinIndex = -1;
                    ApplySelectedSkinVisual(GetSavedSkinIndex(), false);
                    return;
                }

                if (_eCurGameModeType == EGameModeType.Infinite)
                {
                    _eCurGameModeType = EGameModeType.Normal;
                    UpdateModeButtonVisuals();
                }
            });
        }

        if (_noticeOkBtn != null)
        {
            _noticeOkBtn.onClick.AddListener(() => _popupManager.HidePopup(EPopupType.Notice));
        }

        if (_bgmMuteBtn != null)
        {
            _bgmMuteBtn.onClick.AddListener(() =>
            {
                // if (SoundManager.Instance != null) SoundManager.Instance.MuteBGM();
            });
        }

        if (_sfxMuteBtn != null)
        {
            _sfxMuteBtn.onClick.AddListener(() =>
            {
                // if (SoundManager.Instance != null) SoundManager.Instance.MuteSFX();
            });
        }

        if (_bgmSlider != null)
        {
            _bgmSlider.onValueChanged.AddListener(val =>
            {
                if (_bgmGaugeImg != null) _bgmGaugeImg.fillAmount = val;
                // if (SoundManager.Instance != null) SoundManager.Instance.BGMVolume(val);
            });
        }

        if (_sfxSlider != null)
        {
            _sfxSlider.onValueChanged.AddListener(val =>
            {
                if (_sfxGaugeImg != null) _sfxGaugeImg.fillAmount = val;
                // if (SoundManager.Instance != null) SoundManager.Instance.SFXVolume(val);
            });
        }
    }

    private void OnClickControlOption(EControlType controlType)
    {
        _ePendingControlType = controlType;
        RefreshControlSelectVisuals(controlType);
    }

    private void RefreshControlSelectVisuals(EControlType controlType)
    {
        int idx = (int)controlType;

        if (_arrControlBtn != null)
        {
            for (int i = 0; i < _arrControlBtn.Length; i++)
            {
                if (_arrControlBtn[i] == null) continue;
                Image pillImg = _arrControlBtn[i].targetGraphic as Image;
                if (pillImg == null || pillImg.gameObject == _arrControlBtn[i].gameObject) continue;

                bool isSelected = (i == idx);
                Sprite targetSprite = isSelected ? _controlTabSelectedSprite : _controlTabNormalSprite;
                if (targetSprite != null)
                {
                    pillImg.sprite = targetSprite;
                }
                pillImg.color = isSelected ? Color.white : new Color(0.92f, 0.90f, 0.98f, 0.96f);
                pillImg.transform.localScale = isSelected ? new Vector3(1.03f, 1.03f, 1f) : new Vector3(0.96f, 0.96f, 1f);
            }
        }

        Image previewTarget = _controlPreviewDiagramImg != null ? _controlPreviewDiagramImg : _controlPreviewImg;
        if (previewTarget != null && _arrControlPreviewSprite != null && idx >= 0 && idx < _arrControlPreviewSprite.Length && _arrControlPreviewSprite[idx] != null)
        {
            previewTarget.sprite = _arrControlPreviewSprite[idx];
        }

        if (_controlDescTxt != null && idx >= 0 && idx < ControlGuideDescs.Length)
        {
            _controlDescTxt.text = ControlGuideDescs[idx];
        }
    }

    private void OpenSettingPopup()
    {
        if (UIManager.Instance != null)
        {
            _ePendingControlType = UIManager.Instance.ECurControlType;
        }
        RefreshSettingControlText(_ePendingControlType);
        _popupManager.ShowPopup(EPopupType.Setting);
    }

    private void RefreshSettingControlText(EControlType controlType)
    {
        if (_settingCurControlTxt == null) return;
        int idx = Mathf.Clamp((int)controlType, 0, ControlModeNames.Length - 1);
        _settingCurControlTxt.text = $"현재: {ControlModeNames[idx]}";
    }

    private void OnClickConfirmControl()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.SaveControlType(_ePendingControlType);
        }

        RefreshSettingControlText(_ePendingControlType);
        _windowManager.ShowWindow(EWindowType.Lobby);
        ShowNotice("조작 방식이 설정되었습니다!");
    }

    private void OnClickSkinSlot(int slotIndex)
    {
        if (!IsSkinUnlocked(slotIndex))
        {
            ApplySelectedSkinVisual(slotIndex, false);
            _pendingPurchaseSkinIndex = slotIndex;
            UpdateSkinPurchaseConfirmPopup(slotIndex);
            _popupManager.ShowPopup(EPopupType.StageConfirm);
            return;
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.SaveSelectedSkin(slotIndex);
        }
        else
        {
            PlayerPrefs.SetInt("SelectedSkinIndex", slotIndex);
            PlayerPrefs.Save();
        }

        ApplySelectedSkinVisual(slotIndex, true);
    }

    private void UpdateSkinPurchaseConfirmPopup(int slotIndex)
    {
        CacheConfirmPopupTexts();

        int safeIdx = Mathf.Clamp(slotIndex, 0, SkinDisplayNames.Length - 1);
        int price = GetSkinPrice(slotIndex);
        int curGold = GetCurrentGold();

        if (_confirmStageTitleTxt != null)
        {
            _confirmStageTitleTxt.text = SkinDisplayNames[safeIdx];
        }

        if (_confirmStageDescTxt != null)
        {
            _confirmStageDescTxt.text = $"{price:N0} G로 구매하시겠습니까?\n(보유: {curGold:N0} G)";
        }
    }

    private void TryPurchaseSkin(int slotIndex)
    {
        int price = GetSkinPrice(slotIndex);
        int curGold = GetCurrentGold();

        if (curGold < price)
        {
            ApplySelectedSkinVisual(GetSavedSkinIndex(), false);
            ShowNotice($"골드가 부족합니다!\n(필요: {price:N0} G / 보유: {curGold:N0} G)");
            return;
        }

        SetAndSaveGold(curGold - price);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SaveSkin(slotIndex, true);
        }

        if (_saveLoadData != null && _saveLoadData.ListSkinSaveData != null && slotIndex >= 0 && slotIndex < _saveLoadData.ListSkinSaveData.Count)
        {
            _saveLoadData.ListSkinSaveData[slotIndex].IsSkin = true;
        }

        RefreshSkinSlots();

        if (UIManager.Instance != null)
        {
            UIManager.Instance.SaveSelectedSkin(slotIndex);
        }
        else
        {
            PlayerPrefs.SetInt("SelectedSkinIndex", slotIndex);
            PlayerPrefs.Save();
        }

        ApplySelectedSkinVisual(slotIndex, true);

        int safeIdx = Mathf.Clamp(slotIndex, 0, SkinDisplayNames.Length - 1);
        ShowNotice($"{SkinDisplayNames[safeIdx]} 스킨을\n구매했습니다!");
    }

    private int GetSavedSkinIndex()
    {
        return UIManager.Instance != null
            ? UIManager.Instance.SelectedSkinIndex
            : PlayerPrefs.GetInt("SelectedSkinIndex", 0);
    }

    private void EnsureJellyShowcase()
    {
        if (_jellyShowcase == null)
        {
            _jellyShowcase = Object.FindFirstObjectByType<LobbyJellyShowcase>();
        }
    }

    private void CacheSkinPreviewTexts()
    {
        if (_skinPreviewBG == null || (_skinPreviewNameTxt != null && _skinPreviewDescTxt != null))
        {
            return;
        }

        Text[] texts = _skinPreviewBG.GetComponentsInChildren<Text>(true);
        foreach (Text t in texts)
        {
            if (t.name != "CJ_Text") continue;
            if (t.fontSize >= 60 && _skinPreviewNameTxt == null)
            {
                _skinPreviewNameTxt = t;
            }
            else if (_skinPreviewDescTxt == null)
            {
                _skinPreviewDescTxt = t;
            }
        }
    }

    /// <summary> 장착된 스킨을 3D 로비/프리뷰 쇼케이스, 스킨 정보 텍스트, 슬롯 선택 테두리에 반영 </summary>
    public void ApplySelectedSkinVisual(int skinIndex, bool playJump)
    {
        EnsureJellyShowcase();
        if (_jellyShowcase != null)
        {
            _jellyShowcase.ShowSkin(skinIndex, playJump);
        }

        CacheSkinPreviewTexts();
        int safeIdx = Mathf.Clamp(skinIndex, 0, SkinDisplayNames.Length - 1);
        if (_skinPreviewNameTxt != null) _skinPreviewNameTxt.text = SkinDisplayNames[safeIdx];
        if (_skinPreviewDescTxt != null)
        {
            string desc = SkinDisplayDescs[safeIdx];
            if (!IsSkinUnlocked(skinIndex))
            {
                desc = $"{desc} ({GetSkinPrice(skinIndex):N0} G)";
            }
            _skinPreviewDescTxt.text = desc;
        }

        if (_arrSkinSlotBtn != null && (_skinSlotNormalSprite != null || _skinSlotSelectedSprite != null))
        {
            for (int i = 0; i < _arrSkinSlotBtn.Length; i++)
            {
                if (_arrSkinSlotBtn[i] == null) continue;
                Image slotFrame = _arrSkinSlotBtn[i].targetGraphic as Image;
                if (slotFrame == null) continue;
                Sprite targetSp = (i == skinIndex) ? _skinSlotSelectedSprite : _skinSlotNormalSprite;
                if (targetSp != null)
                {
                    slotFrame.sprite = targetSp;
                }
            }
        }
    }

    private void OnClickStageItem(int stageIndex)
    {
        bool isLocked = _arrStageLockImg != null && stageIndex < _arrStageLockImg.Length && _arrStageLockImg[stageIndex] != null && _arrStageLockImg[stageIndex].gameObject.activeSelf;
        if (isLocked)
        {
            ShowNotice("이전 스테이지를 클리어하면\n해금됩니다.");
            return;
        }

        RefreshStageSelection(stageIndex);
    }

    private void RefreshStageSelection(int selectedIndex)
    {
        _selectedStageIndex = selectedIndex;
        if (_arrStageLayout == null)
        {
            return;
        }

        for (int i = 0; i < _arrStageLayout.Length; i++)
        {
            bool isSelected = (i == selectedIndex);
            if (_arrStageLayout[i] != null)
            {
                _arrStageLayout[i].preferredWidth = isSelected ? 520f : 100f;
            }

            Transform itemT = _arrStageLayout[i] != null ? _arrStageLayout[i].transform : null;
            if (itemT == null) continue;

            bool isLocked = _arrStageLockImg != null && i < _arrStageLockImg.Length && _arrStageLockImg[i] != null && _arrStageLockImg[i].gameObject.activeSelf;

            Transform detail = itemT.Find("CJ_StageDetail");
            if (detail != null)
            {
                detail.gameObject.SetActive(isSelected && !isLocked);
            }

            Transform compactNum = itemT.Find("CJ_StageCompactNum");
            if (compactNum != null)
            {
                compactNum.gameObject.SetActive(!isSelected && !isLocked);
            }
        }
    }

    private void UpdateStageCardStars(int stageIndex, int starCount)
    {
        if (_arrStageLayout == null || stageIndex < 0 || stageIndex >= _arrStageLayout.Length || _arrStageLayout[stageIndex] == null)
        {
            return;
        }

        Transform starsGroup = _arrStageLayout[stageIndex].transform.Find("CJ_StageDetail/StarsGroup");
        if (starsGroup == null) return;

        for (int s = 0; s < 3; s++)
        {
            Transform starT = starsGroup.Find($"Star_{s + 1}");
            if (starT == null) continue;
            Image starImg = starT.GetComponent<Image>();
            if (starImg == null) continue;

            bool earned = s < starCount;
            if (earned && _stageStarGoldSprite != null) starImg.sprite = _stageStarGoldSprite;
            else if (!earned && _stageStarEmptySprite != null) starImg.sprite = _stageStarEmptySprite;
        }
    }

    /// <summary> 모드 버튼 클릭 처리 (일반 모드 vs 무한 모드) </summary>
    private void OnClickModeButton(EGameModeType modeType)
    {
        /*
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySFX(SFXType.Button);
        }
        */

        _eCurGameModeType = modeType;
        UpdateModeButtonVisuals();

        if (modeType == EGameModeType.Infinite)
        {
            _pendingPurchaseSkinIndex = -1;
            UpdateChallengeConfirmPopup();
            _popupManager.ShowPopup(EPopupType.StageConfirm);
            return;
        }

        // 일반 모드 선택 시 스테이지 스크롤 활성화
        if (_stageScroll != null)
        {
            _stageScroll.gameObject.SetActive(true);
        }
    }

    private void UpdateModeButtonVisuals()
    {
        // 부모 사각 Image는 투명 유지 (둥근 CJ_Button 자식 뒤로 사각 배경이 보이지 않도록)
        if (_normalModeBtnImg != null)
        {
            _normalModeBtnImg.color = new Color(1f, 1f, 1f, 0f);
        }

        if (_infiniteModeBtnImg != null)
        {
            _infiniteModeBtnImg.color = new Color(1f, 1f, 1f, 0f);
        }

        ApplyModePillVisual(_normalModeBtn, _eCurGameModeType == EGameModeType.Normal);
        ApplyModePillVisual(_infiniteModeBtn, _eCurGameModeType == EGameModeType.Infinite);
    }

    private void ApplyModePillVisual(Button btn, bool isSelected)
    {
        if (btn == null) return;

        Image pillImg = btn.targetGraphic as Image;
        if (pillImg != null && pillImg.gameObject != btn.gameObject)
        {
            pillImg.color = isSelected ? Color.white : new Color(0.80f, 0.78f, 0.90f, 0.92f);
            pillImg.transform.localScale = isSelected ? Vector3.one : new Vector3(0.96f, 0.96f, 1f);
        }
    }

    private void CacheConfirmPopupTexts()
    {
        if (_confirmPopupBG == null)
        {
            return;
        }

        Transform back = _confirmPopupBG.transform.Find("CJ_Back");
        if (back == null)
        {
            return;
        }

        if (_confirmStageTitleTxt == null)
        {
            Transform titlePlaque = back.Find("CJ_Button_Yellow");
            if (titlePlaque != null)
            {
                _confirmStageTitleTxt = titlePlaque.GetComponentInChildren<Text>(true);
            }
        }

        if (_confirmStageDescTxt == null)
        {
            Transform descObj = back.Find("CJ_Text");
            if (descObj != null)
            {
                _confirmStageDescTxt = descObj.GetComponent<Text>();
            }
        }
    }

    private void UpdateStageConfirmPopup(int stageIndex)
    {
        CacheConfirmPopupTexts();

        int stageNum = stageIndex + 1;
        if (_confirmStageTitleTxt != null)
        {
            _confirmStageTitleTxt.text = $"스테이지 {stageNum}";
        }

        if (_confirmStageDescTxt != null)
        {
            string desc;
            if (stageIndex < 4)
            {
                desc = "기본 스테이지\n젤리를 모아 골인하세요!";
            }
            else if (stageIndex < 8)
            {
                desc = "점프 스테이지\n점프하여 높은 지형을 넘어가요!";
            }
            else if (stageIndex < 12)
            {
                desc = "중력 반전 스테이지\n중력을 바꿔 길을 찾아가세요!";
            }
            else if (stageIndex < 16)
            {
                desc = "복합 스테이지\n점프와 중력 반전으로 도전하세요!";
            }
            else if (stageIndex < 20)
            {
                desc = "장애물 스테이지\n함정과 장애물을 피해 골인하세요!";
            }
            else
            {
                desc = "블랙아웃 스테이지\n어둠 속에서 길을 찾아 도전하세요!";
            }

            _confirmStageDescTxt.text = desc;
        }
    }

    private void UpdateChallengeConfirmPopup()
    {
        CacheConfirmPopupTexts();

        if (_confirmStageTitleTxt != null)
        {
            _confirmStageTitleTxt.text = "챌린지 모드";
        }

        if (_confirmStageDescTxt != null)
        {
            _confirmStageDescTxt.text = "끝없이 이어지는 무한 맵에\n도전해 보세요!";
        }
    }

    private void CacheNoticeMsgText()
    {
        if (_noticeMsgTxt != null || _noticePopupBG == null)
        {
            return;
        }

        Transform cjText = _noticePopupBG.transform.Find("CJ_Back/CJ_Text");
        if (cjText != null)
        {
            _noticeMsgTxt = cjText.GetComponent<Text>();
            if (_noticeMsgTxt != null) return;
        }

        foreach (Text t in _noticePopupBG.GetComponentsInChildren<Text>(true))
        {
            if (t.name == "CJ_Text")
            {
                _noticeMsgTxt = t;
                return;
            }
        }
    }

    /// <summary> 알림 팝업 문구를 상황에 맞게 교체한 뒤 표시 </summary>
    public void ShowNotice(string message)
    {
        CacheNoticeMsgText();
        if (_noticeMsgTxt != null)
        {
            _noticeMsgTxt.text = message;
        }

        if (_popupManager != null)
        {
            _popupManager.ShowPopup(EPopupType.Notice);
        }
    }

    private void OnClickPrivacyPolicy()
    {
        if (!string.IsNullOrWhiteSpace(_privacyPolicyUrl))
        {
            Application.OpenURL(_privacyPolicyUrl.Trim());
        }
        else
        {
            ShowNotice("개인정보처리방침 페이지를\n준비 중입니다.");
        }
    }

    private void OnClickStageConfirmYes()
    {
        _popupManager.HidePopup(EPopupType.StageConfirm);

        if (_pendingPurchaseSkinIndex >= 0)
        {
            int targetSkinIndex = _pendingPurchaseSkinIndex;
            _pendingPurchaseSkinIndex = -1;
            TryPurchaseSkin(targetSkinIndex);
            return;
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.SelectStageAndGameMode(_selectedStageIndex, _eCurGameModeType);
            UIManager.Instance.SelectStageAndDifficulty(_selectedStageIndex, _eCurDifficultyType);
        }

        if (_windowManager != null)
        {
            _windowManager.LoadSceneWithLoading("02_Game");
        }
        else
        {
            SceneManager.LoadScene("02_Game");
        }
    }
}
