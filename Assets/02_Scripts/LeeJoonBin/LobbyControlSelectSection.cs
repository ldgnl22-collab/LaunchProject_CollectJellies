using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary> 로비 조작법 선택 창 및 설정 팝업의 조작법 표시를 전담하는 섹션 </summary>
public sealed class LobbyControlSelectSection
{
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

    private static readonly Color UnselectedTabColor = new Color(0.92f, 0.90f, 0.98f, 0.96f);
    private static readonly Vector3 SelectedTabScale = new Vector3(1.03f, 1.03f, 1f);
    private static readonly Vector3 UnselectedTabScale = new Vector3(0.96f, 0.96f, 1f);

    private readonly Button[] _controlBtns;
    private readonly Image _previewImg;
    private readonly Image _previewDiagramImg;
    private readonly Sprite[] _previewSprites;
    private readonly Sprite _tabSelectedSprite;
    private readonly Sprite _tabNormalSprite;
    private readonly Text _descTxt;
    private readonly Text _settingCurControlTxt;
    private readonly Action<string> _showNotice;

    public EControlType PendingControlType { get; private set; } = EControlType.TouchThreeSplit;

    public LobbyControlSelectSection(
        Button[] controlBtns,
        Image previewImg,
        Image previewDiagramImg,
        Sprite[] previewSprites,
        Sprite tabSelectedSprite,
        Sprite tabNormalSprite,
        Text descTxt,
        Text settingCurControlTxt,
        Action<string> showNotice)
    {
        _controlBtns = controlBtns;
        _previewImg = previewImg;
        _previewDiagramImg = previewDiagramImg;
        _previewSprites = previewSprites;
        _tabSelectedSprite = tabSelectedSprite;
        _tabNormalSprite = tabNormalSprite;
        _descTxt = descTxt;
        _settingCurControlTxt = settingCurControlTxt;
        _showNotice = showNotice;
    }

    public void SyncFromSaved()
    {
        if (UIManager.Instance != null)
        {
            PendingControlType = UIManager.Instance.ECurControlType;
        }
        RefreshVisuals(PendingControlType);
        RefreshSettingControlText(PendingControlType);
    }

    public void SelectOption(EControlType controlType)
    {
        PendingControlType = controlType;
        RefreshVisuals(controlType);
    }

    public void Confirm()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.SaveControlType(PendingControlType);
        }

        RefreshSettingControlText(PendingControlType);
        WindowManager.Instance?.ShowWindow(EWindowType.Lobby);
        _showNotice?.Invoke("조작 방식이 설정되었습니다!");
    }

    public void RefreshVisuals(EControlType controlType)
    {
        int idx = (int)controlType;

        if (_controlBtns != null)
        {
            for (int i = 0; i < _controlBtns.Length; i++)
            {
                if (_controlBtns[i] == null) continue;
                Image pillImg = _controlBtns[i].targetGraphic as Image;
                if (pillImg == null || pillImg.gameObject == _controlBtns[i].gameObject) continue;

                bool isSelected = i == idx;
                Sprite targetSprite = isSelected ? _tabSelectedSprite : _tabNormalSprite;
                if (targetSprite != null) pillImg.sprite = targetSprite;
                pillImg.color = isSelected ? Color.white : UnselectedTabColor;
                pillImg.transform.localScale = isSelected ? SelectedTabScale : UnselectedTabScale;
            }
        }

        Image previewTarget = _previewDiagramImg != null ? _previewDiagramImg : _previewImg;
        if (previewTarget != null && _previewSprites != null && idx >= 0 && idx < _previewSprites.Length && _previewSprites[idx] != null)
        {
            previewTarget.sprite = _previewSprites[idx];
        }

        if (_descTxt != null && idx >= 0 && idx < ControlGuideDescs.Length)
        {
            _descTxt.text = ControlGuideDescs[idx];
        }
    }

    public void RefreshSettingControlText(EControlType controlType)
    {
        if (_settingCurControlTxt == null) return;
        int idx = Mathf.Clamp((int)controlType, 0, ControlModeNames.Length - 1);
        _settingCurControlTxt.text = $"현재: {ControlModeNames[idx]}";
    }
}
