using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary> 로비 씬(01_Lobby) 전체 Window 및 PopUp UI 코디네이터 </summary>
public class LobbySceneUI : MonoBehaviour
{
    [SerializeField] private LobbyJellyShowcase _jellyShowcase;

    [Header("1. Control Select Window UI")]
    [SerializeField] private Button[] _arrControlBtn;
    [SerializeField] private Image _controlPreviewImg;
    [SerializeField] private Sprite[] _arrControlPreviewSprite;
    [SerializeField] private Sprite _controlTabSelectedSprite;
    [SerializeField] private Sprite _controlTabNormalSprite;
    [SerializeField] private Image _controlPreviewDiagramImg;
    [SerializeField] private Text _controlDescTxt;
    [SerializeField] private Button _confirmBtn;

    [Header("2. Lobby Window UI (Gold uses Text)")]
    [SerializeField] private Text _goldTxt;
    [SerializeField] private Button _lobbySettingBtn;
    [SerializeField] private Button _skinBtn;
    [SerializeField] private Button _stageBtn;
    [SerializeField] private Button _missionBtn;

    [Header("3. Skin Window UI")]
    [SerializeField] private Button _skinSettingBtn;
    [SerializeField] private Button _skinBackBtn;
    [SerializeField] private ScrollRect _skinScroll;
    [SerializeField] private Button[] _arrSkinSlotBtn;
    [SerializeField] private Image[] _arrSkinLockImg;
    [SerializeField] private Image _skinPreviewBG;
    [SerializeField] private Sprite _skinSlotNormalSprite;
    [SerializeField] private Sprite _skinSlotSelectedSprite;
    [SerializeField] private Text _skinGoldTxt;
    [SerializeField] private int[] _arrSkinPrices;

    [Header("4. Stage Window UI")]
    [SerializeField] private Button _stageSettingBtn;
    [SerializeField] private Button _stageBackBtn;

    [Header("Mode Selection (Normal vs Infinite)")]
    [SerializeField] private Image _normalModeBtnImg;
    [SerializeField] private Button _normalModeBtn;
    [SerializeField] private Image _infiniteModeBtnImg;
    [SerializeField] private Button _infiniteModeBtn;

    [SerializeField] private ScrollRect _stageScroll;
    [SerializeField] private LayoutElement[] _arrStageLayout;
    [SerializeField] private Button[] _arrStageItemBtn;
    [SerializeField] private Image[] _arrStageLockImg;
    [SerializeField] private Button _stageStartBtn;
    [SerializeField] private Sprite _stageStarGoldSprite;
    [SerializeField] private Sprite _stageStarEmptySprite;

    [Header("5. Setting Popup UI")]
    [SerializeField] private Button _settingCloseBtn;
    [SerializeField] private Button _bgmMuteBtn;
    [SerializeField] private Slider _bgmSlider;
    [SerializeField] private Button _sfxMuteBtn;
    [SerializeField] private Slider _sfxSlider;
    [SerializeField] private Button _controlChangeBtn;
    [SerializeField] private Text _settingCurControlTxt;
    [SerializeField] private Button _privacyPolicyBtn;
    [SerializeField] private string _privacyPolicyUrl = "";

    [Header("6. Mission Popup UI (Mission & Gold use Text)")]
    [SerializeField] private Button _missionCloseBtn;
    [SerializeField] private Image[] _arrMissionSlotBG;
    [SerializeField] private Image[] _arrMissionProgressFillImg;
    [SerializeField] private Text[] _arrMissionDetailTxt;
    [SerializeField] private Text[] _arrMissionProgressTxt;
    [SerializeField] private Text[] _arrMissionRewardGoldTxt;
    [SerializeField] private Button[] _arrMissionClaimBtn;

    [Header("7. Stage Confirm & Notice Popup UI")]
    [SerializeField] private Image _confirmPopupBG;
    [SerializeField] private Text _confirmStageTitleTxt;
    [SerializeField] private Text _confirmStageDescTxt;
    [SerializeField] private Button _yesBtn;
    [SerializeField] private Button _noBtn;
    [SerializeField] private Image _noticePopupBG;
    [SerializeField] private Text _noticeMsgTxt;
    [SerializeField] private Button _noticeOkBtn;

    private readonly EDifficultyType _eCurDifficultyType = EDifficultyType.Easy;
    private SaveLoadData _saveLoadData;

    private LobbyControlSelectSection _controlSection;
    private LobbySkinShopSection _skinSection;
    private LobbyStageSelectSection _stageSection;
    private LobbyMissionSection _missionSection;

    private void Awake()
    {
        InitializeSections();
        BindButtons();
    }

