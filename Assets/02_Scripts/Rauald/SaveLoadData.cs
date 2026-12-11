using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

/// <summary> 스테이지 저장 </summary>
[System.Serializable]
public class StageSaveData
{
    // 스테이지 번호
    public int StageIndex;
    // 스테이지 클리어 여부
    public bool IsClear;
    // 최고 점수
    public int Score;
    // 별 개수
    public int StarCnt;

    public StageSaveData (int stageIndex, bool isClear, int score, int starCnt)
    {
        StageIndex = stageIndex;
        IsClear = isClear;
        Score = score;
        StarCnt = starCnt;
    }
}

/// <summary> 스킨 저장 </summary>
[System.Serializable]
public class SkinSaveData
{
    // 스킨 번호
    public int SkinIndex;
    // 스킨 여부
    public bool IsSkin;

    public SkinSaveData (int skinIndex, bool isSkin)
    {
        SkinIndex = skinIndex;
        IsSkin = isSkin;
    }
}

/// <summary> 미션 저장 </summary>
[System.Serializable]
public class MissionSaveData
{
    // 미션 번호
    public int MissionIndex;
    // 미션 csv 번호
    public int MissionDataIndex;
    // 미션 클리어 여부
    public bool IsClear;
    // 미션 현재 진행도
    public int CurProgress;

    public MissionSaveData (int missionIndex, int missionDataIndex, bool isClear, int curProgress)
    {
        MissionIndex = missionIndex;
        MissionDataIndex = missionDataIndex;
        IsClear = isClear;
        CurProgress = curProgress;
    }
}

/// <summary> 아이템 저장 </summary>
[System.Serializable]
public class ItemSaveData
{
    // 좌표 X
    public float PosX;
    // 좌표 Y
    public float PosY;
    // 좌표 Z
    public float PosZ;
    // 아이템 종류 (int 값으로 저장)
    public int type;
}

/// <summary> 세이브 로드 데이터 </summary>
[System.Serializable]
public class SaveLoadData
{
    // 골드
    public int Gold;
    // 스테이지
    public List<StageSaveData> ListStageSaveData = new()
    {
        new StageSaveData(1, false, 0, 0),
        new StageSaveData(2, false, 0, 0),
        new StageSaveData(3, false, 0, 0),
        new StageSaveData(4, false, 0, 0),
        new StageSaveData(5, false, 0, 0),
        new StageSaveData(6, false, 0, 0),
        new StageSaveData(7, false, 0, 0),
        new StageSaveData(8, false, 0, 0),
        new StageSaveData(9, false, 0, 0),
        new StageSaveData(10, false, 0, 0),
        new StageSaveData(11, false, 0, 0),
        new StageSaveData(12, false, 0, 0),
        new StageSaveData(13, false, 0, 0),
        new StageSaveData(14, false, 0, 0),
        new StageSaveData(15, false, 0, 0),
        new StageSaveData(16, false, 0, 0),
        new StageSaveData(17, false, 0, 0),
        new StageSaveData(18, false, 0, 0),
        new StageSaveData(19, false, 0, 0),
        new StageSaveData(20, false, 0, 0),
        new StageSaveData(21, false, 0, 0),
        new StageSaveData(22, false, 0, 0),
        new StageSaveData(23, false, 0, 0),
        new StageSaveData(24, false, 0, 0)
    };
    // 스킨
    public List<SkinSaveData> ListSkinSaveData = new()
    {
        new SkinSaveData(1, true),
        new SkinSaveData(2, false),
        new SkinSaveData(3, false),
        new SkinSaveData(4, false),
        new SkinSaveData(5, false),
        new SkinSaveData(6, false),
        new SkinSaveData(7, false),
        new SkinSaveData(8, false),
        new SkinSaveData(9, false),
        new SkinSaveData(10, false),
        new SkinSaveData(11, false),
        new SkinSaveData(12, false),
        new SkinSaveData(13, false),
        new SkinSaveData(14, false),
        new SkinSaveData(15, false),
        new SkinSaveData(16, false),
        new SkinSaveData(17, false),
        new SkinSaveData(18, false),
        new SkinSaveData(19, false),
        new SkinSaveData(20, false),
        new SkinSaveData(21, false),
        new SkinSaveData(22, false),
        new SkinSaveData(23, false),
        new SkinSaveData(24, false),
        new SkinSaveData(25, false),
        new SkinSaveData(26, false),
        new SkinSaveData(27, false),
        new SkinSaveData(28, false),
        new SkinSaveData(29, false)
    };
    // 미션
    public List<MissionSaveData> ListMissionSaveData = new()
    {
        new MissionSaveData(1, 0, false, 0),
        new MissionSaveData(2, 0, false, 0),
        new MissionSaveData(3, 0, false, 0)
    };

    // 강제 종료시 저장 파일
    public bool IsForceSave;
    // 맵 번호
    public int MapIndex;
    // 플레이어 x 좌표
    public float PosX;
    // 플레이어 y 좌표
    public float PosY;
    // 플레이어 z 좌표
    public float PosZ;

    // 플레이어 x 각도
    public float RotX;
    // 플레이어 y 각도
    public float RotY;
    // 플레이어 z 각도
    public float RotZ;
    // 보조 젤리 개수
    public int jellieCnt;
    // 현재 점수
    public int score;
    // 아이템
    public List<ItemSaveData> ListItemSaveData = new();

}