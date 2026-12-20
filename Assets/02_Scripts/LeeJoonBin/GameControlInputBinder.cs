using UnityEngine;
using UnityEngine.UI;

/// <summary> 인게임 조작법 UI 그룹 전환 및 설정 팝업 내 조작법 선택 시각화를 전담하는 바인더 </summary>
public sealed class GameControlInputBinder
{
    private static readonly Color UnselectedColor = new Color(0.92f, 0.90f, 0.98f, 0.96f);
    private static readonly Vector3 SelectedScale = new Vector3(1.03f, 1.03f, 1f);
    private static readonly Vector3 UnselectedScale = new Vector3(0.96f, 0.96f, 1f);

    private readonly GameObject _type1Group;
    private readonly GameObject _type2Group;
    private readonly GameObject _type3Group;
    private readonly Button[] _settingControlBtns;
    private readonly Sprite _selectedSprite;
    private readonly Sprite _normalSprite;

    public GameControlInputBinder(
        GameObject type1Group,
        GameObject type2Group,
        GameObject type3Group,
        Button[] settingControlBtns,
        Sprite selectedSprite,
        Sprite normalSprite)
    {
        _type1Group = type1Group;
        _type2Group = type2Group;
        _type3Group = type3Group;
        _settingControlBtns = settingControlBtns;
        _selectedSprite = selectedSprite;
        _normalSprite = normalSprite;
    }

    public void ApplyControlType(EControlType controlType, RotateAction rotateAction)
    {
        if (_type1Group != null) _type1Group.SetActive(controlType == EControlType.TouchThreeSplit);
        if (_type2Group != null) _type2Group.SetActive(controlType == EControlType.BottomButton);
        if (_type3Group != null) _type3Group.SetActive(controlType == EControlType.Swipe);

        if (rotateAction != null)
        {
            rotateAction.enabled = true;
            rotateAction.SetSwipeInputEnabled(controlType == EControlType.Swipe);
        }

        RefreshSettingVisuals(controlType);
    }

    public void RefreshSettingVisuals(EControlType controlType)
    {
        if (_settingControlBtns == null)
        {
            return;
        }

        int activeIdx = (int)controlType;
        for (int i = 0; i < _settingControlBtns.Length; i++)
        {
            Button btn = _settingControlBtns[i];
            if (btn == null)
            {
                continue;
            }

            Image img = btn.targetGraphic as Image ?? btn.GetComponent<Image>();
            if (img == null)
            {
                continue;
            }

            bool isSelected = i == activeIdx;
            Sprite sp = isSelected ? _selectedSprite : _normalSprite;
            if (sp != null)
            {
                img.sprite = sp;
            }

            img.color = isSelected ? Color.white : UnselectedColor;
            btn.transform.localScale = isSelected ? SelectedScale : UnselectedScale;
        }
    }
}
