using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary> 로비 미션 팝업 데이터 바인딩, 진행 게이지 갱신 및 보상 수령을 전담하는 섹션 </summary>
public sealed class LobbyMissionSection
{
    private const string MISSION_CLAIMED_KEY_PREFIX = "MissionClaimed_";

    private static readonly Color ClaimableColor = new Color(1f, 0.88f, 0.35f, 1f);
    private static readonly Color ClaimedColor = new Color(0.75f, 0.75f, 0.78f, 1f);

    private readonly Image[] _slotBGs;
    private Image[] _progressFills;
    private readonly Text[] _detailTxts;
    private readonly Text[] _progressTxts;
    private readonly Text[] _rewardGoldTxts;
    private readonly Button[] _claimBtns;

    private readonly Func<int> _getGold;
    private readonly Action<int> _setAndSaveGold;
    private readonly Action<string> _showNotice;

    private readonly List<MissionData> _displayedMissions = new List<MissionData>();
    private readonly Dictionary<int, MissionProgress> _progressById = new Dictionary<int, MissionProgress>();
    private readonly List<MissionData> _activeMissions = new List<MissionData>();

    public LobbyMissionSection(
        Image[] slotBGs,
        Image[] progressFills,
        Text[] detailTxts,
        Text[] progressTxts,
        Text[] rewardGoldTxts,
        Button[] claimBtns,
        Func<int> getGold,
        Action<int> setAndSaveGold,
        Action<string> showNotice)
    {
        _slotBGs = slotBGs;
        _progressFills = progressFills;
        _detailTxts = detailTxts;
        _progressTxts = progressTxts;
        _rewardGoldTxts = rewardGoldTxts;
        _claimBtns = claimBtns;
        _getGold = getGold;
        _setAndSaveGold = setAndSaveGold;
        _showNotice = showNotice;
    }

    public void Refresh()
    {
        CacheProgressFills();

        if (_progressFills != null)
        {
            for (int i = 0; i < _progressFills.Length; i++)
            {
                Image fill = _progressFills[i];
                if (fill == null) continue;
                fill.type = Image.Type.Filled;
                fill.fillMethod = Image.FillMethod.Horizontal;
                fill.fillOrigin = (int)Image.OriginHorizontal.Left;
                fill.fillAmount = 0f;
            }
        }

        if (MissionManager.Instance == null)
        {
            return;
        }

        _progressById.Clear();
        foreach (MissionProgress progress in MissionManager.Instance.GetMissionProgress())
        {
            if (progress != null)
            {
                _progressById[progress.MissionId] = progress;
            }
        }

        _activeMissions.Clear();
        foreach (MissionData data in MissionManager.Instance.GetDailyMissionList())
        {
            if (data != null) _activeMissions.Add(data);
        }

        if (_activeMissions.Count == 0)
        {
            foreach (MissionData data in MissionManager.Instance.GetMissionDataList())
            {
                if (data != null) _activeMissions.Add(data);
            }
        }

        int slotLimit = _detailTxts != null ? _detailTxts.Length : _activeMissions.Count;
        int count = Mathf.Min(_activeMissions.Count, slotLimit);
        _displayedMissions.Clear();

        for (int index = 0; index < count; index++)
        {
            MissionData data = _activeMissions[index];
            _displayedMissions.Add(data);
            _progressById.TryGetValue(data.Id, out MissionProgress progress);

            bool isClear = progress != null && progress.IsClear;
            bool isClaimed = isClear && IsClaimed(data.Id);
            bool canClaim = isClear && !isClaimed;
            int curProgress = progress != null ? progress.CurProgress : 0;
            int targetValue = Mathf.Max(1, data.TargetValue);
            float fillRatio = isClear ? 1f : Mathf.Clamp01((float)curProgress / targetValue);
            int rewardGold = GetRewardGold(data);

            if (_detailTxts != null && index < _detailTxts.Length && _detailTxts[index] != null)
            {
                _detailTxts[index].text = MissionManager.Instance.GetMissionDetail(data.Id);
            }

            if (_rewardGoldTxts != null && index < _rewardGoldTxts.Length && _rewardGoldTxts[index] != null)
            {
                if (isClaimed)
                    _rewardGoldTxts[index].text = "완료";
                else if (canClaim)
                    _rewardGoldTxts[index].text = $"받기\n{rewardGold:N0}G";
                else
                    _rewardGoldTxts[index].text = $"{rewardGold:N0} G";
            }

            if (_claimBtns != null && index < _claimBtns.Length && _claimBtns[index] != null)
            {
                _claimBtns[index].interactable = canClaim;
                if (_claimBtns[index].targetGraphic is Image btnImg)
                {
                    btnImg.color = canClaim ? ClaimableColor : (isClaimed ? ClaimedColor : Color.white);
                }
            }

            if (_progressTxts != null && index < _progressTxts.Length && _progressTxts[index] != null)
            {
                _progressTxts[index].text = isClear ? "완료!" : $"{Mathf.Min(curProgress, targetValue)}/{targetValue}";
            }

            if (_progressFills != null && index < _progressFills.Length && _progressFills[index] != null)
            {
                _progressFills[index].fillAmount = fillRatio;
            }
        }
    }

    public void ClaimSlot(int slotIndex)
    {
        if (MissionManager.Instance == null || slotIndex < 0 || slotIndex >= _displayedMissions.Count)
        {
            return;
        }

        MissionData data = _displayedMissions[slotIndex];
        if (data == null || IsClaimed(data.Id))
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

        int rewardGold = GetRewardGold(data);
        _setAndSaveGold?.Invoke((_getGold != null ? _getGold() : 0) + rewardGold);
        MarkClaimed(data.Id);
        Refresh();
        _showNotice?.Invoke($"미션 보상 {rewardGold:N0} G를\n획득했습니다!");
    }

    private void CacheProgressFills()
    {
        int slotCount = _slotBGs != null ? _slotBGs.Length : 0;
        if (slotCount == 0) return;

        if (_progressFills == null || _progressFills.Length != slotCount)
        {
            Image[] resized = new Image[slotCount];
            if (_progressFills != null)
            {
                int copyLen = Mathf.Min(_progressFills.Length, slotCount);
                for (int i = 0; i < copyLen; i++) resized[i] = _progressFills[i];
            }
            _progressFills = resized;
        }

        for (int i = 0; i < slotCount; i++)
        {
            if (_progressFills[i] != null || _slotBGs[i] == null) continue;
            Transform fillTr = _slotBGs[i].transform.Find("CJ_ProgressBar/Fill");
            if (fillTr != null)
            {
                _progressFills[i] = fillTr.GetComponent<Image>();
            }
        }
    }

    private static int GetRewardGold(MissionData data) => data != null ? Mathf.Max(0, data.Reward) : 0;
    private static bool IsClaimed(int missionId) => PlayerPrefs.GetInt(MISSION_CLAIMED_KEY_PREFIX + missionId, 0) == 1;

    private static void MarkClaimed(int missionId)
    {
        PlayerPrefs.SetInt(MISSION_CLAIMED_KEY_PREFIX + missionId, 1);
        PlayerPrefs.Save();
    }
}
