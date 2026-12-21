using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary> 로비 스테이지 선택, 모드 전환(일반/무한) 및 스테이지 확인 팝업을 전담하는 섹션 </summary>
public sealed class LobbyStageSelectSection
{
    private static readonly string[] StageTierDescriptions =
    {
        "기본 스테이지\n젤리를 모아 골인하세요!",
        "점프 스테이지\n점프하여 높은 지형을 넘어가요!",
        "중력 반전 스테이지\n중력을 바꿔 길을 찾아가세요!",
        "복합 스테이지\n점프와 중력 반전으로 도전하세요!",
        "장애물 스테이지\n함정과 장애물을 피해 골인하세요!",
        "블랙아웃 스테이지\n어둠 속에서 길을 찾아 도전하세요!"
    };

    private static readonly Color UnselectedPillColor = new Color(0.80f, 0.78f, 0.90f, 0.92f);
    private static readonly Vector3 UnselectedPillScale = new Vector3(0.96f, 0.96f, 1f);

    private readonly Image _normalModeBtnImg;
    private readonly Button _normalModeBtn;
    private readonly Image _infiniteModeBtnImg;
    private readonly Button _infiniteModeBtn;
    private readonly ScrollRect _stageScroll;
    private readonly LayoutElement[] _stageLayouts;
    private readonly Image[] _stageLockImgs;
    private readonly Sprite _starGoldSprite;
    private readonly Sprite _starEmptySprite;

    private readonly Func<SaveLoadData> _getSaveData;
    private readonly Action<string> _showNotice;
    private readonly Action<string, string> _setConfirmTexts;
    private readonly Action _clearPendingSkinPurchase;

    public int SelectedStageIndex { get; private set; }
    public EGameModeType CurrentGameMode { get; private set; } = EGameModeType.Normal;

    public LobbyStageSelectSection(
        Image normalModeBtnImg,
        Button normalModeBtn,
        Image infiniteModeBtnImg,
        Button infiniteModeBtn,
        ScrollRect stageScroll,
        LayoutElement[] stageLayouts,
        Image[] stageLockImgs,
        Sprite starGoldSprite,
        Sprite starEmptySprite,
        Func<SaveLoadData> getSaveData,
        Action<string> showNotice,
        Action<string, string> setConfirmTexts,
        Action clearPendingSkinPurchase)
    {
        _normalModeBtnImg = normalModeBtnImg;
        _normalModeBtn = normalModeBtn;
        _infiniteModeBtnImg = infiniteModeBtnImg;
        _infiniteModeBtn = infiniteModeBtn;
        _stageScroll = stageScroll;
        _stageLayouts = stageLayouts;
        _stageLockImgs = stageLockImgs;
        _starGoldSprite = starGoldSprite;
        _starEmptySprite = starEmptySprite;
        _getSaveData = getSaveData;
        _showNotice = showNotice;
        _setConfirmTexts = setConfirmTexts;
        _clearPendingSkinPurchase = clearPendingSkinPurchase;
    }

    public void RefreshSlots()
    {
        if (_stageLockImgs == null) return;

        SaveLoadData saveData = _getSaveData?.Invoke();
        for (int i = 0; i < _stageLockImgs.Length; i++)
        {
            if (_stageLockImgs[i] == null) continue;

            bool isUnlocked = i == 0;
            if (!isUnlocked && saveData != null && saveData.ListStageSaveData != null)
            {
                int prevIndex = i - 1;
                if (prevIndex < saveData.ListStageSaveData.Count)
                {
                    isUnlocked = saveData.ListStageSaveData[prevIndex].IsClear;
                }
            }

            _stageLockImgs[i].gameObject.SetActive(!isUnlocked);

            int starCnt = 0;
            if (saveData != null && saveData.ListStageSaveData != null && i < saveData.ListStageSaveData.Count)
            {
                starCnt = saveData.ListStageSaveData[i].StarCnt;
            }
            UpdateCardStars(i, starCnt);
        }

        SelectStage(SelectedStageIndex);
    }

