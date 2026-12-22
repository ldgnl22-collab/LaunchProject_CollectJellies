using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary> 로비 스킨 상점 슬롯 해금, 구매, 장착 및 3D 젤리 쇼케이스 동기화를 전담하는 섹션 </summary>
public sealed class LobbySkinShopSection
{
    private static readonly string[] SkinDisplayNames =
    {
        "Blue", "Yellow", "Mint", "Pink", "Purple", "Gray", "Gold", "Starry", "Ice",
        "Black", "Brown", "Green", "Lime", "Magenta", "Orange", "Peach", "Red", "White",
        "Crown", "Knight", "Unicorn", "Wizard", "Cyber", "Fire", "Water", "Leaf"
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
        "얼음 스카이 슬라임",
        "까만 밤 슬라임",
        "달콤 초코 슬라임",
        "싱그러운 초록 슬라임",
        "새콤 라임 슬라임",
        "톡톡 마젠타 슬라임",
        "상큼 오렌지 슬라임",
        "말랑 복숭아 슬라임",
        "새빨간 딸기 슬라임",
        "하얀 우유 슬라임",
        "반짝 왕관 젤리",
        "용감한 기사 젤리",
        "꿈꾸는 유니콘 젤리",
        "신비한 마법사 젤리",
        "미래에서 온 사이버 젤리",
        "활활 불꽃 젤리",
        "찰랑 물방울 젤리",
        "파릇 새싹 젤리"
    };

    private LobbyJellyShowcase _jellyShowcase;
    private readonly Button[] _slotBtns;
    private readonly Image[] _lockImgs;
    private readonly Image _previewBG;
    private readonly Sprite _slotNormalSprite;
    private readonly Sprite _slotSelectedSprite;
    private readonly int[] _skinPrices;

    private readonly Func<SaveLoadData> _getSaveData;
    private readonly Func<int> _getGold;
    private readonly Action<int> _setAndSaveGold;
    private readonly Action<string> _showNotice;
    private readonly Action<string, string> _setConfirmTexts;

    private Text _previewNameTxt;
    private Text _previewDescTxt;

    public int PendingPurchaseSkinIndex { get; private set; } = -1;

    public LobbySkinShopSection(
        LobbyJellyShowcase jellyShowcase,
        Button[] slotBtns,
        Image[] lockImgs,
        Image previewBG,
        Sprite slotNormalSprite,
        Sprite slotSelectedSprite,
        int[] skinPrices,
        Func<SaveLoadData> getSaveData,
        Func<int> getGold,
        Action<int> setAndSaveGold,
        Action<string> showNotice,
        Action<string, string> setConfirmTexts)
    {
        _jellyShowcase = jellyShowcase;
        _slotBtns = slotBtns;
        _lockImgs = lockImgs;
        _previewBG = previewBG;
        _slotNormalSprite = slotNormalSprite;
        _slotSelectedSprite = slotSelectedSprite;
        _skinPrices = skinPrices;
        _getSaveData = getSaveData;
        _getGold = getGold;
        _setAndSaveGold = setAndSaveGold;
        _showNotice = showNotice;
        _setConfirmTexts = setConfirmTexts;
    }

    public void ClearPendingPurchase() => PendingPurchaseSkinIndex = -1;

    public void SetShowcaseViewMode(bool isSkinView)
    {
        EnsureJellyShowcase();
        if (_jellyShowcase != null)
        {
            _jellyShowcase.SetViewMode(isSkinView);
        }
    }

    public void RefreshSlots()
    {
        if (_lockImgs == null) return;

        for (int i = 0; i < _lockImgs.Length; i++)
        {
            if (_lockImgs[i] == null) continue;
            _lockImgs[i].gameObject.SetActive(!IsSkinUnlocked(i));
        }
    }

    public void OnClickSlot(int slotIndex)
    {
        if (!IsSkinUnlocked(slotIndex))
        {
            ApplySelectedVisual(slotIndex, false);
            PendingPurchaseSkinIndex = slotIndex;

            int safeIdx = Mathf.Clamp(slotIndex, 0, SkinDisplayNames.Length - 1);
            int price = GetSkinPrice(slotIndex);
            int curGold = _getGold != null ? _getGold() : 0;
            _setConfirmTexts?.Invoke(
                SkinDisplayNames[safeIdx],
                $"{price:N0} G로 구매하시겠습니까?\n(보유: {curGold:N0} G)");

            PopupManager.Instance?.ShowPopup(EPopupType.StageConfirm);
            return;
        }

        SaveSelectedSkin(slotIndex);
        ApplySelectedVisual(slotIndex, true);
    }