    private void Start()
    {
        PopupManager.Instance?.HideAllPopups();

        bool isControlInit = UIManager.Instance != null && UIManager.Instance.IsControlInitialized();
        if (WindowManager.Instance != null)
        {
            WindowManager.Instance.HideLoading();
            WindowManager.Instance.ShowWindow(isControlInit ? EWindowType.Lobby : EWindowType.ControlSelect);
        }

        LoadGameData();
        _controlSection.SyncFromSaved();
        _stageSection.UpdateModeButtonVisuals();
        _stageSection.SelectStage(0);
        _skinSection.ApplySelectedVisual(_skinSection.GetSavedSkinIndex(), false);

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

    private void InitializeSections()
    {
        _controlSection = new LobbyControlSelectSection(
            _arrControlBtn,
            _controlPreviewImg,
            _controlPreviewDiagramImg,
            _arrControlPreviewSprite,
            _controlTabSelectedSprite,
            _controlTabNormalSprite,
            _controlDescTxt,
            _settingCurControlTxt,
            ShowNotice);

        _skinSection = new LobbySkinShopSection(
            _jellyShowcase,
            _arrSkinSlotBtn,
            _arrSkinLockImg,
            _skinPreviewBG,
            _skinSlotNormalSprite,
            _skinSlotSelectedSprite,
            _arrSkinPrices,
            () => _saveLoadData,
            GetCurrentGold,
            SetAndSaveGold,
            ShowNotice,
            SetConfirmPopupTexts);

        _stageSection = new LobbyStageSelectSection(
            _normalModeBtnImg,
            _normalModeBtn,
            _infiniteModeBtnImg,
            _infiniteModeBtn,
            _stageScroll,
            _arrStageLayout,
            _arrStageLockImg,
            _stageStarGoldSprite,
            _stageStarEmptySprite,
            () => _saveLoadData,
            ShowNotice,
            SetConfirmPopupTexts,
            () => _skinSection.ClearPendingPurchase());

        _missionSection = new LobbyMissionSection(
            _arrMissionSlotBG,
            _arrMissionProgressFillImg,
            _arrMissionDetailTxt,
            _arrMissionProgressTxt,
            _arrMissionRewardGoldTxt,
            _arrMissionClaimBtn,
            GetCurrentGold,
            SetAndSaveGold,
            ShowNotice);
    }

    /// <summary> 세이브 데이터 및 로컬 UI 설정 로드 </summary>
    public void LoadGameData()
    {
        _saveLoadData = GameManager.Instance.SaveLoadManager.LoadData();
        GameManager.Instance.CheckDailyReset();

        if (MissionManager.Instance != null)
        {
            MissionManager.Instance.UpdateMissionProgress(MissionType.EnterGame, 1);
        }

        if (_saveLoadData != null)
        {
            UpdateGoldText(_saveLoadData.Gold);
            _skinSection.RefreshSlots();
            _stageSection.RefreshSlots();
        }

        RefreshMissionUI();
    }

    /// <summary> 골드 텍스트 갱신 (Text 사용) </summary>
    public void UpdateGoldText(int goldAmount)
    {
        string formatted = goldAmount.ToString("N0");
        if (_goldTxt != null) _goldTxt.text = formatted;
        if (_skinGoldTxt != null) _skinGoldTxt.text = formatted;
    }

    /// <summary> 미션 팝업 실데이터 및 진행 게이지(FillAmount) 갱신 </summary>
    public void RefreshMissionUI() => _missionSection?.Refresh();

    /// <summary> 장착된 스킨을 3D 로비/프리뷰 쇼케이스, 스킨 정보 텍스트, 슬롯 선택 테두리에 반영 </summary>
    public void ApplySelectedSkinVisual(int skinIndex, bool playJump) =>
        _skinSection?.ApplySelectedVisual(skinIndex, playJump);

    /// <summary> 알림 팝업 문구를 상황에 맞게 교체한 뒤 표시 </summary>
    public void ShowNotice(string message)
    {
        CacheNoticeMsgText();
        if (_noticeMsgTxt != null) _noticeMsgTxt.text = message;
        PopupManager.Instance?.ShowPopup(EPopupType.Notice);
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
                    _arrControlBtn[i].onClick.AddListener(() => _controlSection.SelectOption((EControlType)index));
                }
            }
        }

        if (_confirmBtn != null) _confirmBtn.onClick.AddListener(() => _controlSection.Confirm());
        if (_lobbySettingBtn != null) _lobbySettingBtn.onClick.AddListener(OpenSettingPopup);
        if (_skinSettingBtn != null) _skinSettingBtn.onClick.AddListener(OpenSettingPopup);
        if (_stageSettingBtn != null) _stageSettingBtn.onClick.AddListener(OpenSettingPopup);
        if (_settingCloseBtn != null) _settingCloseBtn.onClick.AddListener(() => PopupManager.Instance?.HidePopup(EPopupType.Setting));

        if (_skinBtn != null)
        {
            _skinBtn.onClick.AddListener(() =>
            {
                WindowManager.Instance?.ShowWindow(EWindowType.Skin);
                _skinSection.SetShowcaseViewMode(true);
                UpdateGoldText(GetCurrentGold());
                _skinSection.RefreshSlots();
                _skinSection.ApplySelectedVisual(_skinSection.GetSavedSkinIndex(), false);
            });
        }

        if (_stageBtn != null) _stageBtn.onClick.AddListener(() => WindowManager.Instance?.ShowWindow(EWindowType.Stage));
        if (_missionBtn != null)
        {
            _missionBtn.onClick.AddListener(() =>
            {
                RefreshMissionUI();
                PopupManager.Instance?.ShowPopup(EPopupType.Mission);
            });
        }
        if (_missionCloseBtn != null) _missionCloseBtn.onClick.AddListener(() => PopupManager.Instance?.HidePopup(EPopupType.Mission));

        if (_skinBackBtn != null)
        {
            _skinBackBtn.onClick.AddListener(() =>
            {
                WindowManager.Instance?.ShowWindow(EWindowType.Lobby);
                _skinSection.SetShowcaseViewMode(false);
            });
        }

        if (_stageBackBtn != null) _stageBackBtn.onClick.AddListener(() => WindowManager.Instance?.ShowWindow(EWindowType.Lobby));
        if (_normalModeBtn != null) _normalModeBtn.onClick.AddListener(() => _stageSection.OnClickModeButton(EGameModeType.Normal));
        if (_infiniteModeBtn != null) _infiniteModeBtn.onClick.AddListener(() => _stageSection.OnClickModeButton(EGameModeType.Infinite));

        if (_controlChangeBtn != null)
        {
            _controlChangeBtn.onClick.AddListener(() =>
            {
                PopupManager.Instance?.HidePopup(EPopupType.Setting);
                _controlSection.SyncFromSaved();
                WindowManager.Instance?.ShowWindow(EWindowType.ControlSelect);
            });
        }

        if (_privacyPolicyBtn != null) _privacyPolicyBtn.onClick.AddListener(OnClickPrivacyPolicy);

        if (_arrSkinSlotBtn != null)
        {
            for (int i = 0; i < _arrSkinSlotBtn.Length; i++)
            {
                int slotIndex = i;
                if (_arrSkinSlotBtn[i] != null)
                {
                    _arrSkinSlotBtn[i].onClick.AddListener(() => _skinSection.OnClickSlot(slotIndex));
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
                    _arrMissionClaimBtn[i].onClick.AddListener(() => _missionSection.ClaimSlot(slotIndex));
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
                    _arrStageItemBtn[i].onClick.AddListener(() => _stageSection.OnClickStageItem(stageIdx));
                }
            }
        }

        if (_stageStartBtn != null) _stageStartBtn.onClick.AddListener(() => _stageSection.OpenStageStartConfirm());
        if (_yesBtn != null) _yesBtn.onClick.AddListener(OnClickStageConfirmYes);
        if (_noBtn != null) _noBtn.onClick.AddListener(OnClickStageConfirmNo);
        if (_noticeOkBtn != null) _noticeOkBtn.onClick.AddListener(() => PopupManager.Instance?.HidePopup(EPopupType.Notice));
    }

    private void OpenSettingPopup()
    {
        _controlSection.SyncFromSaved();
        PopupManager.Instance?.ShowPopup(EPopupType.Setting);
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
        PopupManager.Instance?.HidePopup(EPopupType.StageConfirm);

        if (_skinSection.PendingPurchaseSkinIndex >= 0)
        {
            _skinSection.ConfirmPendingPurchase();
            return;
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.SelectStageAndGameMode(_stageSection.SelectedStageIndex, _stageSection.CurrentGameMode);
            UIManager.Instance.SelectStageAndDifficulty(_stageSection.SelectedStageIndex, _eCurDifficultyType);
        }

        if (WindowManager.Instance != null)
        {
            WindowManager.Instance.LoadSceneWithLoading("02_Game");
        }
        else
        {
            SceneManager.LoadScene("02_Game");
        }
    }

    private void OnClickStageConfirmNo()
    {
        PopupManager.Instance?.HidePopup(EPopupType.StageConfirm);

        if (_skinSection.PendingPurchaseSkinIndex >= 0)
        {
            _skinSection.ClearPendingPurchase();
            _skinSection.ApplySelectedVisual(_skinSection.GetSavedSkinIndex(), false);
            return;
        }

        if (_stageSection.CurrentGameMode == EGameModeType.Infinite)
        {
            _stageSection.OnClickModeButton(EGameModeType.Normal);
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
        if (_saveLoadData != null) _saveLoadData.Gold = clamped;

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

    private void SetConfirmPopupTexts(string title, string desc)
    {
        CacheConfirmPopupTexts();
        if (_confirmStageTitleTxt != null) _confirmStageTitleTxt.text = title;
        if (_confirmStageDescTxt != null) _confirmStageDescTxt.text = desc;
    }

    private void CacheConfirmPopupTexts()
    {
        if (_confirmPopupBG == null) return;
        Transform back = _confirmPopupBG.transform.Find("CJ_Back");
        if (back == null) return;

        if (_confirmStageTitleTxt == null)
        {
            Transform titlePlaque = back.Find("CJ_Button_Yellow");
            if (titlePlaque != null) _confirmStageTitleTxt = titlePlaque.GetComponentInChildren<Text>(true);
        }

        if (_confirmStageDescTxt == null)
        {
            Transform descObj = back.Find("CJ_Text");
            if (descObj != null) _confirmStageDescTxt = descObj.GetComponent<Text>();
        }
    }

    private void CacheNoticeMsgText()
    {
        if (_noticeMsgTxt != null || _noticePopupBG == null) return;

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
}