    public void OnClickStageItem(int stageIndex)
    {
        bool isLocked = _stageLockImgs != null && stageIndex < _stageLockImgs.Length &&
                        _stageLockImgs[stageIndex] != null && _stageLockImgs[stageIndex].gameObject.activeSelf;
        if (isLocked)
        {
            _showNotice?.Invoke("이전 스테이지를 클리어하면\n해금됩니다.");
            return;
        }

        SelectStage(stageIndex);
    }

    public void SelectStage(int selectedIndex)
    {
        SelectedStageIndex = selectedIndex;
        if (_stageLayouts == null) return;

        for (int i = 0; i < _stageLayouts.Length; i++)
        {
            bool isSelected = i == selectedIndex;
            if (_stageLayouts[i] != null)
            {
                _stageLayouts[i].preferredWidth = isSelected ? 520f : 100f;
            }

            Transform itemT = _stageLayouts[i] != null ? _stageLayouts[i].transform : null;
            if (itemT == null) continue;

            bool isLocked = _stageLockImgs != null && i < _stageLockImgs.Length &&
                            _stageLockImgs[i] != null && _stageLockImgs[i].gameObject.activeSelf;

            Transform detail = itemT.Find("CJ_StageDetail");
            if (detail != null) detail.gameObject.SetActive(isSelected && !isLocked);

            Transform compactNum = itemT.Find("CJ_StageCompactNum");
            if (compactNum != null) compactNum.gameObject.SetActive(!isSelected && !isLocked);
        }
    }

    public void OnClickModeButton(EGameModeType modeType)
    {
        CurrentGameMode = modeType;
        UpdateModeButtonVisuals();

        if (modeType == EGameModeType.Infinite)
        {
            _clearPendingSkinPurchase?.Invoke();
            _setConfirmTexts?.Invoke("챌린지 모드", "끝없이 이어지는 무한 맵에\n도전해 보세요!");
            PopupManager.Instance?.ShowPopup(EPopupType.StageConfirm);
            return;
        }

        if (_stageScroll != null)
        {
            _stageScroll.gameObject.SetActive(true);
        }
    }

    public void OpenStageStartConfirm()
    {
        _clearPendingSkinPurchase?.Invoke();
        int tierIdx = Mathf.Clamp(SelectedStageIndex / 4, 0, StageTierDescriptions.Length - 1);
        _setConfirmTexts?.Invoke($"스테이지 {SelectedStageIndex + 1}", StageTierDescriptions[tierIdx]);
        PopupManager.Instance?.ShowPopup(EPopupType.StageConfirm);
    }

    public void UpdateModeButtonVisuals()
    {
        if (_normalModeBtnImg != null) _normalModeBtnImg.color = new Color(1f, 1f, 1f, 0f);
        if (_infiniteModeBtnImg != null) _infiniteModeBtnImg.color = new Color(1f, 1f, 1f, 0f);

        ApplyModePillVisual(_normalModeBtn, CurrentGameMode == EGameModeType.Normal);
        ApplyModePillVisual(_infiniteModeBtn, CurrentGameMode == EGameModeType.Infinite);
    }

    private void UpdateCardStars(int stageIndex, int starCount)
    {
        if (_stageLayouts == null || stageIndex < 0 || stageIndex >= _stageLayouts.Length || _stageLayouts[stageIndex] == null)
        {
            return;
        }

        Transform starsGroup = _stageLayouts[stageIndex].transform.Find("CJ_StageDetail/StarsGroup");
        if (starsGroup == null) return;

        for (int s = 0; s < 3; s++)
        {
            Transform starT = starsGroup.Find($"Star_{s + 1}");
            if (starT == null) continue;
            Image starImg = starT.GetComponent<Image>();
            if (starImg == null) continue;

            bool earned = s < starCount;
            if (earned && _starGoldSprite != null) starImg.sprite = _starGoldSprite;
            else if (!earned && _starEmptySprite != null) starImg.sprite = _starEmptySprite;
        }
    }

    private static void ApplyModePillVisual(Button btn, bool isSelected)
    {
        if (btn == null) return;
        if (btn.targetGraphic is Image pillImg && pillImg.gameObject != btn.gameObject)
        {
            pillImg.color = isSelected ? Color.white : UnselectedPillColor;
            pillImg.transform.localScale = isSelected ? Vector3.one : UnselectedPillScale;
        }
    }
}