    public void ConfirmPendingPurchase()
    {
        if (PendingPurchaseSkinIndex < 0) return;
        int targetSkinIndex = PendingPurchaseSkinIndex;
        PendingPurchaseSkinIndex = -1;
        TryPurchase(targetSkinIndex);
    }

    public void ApplySelectedVisual(int skinIndex, bool playJump)
    {
        EnsureJellyShowcase();
        if (_jellyShowcase != null)
        {
            _jellyShowcase.ShowSkin(skinIndex, playJump);
        }

        CachePreviewTexts();
        int safeIdx = Mathf.Clamp(skinIndex, 0, SkinDisplayNames.Length - 1);
        if (_previewNameTxt != null) _previewNameTxt.text = SkinDisplayNames[safeIdx];
        if (_previewDescTxt != null)
        {
            string desc = SkinDisplayDescs[safeIdx];
            if (!IsSkinUnlocked(skinIndex))
            {
                desc = $"{desc} ({GetSkinPrice(skinIndex):N0} G)";
            }
            _previewDescTxt.text = desc;
        }

        if (_slotBtns != null && (_slotNormalSprite != null || _slotSelectedSprite != null))
        {
            for (int i = 0; i < _slotBtns.Length; i++)
            {
                if (_slotBtns[i] == null) continue;
                if (_slotBtns[i].targetGraphic is not Image slotFrame) continue;
                Sprite targetSp = i == skinIndex ? _slotSelectedSprite : _slotNormalSprite;
                if (targetSp != null)
                {
                    slotFrame.sprite = targetSp;
                }
            }
        }
    }

    public int GetSavedSkinIndex()
    {
        return UIManager.Instance != null
            ? UIManager.Instance.SelectedSkinIndex
            : PlayerPrefs.GetInt("SelectedSkinIndex", 0);
    }

    private void TryPurchase(int slotIndex)
    {
        int price = GetSkinPrice(slotIndex);
        int curGold = _getGold != null ? _getGold() : 0;

        if (curGold < price)
        {
            ApplySelectedVisual(GetSavedSkinIndex(), false);
            _showNotice?.Invoke($"골드가 부족합니다!\n(필요: {price:N0} G / 보유: {curGold:N0} G)");
            return;
        }

        _setAndSaveGold?.Invoke(curGold - price);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SaveSkin(slotIndex, true);
        }

        SaveLoadData saveData = _getSaveData?.Invoke();
        if (saveData != null && saveData.ListSkinSaveData != null && slotIndex >= 0 && slotIndex < saveData.ListSkinSaveData.Count)
        {
            saveData.ListSkinSaveData[slotIndex].IsSkin = true;
        }

        RefreshSlots();
        SaveSelectedSkin(slotIndex);
        ApplySelectedVisual(slotIndex, true);

        int safeIdx = Mathf.Clamp(slotIndex, 0, SkinDisplayNames.Length - 1);
        _showNotice?.Invoke($"{SkinDisplayNames[safeIdx]} 스킨을\n구매했습니다!");
    }

    private static void SaveSelectedSkin(int skinIndex)
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.SaveSelectedSkin(skinIndex);
        }
        else
        {
            PlayerPrefs.SetInt("SelectedSkinIndex", skinIndex);
            PlayerPrefs.Save();
        }
    }

    private int GetSkinPrice(int slotIndex)
    {
        if (_skinPrices != null && slotIndex >= 0 && slotIndex < _skinPrices.Length && _skinPrices[slotIndex] > 0)
        {
            return _skinPrices[slotIndex];
        }

        return slotIndex <= 0 ? 0 : 100 * slotIndex;
    }

    private bool IsSkinUnlocked(int slotIndex)
    {
        if (slotIndex <= 0) return true;
        SaveLoadData saveData = _getSaveData?.Invoke();
        if (saveData != null && saveData.ListSkinSaveData != null && slotIndex < saveData.ListSkinSaveData.Count)
        {
            return saveData.ListSkinSaveData[slotIndex].IsSkin;
        }
        return false;
    }

    private void EnsureJellyShowcase()
    {
        if (_jellyShowcase == null)
        {
            _jellyShowcase = UnityEngine.Object.FindFirstObjectByType<LobbyJellyShowcase>();
        }
    }

    private void CachePreviewTexts()
    {
        if (_previewBG == null || (_previewNameTxt != null && _previewDescTxt != null)) return;

        Text[] texts = _previewBG.GetComponentsInChildren<Text>(true);
        foreach (Text t in texts)
        {
            if (t.name != "CJ_Text") continue;
            if (t.fontSize >= 60 && _previewNameTxt == null)
                _previewNameTxt = t;
            else if (_previewDescTxt == null)
                _previewDescTxt = t;
        }
    }
}
