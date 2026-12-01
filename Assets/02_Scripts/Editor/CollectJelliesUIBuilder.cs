using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

/// <summary>
/// CollectJellies UI 부품 시트(캔버스에 올린 UI 키트)를 프리팹으로 만들고,
/// Lobby 씬 Canvas 를 시안 9장 디자인 그대로 프리팹 조합으로 꾸미는 에디터 툴.
///
/// 메뉴
///  Tools > CollectJellies UI > 0. Render Jelly Icons : Jelly 프리팹을 정면 이미지로 저장 (Assets/04_Arts/00_Image/ChouChou1008/JellyIcon)
///  Tools > CollectJellies UI > 1. Build Prefabs   : 스프라이트 설정 + 젤리 아이콘 + 프리팹 생성 (Assets/03_Prefabs/ChouChou1008/CollectJelliesUI)
///  Tools > CollectJellies UI > 2. Apply To Lobby  : 프리팹을 01_Lobby Canvas 에 배치 (Ctrl+Z 로 되돌리기 가능)
///
/// 규칙
///  - 기존 오브젝트 이름 / 계층 / 스크립트 참조는 유지. 기존 Image 는 투명하게 두고, 그 안에 프리팹 인스턴스(CJ_*)를 넣어 모양을 낸다.
///  - 버튼은 프리팹 이미지가 Button 의 targetGraphic 이 되어 눌림 색이 보인다.
///  - 코드가 값을 넣는 Text(골드, 미션)와 게이지/슬라이더 채움은 그대로 살아 있다.
///  - 다시 실행하면 CJ_* 자식을 지우고 새로 만든다.
/// </summary>
public static class CollectJelliesUIBuilder
{
    private const string SPR = "Assets/04_Arts/00_Image/CollectJelliesUI/";
    private const string PREF = "Assets/03_Prefabs/ChouChou1008/CollectJelliesUI/";
    private const string FONT = "Assets/04_Arts/Fonts/Jua-Regular.ttf";
    private const string TMP_FONT = "Assets/04_Arts/Fonts/Jua-Regular SDF.asset";
    private const string JELLY_PREF = "Assets/03_Prefabs/ChouChou1008/Jelly/";
    private const string JELLY_ICON = "Assets/04_Arts/00_Image/ChouChou1008/JellyIcon/";
    private const int JELLY_ICON_SIZE = 512;
    private const string CJ = "CJ_";

    private static readonly Color Ink = new Color32(0x2E, 0x26, 0x6B, 0xFF);
    private static readonly Color Outline = new Color32(0x4B, 0x3A, 0x8C, 0xFF);

    // 9-slice 테두리 (L, B, R, T) px
    private static readonly Dictionary<string, Vector4> Borders = new Dictionary<string, Vector4>
    {
        { "Btn_Yellow", new Vector4(45, 0, 45, 0) },
        { "Btn_Lavender", new Vector4(40, 0, 40, 0) },
        { "Btn_Yellow_Start", new Vector4(45, 0, 95, 0) },
        { "Btn_Purple_Sparkle", new Vector4(45, 0, 95, 0) },
        { "Plaque_Ornate", new Vector4(75, 0, 75, 0) },
        { "Plaque_Simple", new Vector4(60, 0, 60, 0) },
        { "Chip_Currency", new Vector4(80, 0, 40, 0) },
        { "Bar_Light", new Vector4(22, 0, 22, 0) },
        { "Gauge_Track", new Vector4(24, 0, 24, 0) },
        { "Gauge_Fill", new Vector4(12, 0, 4, 0) },
        { "Slider_Track", new Vector4(16, 0, 16, 0) },
        { "Slider_Fill", new Vector4(10, 0, 2, 0) },
        { "Panel_Cream", new Vector4(40, 40, 40, 40) },
        { "Frame_Card", new Vector4(70, 45, 70, 45) },
    };

    private static readonly string[] SkinNames = { "Blue", "Yellow", "Mint", "Pink", "Purple", "Gray", "Gold", "Starry", "Ice" };

    // 스킨 이름 → Jelly 프리팹 (Assets/03_Prefabs/ChouChou1008/Jelly). 같은 색 프리팹이 없는 스킨은 가장 비슷한 것으로 연결.
    private static readonly Dictionary<string, string> SkinJelly = new Dictionary<string, string>
    {
        { "Blue", "Slime_Blue" },
        { "Yellow", "Slime_Yellow" },
        { "Mint", "Slime_Mint" },
        { "Pink", "Slime_Pink" },
        { "Purple", "Slime_Purple" },
        { "Gray", "Slime_Gray" },
        { "Gold", "Slime_Gold" },
        { "Starry", "Jelly_Galaxy" },
        { "Ice", "Slime_Sky" },
    };

    private static Font _font;
    private static float _sx, _sy, _k;
    private const float INSET = 10f;      // 시안 이미지 바깥 테두리
    private const float POPUP_W = 900f;   // 팝업 패널 폭

    // ════════════════════════════════════════════════════════
    //  1. 프리팹 생성
    // ════════════════════════════════════════════════════════
    [MenuItem("Tools/CollectJellies UI/1. Build Prefabs")]
    public static void BuildPrefabs()
    {
        ConfigureSprites();
        RenderJellyIcons();
        _font = AssetDatabase.LoadAssetAtPath<Font>(FONT);
        if (!AssetDatabase.IsValidFolder(PREF.TrimEnd('/')))
        {
            Directory.CreateDirectory(PREF);
            AssetDatabase.Refresh();
        }

        // 버튼 (모양 + 라벨)
        SavePrefab("CJ_Button_Yellow", Sliced("Btn_Yellow", new Vector2(560, 180)), "Label", Ink, false, 64, Vector4.zero);
        SavePrefab("CJ_Button_Lavender", Sliced("Btn_Lavender", new Vector2(460, 150)), "Label", Ink, false, 56, Vector4.zero);
        SavePrefab("CJ_Button_Purple", Sliced("Btn_Purple_Sparkle", new Vector2(720, 190)), "Label", Color.white, true, 66, new Vector4(0, 0, 90, 0));
        SavePrefab("CJ_Button_YellowStart", Sliced("Btn_Yellow_Start", new Vector2(780, 230)), "Label", Ink, false, 80, new Vector4(0, 0, 110, 0));
        foreach (string c in new[] { "Back", "Forward", "Gear", "Close", "Music", "Speaker" })
        {
            SavePrefab("CJ_Button_Circle_" + c, Simple("Btn_Circle_" + c, new Vector2(160, 160)));
        }
        SavePrefab("CJ_Button_Play", Simple("Btn_Yellow_Play", new Vector2(340, 200)));
        SavePrefab("CJ_Toggle_On", Simple("Toggle_On", new Vector2(300, 140)));

        // 판 / 프레임
        SavePrefab("CJ_TitlePlaque", Sliced("Plaque_Ornate", new Vector2(760, 170)), "Label", Color.white, true, 70, Vector4.zero);
        SavePrefab("CJ_Plaque_Simple", Sliced("Plaque_Simple", new Vector2(700, 160)), "Label", Color.white, true, 64, Vector4.zero);
        {
            GameObject sky = Simple("Sky_Gradient", new Vector2(1080, 1920));
            sky.GetComponent<Image>().preserveAspect = false;
            GameObject frame = Child(sky, "Frame", "Frame_Sky", Image.Type.Simple);
            frame.GetComponent<Image>().preserveAspect = false;
            Stretch(frame.transform);
            SavePrefab("CJ_SkyFrame", sky);
        }
        {
            GameObject card = Sliced("Frame_Card", new Vector2(960, 1000));
            GameObject orn = Child(card, "Ornament", "Ornament_Top", Image.Type.Simple);
            RectTransform ort = (RectTransform)orn.transform;
            ort.anchorMin = ort.anchorMax = new Vector2(0.5f, 1f);
            ort.pivot = new Vector2(0.5f, 1f);
            ort.anchoredPosition = Vector2.zero;
            ort.sizeDelta = new Vector2(143, 32) * 2.6f;
            SavePrefab("CJ_CardPanel", card);
        }
        SavePrefab("CJ_CreamPanel", Sliced("Panel_Cream", new Vector2(980, 600)));
        SavePrefab("CJ_TipPanel", Simple("Panel_Tip", new Vector2(860, 340), false), "Label", Ink, false, 46, new Vector4(40, 30, 40, 110));
        SavePrefab("CJ_CurrencyChip", Sliced("Chip_Currency", new Vector2(390, 130)));

        // 로비 카드
        SavePrefab("CJ_LobbyCard_Skin", Simple("Card_Skin", new Vector2(290, 400), false), "Label", Color.white, true, 52, new Vector4(0, 40, 0, 300));
        SavePrefab("CJ_LobbyCard_Stage", Simple("Card_Stage", new Vector2(400, 480), false), "Label", Ink, false, 56, new Vector4(0, 70, 0, 250));
        SavePrefab("CJ_LobbyCard_Mission", Simple("Card_Mission", new Vector2(290, 400), false), "Label", Color.white, true, 52, new Vector4(0, 40, 0, 300));

        // 스킨 슬롯 (슬롯 + 슬라임 + 이름)
        foreach (bool selected in new[] { false, true })
        {
            GameObject slot = Simple(selected ? "Slot_Selected" : "Slot", new Vector2(300, 300), false);
            GameObject icon = Child(slot, "Icon", "Slime", Image.Type.Simple);
            RectTransform irt = (RectTransform)icon.transform;
            irt.anchorMin = new Vector2(0.14f, 0.3f);
            irt.anchorMax = new Vector2(0.86f, 0.9f);
            irt.offsetMin = irt.offsetMax = Vector2.zero;
            GameObject name = Label(slot, "Name", "Blue", Color.white, true, 46);
            RectTransform nrt = (RectTransform)name.transform;
            nrt.anchorMin = new Vector2(0, 0.04f);
            nrt.anchorMax = new Vector2(1, 0.3f);
            nrt.offsetMin = nrt.offsetMax = Vector2.zero;
            SavePrefab(selected ? "CJ_SkinSlot_Selected" : "CJ_SkinSlot", slot);
        }

        // 게이지 / 슬라이더 / 진행바
        SavePrefab("CJ_GaugeTrack", Sliced("Gauge_Track", new Vector2(900, 110)));
        SavePrefab("CJ_SliderTrack", Sliced("Slider_Track", new Vector2(700, 76)));
        {
            GameObject bar = Sliced("Bar_Light", new Vector2(500, 56));
            GameObject fill = Child(bar, "Fill", "Slider_Fill", Image.Type.Filled);
            Image fi = fill.GetComponent<Image>();
            fi.fillMethod = Image.FillMethod.Horizontal;
            fi.fillAmount = 0.4f;
            RectTransform frt = (RectTransform)fill.transform;
            frt.anchorMin = new Vector2(0, 0.18f);
            frt.anchorMax = new Vector2(1, 0.82f);
            frt.offsetMin = new Vector2(10, 0);
            frt.offsetMax = new Vector2(-10, 0);
            SavePrefab("CJ_ProgressBar", bar);
        }

        // 장식
        SavePrefab("CJ_Logo", Simple("Logo", new Vector2(700, 395)));
        SavePrefab("CJ_Slime", Simple("Slime", new Vector2(260, 196)));
        SavePrefab("CJ_Slime_Front", Simple("Slime_Front", new Vector2(260, 187)));
        SavePrefab("CJ_CastleIsland", Simple("Castle_Island", new Vector2(520, 377)));
        SavePrefab("CJ_Cube_Yellow", Simple("Cube_Yellow", new Vector2(180, 189)));
        SavePrefab("CJ_Cube_Pink", Simple("Cube_Pink", new Vector2(190, 187)));
        SavePrefab("CJ_CubeStairs", Simple("Cube_Stairs", new Vector2(640, 489)));
        SavePrefab("CJ_Crystal", Simple("Crystal", new Vector2(100, 107)));
        SavePrefab("CJ_Star_Gold", Simple("Star_Gold", new Vector2(160, 145)));
        SavePrefab("CJ_Star_Empty", Simple("Star_Empty", new Vector2(160, 148)));
        SavePrefab("CJ_Badge_Alert", Simple("Badge_Alert", new Vector2(110, 114)));
        SavePrefab("CJ_Icon_Lock", Simple("Icon_Lock", new Vector2(110, 110)));

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[CollectJelliesUI] 프리팹 생성 완료: " + PREF);
    }

    // ════════════════════════════════════════════════════════
    //  2. 로비 적용
    // ════════════════════════════════════════════════════════
    [MenuItem("Tools/CollectJellies UI/2. Apply To Lobby")]
    public static void ApplyToLobby()
    {
        GameObject canvasGO = GameObject.Find("Canvas");
        if (canvasGO == null || canvasGO.transform.Find("LobbyWindow") == null)
        {
            EditorUtility.DisplayDialog("CollectJellies UI", "01_Lobby 씬의 Canvas 를 찾지 못했어요.\n01_Lobby 씬을 열고 다시 실행해 주세요.", "확인");
            return;
        }
        BuildPrefabs();

        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Apply CollectJellies UI");
        Undo.RegisterFullObjectHierarchyUndo(canvasGO, "Apply CollectJellies UI");

        Transform canvas = canvasGO.transform;
        foreach (Transform t in canvas.GetComponentsInChildren<Transform>(true))
        {
            if (t != null && (t.name.StartsWith(CJ) || t.name.StartsWith("JS_"))) Undo.DestroyObjectImmediate(t.gameObject);
        }

        ControlSelect(Find(canvas, "ControlSelectWindow"));
        Lobby(Find(canvas, "LobbyWindow"));
        Skin(Find(canvas, "SkinWindow"));
        Stage(Find(canvas, "StageWindow"));
        Loading(Find(canvas, "LoadingWindow"));
        Setting(Find(canvas, "SettingPopup"));
        Mission(Find(canvas, "MissionPopup"));
        Confirm(Find(canvas, "StageConfirmPopup"));
        Notice(Find(canvas, "NoticePopup"));

        Undo.CollapseUndoOperations(group);
        EditorSceneManager.MarkSceneDirty(canvasGO.scene);
        Debug.Log("[CollectJelliesUI] 로비 적용 완료. 되돌리려면 Ctrl+Z.");
    }

    // ── ControlSelectWindow (시안 488 x 830) ───────────────
    private static void ControlSelect(Transform w)
    {
        if (w == null) return;
        Win(488, 830);
        ClearImages(w);
        Transform bg = WindowBG(Find(w, "ControlSelectBG"));

        Use(Find(w, "ControlTitleImg"), "CJ_TitlePlaque", 80, 55, 410, 128, "조작 방식 선택", 66);
        TextW(bg, "원하는 조작 방식을 선택하세요!", 46, Color.white, true, 60, 145, 430, 180);

        // 시안 순서: 스와이프 / 화면 3분할 / 버튼 조작  (Control1=3분할, Control2=버튼, Control3=스와이프 기능은 그대로)
        Use(Find(w, "Control3Btn"), "CJ_Button_Yellow", 30, 212, 160, 270, "스와이프", 46);
        Use(Find(w, "Control1Btn"), "CJ_Button_Lavender", 175, 212, 315, 270, "화면 3분할", 46);
        Use(Find(w, "Control2Btn"), "CJ_Button_Lavender", 322, 212, 462, 270, "버튼 조작", 46);

        Transform preview = Find(w, "ControlPreviewImg");
        Transform card = Use(preview, "CJ_CardPanel", 38, 300, 452, 700, null, 0);
        if (card != null)
        {
            // 레인 3줄 + 화살표 + 슬라임 + 설명 (카드 기준 시안 좌표)
            Lane(card, new Color(0.86f, 0.82f, 1f), 110 - 38, 320 - 300, 200 - 38, 605 - 300);
            Lane(card, new Color(1f, 0.88f, 0.74f), 205 - 38, 320 - 300, 280 - 38, 605 - 300);
            Lane(card, new Color(0.86f, 0.82f, 1f), 285 - 38, 320 - 300, 378 - 38, 605 - 300);
            TextLocalW(card, "←", 110, Color.white, true, 120 - 38, 420 - 300, 190 - 38, 500 - 300);
            TextLocalW(card, "→", 110, Color.white, true, 295 - 38, 420 - 300, 368 - 38, 500 - 300);
            DecoLocalW(card, "CJ_Slime_Front", 190 - 38, 505 - 300, 290 - 38, 585 - 300);
            TextLocalW(card, "좌우로 스와이프하여\n방향을 전환하고, 탭으로 점프하세요!", 42, Color.white, true, 50 - 38, 612 - 300, 440 - 38, 690 - 300);
        }

        Use(Find(w, "ConfirmBtn"), "CJ_Button_Purple", 88, 715, 400, 795, "선택 완료", 66);
    }

    private static void Lane(Transform card, Color tint, float x0, float y0, float x1, float y1)
    {
        Transform t = DecoLocalW(card, "CJ_CreamPanel", x0, y0, x1, y1);
        if (t == null) return;
        Image img = t.GetComponent<Image>();
        img.color = tint;
        FitSliced(img);
    }

    // ── LobbyWindow (시안 462 x 830) ──────────────────────
    private static void Lobby(Transform w)
    {
        if (w == null) return;
        Win(462, 830);
        ClearImages(w);
        Transform bg = WindowBG(Find(w, "LobbyBG"));

        DecoW(bg, "CJ_CastleIsland", 5, 268, 120, 395);
        DecoW(bg, "CJ_CastleIsland", 292, 242, 462, 402);
        Transform stairsL = DecoW(bg, "CJ_CubeStairs", -20, 420, 250, 640);
        if (stairsL != null) stairsL.localScale = new Vector3(-1, 1, 1);
        DecoW(bg, "CJ_CubeStairs", 160, 325, 470, 560);
        DecoW(bg, "CJ_Cube_Yellow", 62, 448, 138, 525);
        DecoW(bg, "CJ_Cube_Pink", 135, 410, 215, 492);
        DecoW(bg, "CJ_Slime", 176, 326, 274, 420);
        DecoW(bg, "CJ_Logo", 92, 102, 378, 270);

        Transform gold = Find(w, "GoldBG");
        Use(gold, "CJ_CurrencyChip", 22, 40, 185, 95, null, 0);
        Transform goldTxt = Find(gold, "GoldTxt");
        if (goldTxt != null)
        {
            RectTransform rt = (RectTransform)goldTxt;
            Undo.RecordObject(rt, "rt");
            rt.anchorMin = new Vector2(0.36f, 0);
            rt.anchorMax = new Vector2(0.95f, 1);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            rt.SetAsLastSibling();
            StyleText(goldTxt, 50, Color.white, true, TextAnchor.MiddleCenter);
        }

        Use(Find(w, "LobbySettingBtn"), "CJ_Button_Circle_Gear", 362, 25, 448, 110, null, 0);
        Use(Find(w, "SkinBtn"), "CJ_LobbyCard_Skin", 22, 628, 142, 800, "스킨", 50);
        Use(Find(w, "StageBtn"), "CJ_LobbyCard_Stage", 148, 600, 318, 805, "스테이지\n시작", 56);
        Use(Find(w, "MissionBtn"), "CJ_LobbyCard_Mission", 325, 628, 445, 800, "미션", 50);
    }

    // ── SkinWindow (시안 468 x 830) ───────────────────────
    private static void Skin(Transform w)
    {
        if (w == null) return;
        Win(468, 830);
        ClearImages(w);
        Transform bg = WindowBG(Find(w, "SkinBG"));
        Use(Find(w, "SkinBackBtn"), "CJ_Button_Circle_Back", 22, 40, 90, 110, null, 0);
        Use(Find(w, "SkinTitleImg"), "CJ_TitlePlaque", 110, 42, 365, 108, "스킨", 70);
        SetActive(Find(w, "SkinSettingBtn"), false);   // 시안에 없음

        Transform previewBG = Find(w, "SkinPreviewBG");
        Use(previewBG, "CJ_CreamPanel", 20, 125, 448, 305, null, 0);
        Transform previewImg = Find(w, "SkinPreviewImg");
        if (previewImg != null)
        {
            // SkinPreviewBG(20,125) 기준 위치
            SetRectTL(previewImg, (45 - 20) * _sx, (140 - 125) * _sy, (215 - 45) * _sx, (290 - 140) * _sy);
            Transform slime = Inst("CJ_Slime", previewImg);
            Stretch(slime);
            SetJellyIcon(slime, SkinNames[0]);
        }
        TextW(bg, "Blue", 70, Ink, false, 235, 140, 445, 192, TextAnchor.MiddleLeft, previewBG);
        TextW(bg, "기본 슬라임", 48, Ink, false, 235, 186, 445, 226, TextAnchor.MiddleLeft, previewBG);

        // SkinPreviewBG 안에 새로 추가한 Button → 민트 버튼 모양 + Text(TMP) "적용 중"
        Transform appliedBtn = previewBG != null ? previewBG.Find("Button") : null;
        if (appliedBtn != null)
        {
            // SkinPreviewBG(20,125) 기준 위치
            SetRectTL(appliedBtn, (245 - 20) * _sx, (236 - 125) * _sy, (385 - 245) * _sx, (286 - 236) * _sy);
            Transform shape = Inst("CJ_Button_Lavender", appliedBtn);
            if (shape != null)
            {
                Stretch(shape);
                shape.SetAsFirstSibling();
                Image ai = shape.GetComponent<Image>();
                ai.color = new Color(0.55f, 0.96f, 0.84f);
                FitSliced(ai, appliedBtn);
                BindButton(appliedBtn, shape);
            }
            TMP_Text tmp = appliedBtn.GetComponentInChildren<TMP_Text>(true);
            if (tmp != null)
            {
                Undo.RecordObject(tmp, "tmp");
                tmp.text = "적용 중";
                TMP_FontAsset fa = LoadTmpFont();
                if (fa != null) tmp.font = fa;
                tmp.fontSize = 44;
                tmp.enableAutoSizing = false;
                tmp.color = Ink;
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.textWrappingMode = TextWrappingModes.NoWrap;
                tmp.raycastTarget = false;
                Stretch(tmp.transform);
                tmp.transform.SetAsLastSibling();
            }
        }

        // 슬롯 3 x 3 (시안 칸 위치와 같게)
        Transform scroll = Find(w, "SkinScroll");
        Place(scroll, 25, 332, 448, 742);
        Stretch(Find(scroll, "Viewport"));
        Transform content = Find(scroll, "Content");
        if (content == null) return;
        RectTransform crt = (RectTransform)content;
        Undo.RecordObject(crt, "rt");
        crt.anchorMin = new Vector2(0, 1);
        crt.anchorMax = new Vector2(1, 1);
        crt.pivot = new Vector2(0.5f, 1);
        crt.anchoredPosition = Vector2.zero;
        crt.sizeDelta = new Vector2(0, (742 - 332) * _sy);
        GridLayoutGroup grid = content.GetComponent<GridLayoutGroup>();
        if (grid != null)
        {
            Undo.RecordObject(grid, "grid");
            grid.padding = new RectOffset(0, 0, 0, 0);
            grid.cellSize = new Vector2(130 * _sx, 128 * _sy);
            grid.spacing = new Vector2(16.5f * _sx, 14 * _sy);
            grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
            grid.startAxis = GridLayoutGroup.Axis.Horizontal;
            grid.childAlignment = TextAnchor.UpperLeft;
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 3;
        }
        int n = 0;
        for (int i = 0; i < content.childCount; i++)
        {
            Transform slot = content.GetChild(i);
            if (!slot.name.StartsWith("SkinSlot")) continue;
            string skin = SkinNames[n % SkinNames.Length];
            Transform inst = Inst(n == 0 ? "CJ_SkinSlot_Selected" : "CJ_SkinSlot", slot);
            Stretch(inst);
            inst.SetAsFirstSibling();
            BindButton(slot, inst);
            SetJellyIcon(inst.Find("Icon"), skin);
            Transform nameT = inst.Find("Name");
            if (nameT != null) nameT.GetComponent<Text>().text = skin;
            Transform locked = Find(slot, "LockedImg");
            if (locked != null)
            {
                Stretch(locked);
                Image li = locked.GetComponent<Image>();
                if (li != null) li.color = new Color(0.17f, 0.12f, 0.36f, 0.25f);
                Transform lockIcon = Inst("CJ_Icon_Lock", locked);
                SetRect(lockIcon, new Vector2(0.5f, 0.5f), new Vector2(0, 12), new Vector2(110, 110));
            }
            n++;
        }
    }

    // ── StageWindow (시안 466 x 830) ──────────────────────
    private static void Stage(Transform w)
    {
        if (w == null) return;
        Win(466, 830);
        ClearImages(w);
        Transform bg = WindowBG(Find(w, "StageBG"));
        Use(Find(w, "StageBackBtn"), "CJ_Button_Circle_Back", 22, 40, 90, 110, null, 0);
        Use(Find(w, "StageTitleImg"), "CJ_TitlePlaque", 110, 42, 365, 108, "스테이지", 70);
        SetActive(Find(w, "StageSettingBtn"), false);   // 시안에 없음
        Use(Find(w, "NormalModeBtn"), "CJ_Button_Lavender", 25, 128, 230, 185, "일반 모드", 50);
        Use(Find(w, "InfiniteModeBtn"), "CJ_Button_Yellow", 240, 128, 445, 185, "챌린지 모드", 50);

        // 스테이지 카드 (시안의 큰 카드)
        Transform card = DecoW(bg, "CJ_CardPanel", 22, 205, 445, 660);
        if (card != null) FitSliced(card.GetComponent<Image>());
        DecoW(bg, "CJ_CastleIsland", 70, 222, 400, 405);
        TextW(bg, "스테이지 1", 76, Color.white, true, 80, 410, 390, 465);
        TextW(bg, "기본 스테이지", 46, Color.white, true, 80, 462, 390, 496);
        TextW(bg, "젤리를 모아 골인하세요!", 46, Color.white, true, 60, 497, 410, 533);
        DecoW(bg, "CJ_Star_Empty", 115, 560, 190, 630);
        DecoW(bg, "CJ_Star_Empty", 198, 560, 273, 630);
        DecoW(bg, "CJ_Star_Empty", 287, 560, 362, 630);

        // 기존 스테이지 스크롤은 카드 위 투명 선택 영역
        Transform scroll = Find(w, "StageScroll");
        Place(scroll, 22, 205, 445, 660);
        Transform content = Find(scroll, "Content");
        for (int i = 0; content != null && i < content.childCount; i++)
        {
            LayoutElement le = content.GetChild(i).GetComponent<LayoutElement>();
            if (le == null) continue;
            Undo.RecordObject(le, "le");
            le.preferredHeight = (660 - 205) * _sy;
        }

        Use(Find(w, "StageStartBtn"), "CJ_Button_YellowStart", 70, 690, 405, 790, "시작하기", 80);
    }

    // ── LoadingWindow (시안 458 x 830) ────────────────────
    private static void Loading(Transform w)
    {
        if (w == null) return;
        Win(458, 830);
        ClearImages(w);
        Transform bg = WindowBG(Find(w, "LoadingBG"));
        DecoW(bg, "CJ_Logo", 92, 115, 372, 272);
        DecoW(bg, "CJ_CastleIsland", 350, 262, 455, 378);
        DecoW(bg, "CJ_Slime", 258, 328, 340, 400);
        TextW(bg, "리소스 로딩 중...", 50, Color.white, true, 90, 476, 370, 514);
        Transform tip = DecoW(bg, "CJ_TipPanel", 45, 598, 415, 748);
        SetLabel(tip, "젤리를 많이 모으면 더 많은\n별을 획득할 수 있어요!", 46);

        Transform track = Find(w, "LoadingGaugeBG");
        Use(track, "CJ_GaugeTrack", 36, 410, 420, 458, null, 0);
        Transform fill = Find(track, "LoadingGaugeImg");
        if (fill != null)
        {
            RectTransform rt = (RectTransform)fill;
            Undo.RecordObject(rt, "rt");
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(18, 16);
            rt.offsetMax = new Vector2(-18, -16);
            rt.SetAsLastSibling();
            Image img = fill.GetComponent<Image>();
            Undo.RecordObject(img, "img");
            img.sprite = LoadSprite("Gauge_Fill");
            img.color = Color.white;
            img.type = Image.Type.Filled;
            img.fillMethod = Image.FillMethod.Horizontal;
            img.fillOrigin = (int)Image.OriginHorizontal.Left;
        }
    }

    // ── SettingPopup (시안 496 x 706) ─────────────────────
    private static void Setting(Transform p)
    {
        Transform panel = Popup(p, "SettingPopupBG", 496, 706);
        if (panel == null) return;
        Transform back = panel.Find(CJ + "Back");
        DecoP(back, "CJ_CreamPanel", 25, 170, 470, 560, true);
        Use(Find(panel, "SettingTitleImg"), "CJ_TitlePlaque", 115, 62, 380, 138, "설정", 70, true);
        Use(Find(panel, "SettingCloseBtn"), "CJ_Button_Circle_Close", 400, 28, 482, 104, null, 0, true);

        Use(Find(panel, "BgmMuteBtn"), "CJ_Button_Circle_Music", 40, 205, 130, 290, null, 0, true);
        TextP(back, "BGM", 48, Ink, false, 148, 210, 300, 246, TextAnchor.MiddleLeft);
        SliderRow(panel, back, "BgmSlider", 258);

        Use(Find(panel, "SfxMuteBtn"), "CJ_Button_Circle_Speaker", 40, 322, 130, 408, null, 0, true);
        TextP(back, "효과음", 48, Ink, false, 148, 326, 300, 362, TextAnchor.MiddleLeft);
        SliderRow(panel, back, "SfxSlider", 372);

        TextP(back, "조작 방식", 54, Ink, false, 50, 468, 260, 514, TextAnchor.MiddleLeft);
        Use(Find(panel, "ControlChangeBtn"), "CJ_Button_Lavender", 300, 462, 450, 520, "변경", 48, true);
    }

    private static void SliderRow(Transform panel, Transform back, string sliderName, float y)
    {
        DecoP(back, "CJ_SliderTrack", 143, y, 442, y + 32, true);
        Transform slider = Find(panel, sliderName);
        if (slider == null) return;
        PlaceP(slider, 150, y + 4, 432, y + 28);
        Stretch(Find(slider, "Fill Area"));
        Stretch(Find(slider, "Handle Slide Area"));
        Transform fill = Find(slider, "Fill");
        if (fill != null)
        {
            Image fi = fill.GetComponent<Image>();
            Undo.RecordObject(fi, "img");
            fi.sprite = LoadSprite("Slider_Fill");
            fi.color = Color.white;
        }
        Transform handle = Find(slider, "Handle");
        if (handle != null)
        {
            RectTransform hr = (RectTransform)handle;
            Undo.RecordObject(hr, "rt");
            hr.sizeDelta = new Vector2(50 * _k, 50 * _k);
            Image hi = handle.GetComponent<Image>();
            Undo.RecordObject(hi, "img");
            hi.sprite = LoadSprite("Slider_Knob");
            hi.color = Color.white;
            hi.type = Image.Type.Simple;
        }
    }

    // ── MissionPopup (시안 502 x 706) ─────────────────────
    private static void Mission(Transform p)
    {
        Transform panel = Popup(p, "MissionPopupBG", 502, 706);
        if (panel == null) return;
        Transform back = panel.Find(CJ + "Back");
        DecoP(back, "CJ_CreamPanel", 25, 170, 478, 560, true);
        Use(Find(panel, "MissionTitleImg"), "CJ_TitlePlaque", 90, 62, 410, 138, "오늘의 미션", 66, true);
        Use(Find(panel, "MissionCloseBtn"), "CJ_Button_Circle_Close", 406, 30, 486, 104, null, 0, true);

        float[] ys = { 190, 315, 435 };
        for (int i = 1; i <= 3; i++)
        {
            float y = ys[i - 1];
            Transform slot = Find(panel, "MissionSlot_" + i);
            if (slot == null) continue;
            PlaceP(slot, 40, y, 465, y + 110);
            float sx0 = 40, sy0 = y;
            TextChild(Find(slot, "MissionDetailTxt_" + i), 55 - sx0, 12, 330 - sx0, 46, 44, Ink, TextAnchor.MiddleLeft);
            TextChild(Find(slot, "MissionProgressTxt_" + i), 272 - sx0, 52, 340 - sx0, 86, 38, Ink, TextAnchor.MiddleLeft);
            Transform bar = Inst("CJ_ProgressBar", slot);
            PlaceLocalP(bar, 55 - sx0, 58, 265 - sx0, 80);
            FitSliced(bar.GetComponent<Image>());
            bar.SetAsFirstSibling();
            Transform reward = Inst("CJ_Button_Lavender", slot);
            PlaceLocalP(reward, 345 - sx0, 15, 460 - sx0, 85);
            Image ri = reward.GetComponent<Image>();
            if (i == 1) ri.color = new Color(1f, 0.86f, 0.7f);
            FitSliced(ri);
            SetLabel(reward, "", 44);
            reward.SetSiblingIndex(1);
            TextChild(Find(slot, "MissionRewardGoldTxt_" + i), 345 - sx0, 15, 460 - sx0, 85, 46, Ink, TextAnchor.MiddleCenter);
        }
    }

    // ── StageConfirmPopup (시안 490 x 706) ────────────────
    private static void Confirm(Transform p)
    {
        Transform panel = Popup(p, "ConfirmPopupBG", 490, 706);
        if (panel == null) return;
        Transform back = panel.Find(CJ + "Back");
        DecoP(back, "CJ_CubeStairs", 225, 25, 480, 190);
        DecoP(back, "CJ_Cube_Yellow", 282, 98, 322, 140);
        DecoP(back, "CJ_Slime", 96, 60, 184, 146);
        DecoP(back, "CJ_CreamPanel", 25, 200, 465, 455, true);
        Transform plaque = DecoP(back, "CJ_Button_Yellow", 125, 196, 365, 266, true);
        SetLabel(plaque, "Jump 2", 64);
        Transform msg = Find(panel, "ConfirmMsgImg");
        PlaceP(msg, 40, 290, 450, 410);
        TextP(back, "점프하여 높은 지형을 넘어가요!\n(이전 스테이지 클리어 필요)", 46, Ink, false, 40, 288, 450, 412);
        Use(Find(panel, "NoBtn"), "CJ_Button_Lavender", 38, 485, 240, 580, "취소", 64, true);
        Use(Find(panel, "YesBtn"), "CJ_Button_Yellow", 255, 485, 455, 580, "진행", 64, true);
    }

    // ── NoticePopup (시안 482 x 706) ──────────────────────
    private static void Notice(Transform p)
    {
        Transform panel = Popup(p, "NoticePopupBG", 482, 706);
        if (panel == null) return;
        Transform back = panel.Find(CJ + "Back");
        DecoP(back, "CJ_CreamPanel", 25, 170, 460, 555, true);
        DecoP(back, "CJ_Badge_Alert", 192, 110, 290, 210);
        PlaceP(Find(panel, "NoticeMsgImg"), 45, 235, 440, 420);
        TextP(back, "인터넷 연결이 원활하지\n않습니다.\n네트워크를 확인한 후\n다시 시도해 주세요.", 48, Ink, false, 45, 232, 440, 425);
        Use(Find(panel, "NoticeOkBtn"), "CJ_Button_Yellow", 108, 440, 375, 530, "확인", 66, true);
    }

    // ════════════════════════════════════════════════════════
    //  적용 도우미
    // ════════════════════════════════════════════════════════

    private static void Win(float imgW, float imgH)
    {
        _sx = 1080f / (imgW - INSET * 2);
        _sy = 1920f / (imgH - INSET * 2);
    }

    private static Transform WindowBG(Transform bg)
    {
        if (bg == null) return null;
        Stretch(bg);
        bg.SetAsFirstSibling();
        Transform sky = Inst("CJ_SkyFrame", bg);
        Stretch(sky);
        return bg;
    }

    /// <summary> 팝업: 패널을 시안 비율(폭 900)로 맞추고, 뒤판(CJ_Back)에 하늘 프레임을 깐다 </summary>
    private static Transform Popup(Transform popup, string panelName, float imgW, float imgH)
    {
        if (popup == null) return null;
        ClearImages(popup);
        Transform dim = Find(popup, "DimmedOverlay");
        if (dim != null)
        {
            Stretch(dim);
            Image d = dim.GetComponent<Image>();
            d.color = new Color(0.1f, 0.07f, 0.25f, 0.6f);
        }
        Transform panel = Find(popup, panelName);
        if (panel == null) return null;
        _k = POPUP_W / imgW;
        SetRect(panel, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(POPUP_W, imgH * _k));

        GameObject backGO = new GameObject(CJ + "Back", typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(backGO, "back");
        backGO.layer = panel.gameObject.layer;
        backGO.transform.SetParent(panel, false);
        Stretch(backGO.transform);
        backGO.transform.SetAsFirstSibling();
        Transform sky = Inst("CJ_SkyFrame", backGO.transform);
        Stretch(sky);
        return panel;
    }

    /// <summary> 기존 오브젝트 t 를 시안 사각형에 배치하고, 그 안에 프리팹을 깔아 모양을 낸다 </summary>
    private static Transform Use(Transform t, string prefab, float x0, float y0, float x1, float y1, string label, int size, bool popup = false)
    {
        if (t == null) return null;
        if (popup) PlaceP(t, x0, y0, x1, y1); else Place(t, x0, y0, x1, y1);
        Transform inst = Inst(prefab, t);
        if (inst == null) return null;
        Stretch(inst);
        inst.SetAsFirstSibling();
        FitSliced(inst.GetComponent<Image>(), t);
        BindButton(t, inst);
        if (label != null) SetLabel(inst, label, size);
        return inst;
    }

    private static void BindButton(Transform owner, Transform inst)
    {
        Button b = owner.GetComponent<Button>();
        Image img = inst.GetComponent<Image>();
        if (b == null || img == null) return;
        Undo.RecordObject(b, "btn");
        b.targetGraphic = img;
    }

    private static void SetLabel(Transform inst, string text, int size)
    {
        if (inst == null) return;
        Transform l = inst.Find("Label");
        if (l == null) return;
        Text t = l.GetComponent<Text>();
        t.text = text;
        if (size > 0) t.fontSize = size;
    }

    private static Transform DecoW(Transform parent, string prefab, float x0, float y0, float x1, float y1, Transform relativeTo = null)
    {
        Transform t = Inst(prefab, parent);
        if (t == null) return null;
        Place(t, x0, y0, x1, y1);
        if (relativeTo != null) { }
        return t;
    }

    private static Transform DecoP(Transform parent, string prefab, float x0, float y0, float x1, float y1, bool fit = false)
    {
        Transform t = Inst(prefab, parent);
        if (t == null) return null;
        PlaceP(t, x0, y0, x1, y1);
        if (fit) FitSliced(t.GetComponent<Image>());
        return t;
    }

    /// <summary> 카드 같은 부모 안에서 (부모 좌상단 기준 시안 px) 배치 </summary>
    private static Transform DecoLocalW(Transform parent, string prefab, float x0, float y0, float x1, float y1)
    {
        Transform t = Inst(prefab, parent);
        if (t == null) return null;
        SetRectTL(t, x0 * _sx, y0 * _sy, (x1 - x0) * _sx, (y1 - y0) * _sy);
        return t;
    }

    private static void PlaceLocalP(Transform t, float x0, float y0, float x1, float y1)
    {
        if (t == null) return;
        SetRectTL(t, x0 * _k, y0 * _k, (x1 - x0) * _k, (y1 - y0) * _k);
    }

    private static void TextChild(Transform t, float x0, float y0, float x1, float y1, int size, Color color, TextAnchor align)
    {
        if (t == null) return;
        PlaceLocalP(t, x0, y0, x1, y1);
        t.SetAsLastSibling();
        StyleText(t, size, color, false, align);
    }

    private static void TextW(Transform parent, string text, int size, Color color, bool outline, float x0, float y0, float x1, float y1, TextAnchor align = TextAnchor.MiddleCenter, Transform unused = null)
    {
        Transform t = NewText(parent, text, size, color, outline, align);
        if (t != null) Place(t, x0, y0, x1, y1);
    }

    private static void TextP(Transform parent, string text, int size, Color color, bool outline, float x0, float y0, float x1, float y1, TextAnchor align = TextAnchor.MiddleCenter)
    {
        Transform t = NewText(parent, text, size, color, outline, align);
        if (t != null) PlaceP(t, x0, y0, x1, y1);
    }

    private static void TextLocalW(Transform parent, string text, int size, Color color, bool outline, float x0, float y0, float x1, float y1)
    {
        Transform t = NewText(parent, text, size, color, outline, TextAnchor.MiddleCenter);
        if (t != null) SetRectTL(t, x0 * _sx, y0 * _sy, (x1 - x0) * _sx, (y1 - y0) * _sy);
    }

    private static Transform NewText(Transform parent, string text, int size, Color color, bool outline, TextAnchor align)
    {
        if (parent == null) return null;
        GameObject go = new GameObject(CJ + "Text", typeof(RectTransform), typeof(Text));
        Undo.RegisterCreatedObjectUndo(go, "text");
        go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false);
        Text t = go.GetComponent<Text>();
        t.text = text;
        ApplyFont(t, size, color, outline, align);
        return go.transform;
    }

    private static void StyleText(Transform tr, int size, Color color, bool outline, TextAnchor align)
    {
        Text t = tr.GetComponent<Text>();
        if (t == null) return;
        Undo.RecordObject(t, "text");
        ApplyFont(t, size, color, outline, align);
        if (outline && tr.GetComponent<UnityEngine.UI.Outline>() == null)
        {
            UnityEngine.UI.Outline o = Undo.AddComponent<UnityEngine.UI.Outline>(tr.gameObject);
            o.effectColor = Outline;
            o.effectDistance = new Vector2(3, -3);
        }
    }

    private static void ApplyFont(Text t, int size, Color color, bool outline, TextAnchor align)
    {
        if (_font == null) _font = AssetDatabase.LoadAssetAtPath<Font>(FONT);
        t.font = _font != null ? _font : t.font;
        t.fontSize = size;
        t.color = color;
        t.alignment = align;
        t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.lineSpacing = 1.05f;
        if (outline && t.GetComponent<UnityEngine.UI.Outline>() == null)
        {
            UnityEngine.UI.Outline o = t.gameObject.AddComponent<UnityEngine.UI.Outline>();
            o.effectColor = Outline;
            o.effectDistance = new Vector2(3, -3);
        }
    }

    /// <summary> 창/팝업 안의 기존 Image 는 투명하게(클릭 영역은 유지), Text 는 그대로 </summary>
    private static void ClearImages(Transform root)
    {
        foreach (Image img in root.GetComponentsInChildren<Image>(true))
        {
            if (img.name.StartsWith(CJ)) continue;
            Undo.RecordObject(img, "img");
            img.sprite = null;
            img.color = new Color(1, 1, 1, 0);
        }
    }

    private static Transform Inst(string prefab, Transform parent)
    {
        if (parent == null) return null;
        GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(PREF + prefab + ".prefab");
        if (asset == null)
        {
            Debug.LogWarning("[CollectJelliesUI] 프리팹 없음: " + prefab);
            return null;
        }
        GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(asset, parent);
        Undo.RegisterCreatedObjectUndo(go, "inst");
        go.name = prefab;
        go.layer = parent.gameObject.layer;
        foreach (Graphic g in go.GetComponentsInChildren<Graphic>(true)) g.raycastTarget = false;
        return go.transform;
    }

    /// <summary> 9-slice 이미지의 테두리 크기를 높이에 맞춰 조정 </summary>
    private static void FitSliced(Image img, Transform sizeOwner = null)
    {
        if (img == null || img.sprite == null || img.type != Image.Type.Sliced) return;
        RectTransform rt = (RectTransform)(sizeOwner != null ? sizeOwner : img.transform);
        Vector2 size = rt.anchorMin == rt.anchorMax ? rt.sizeDelta : rt.rect.size;
        if (size.y <= 0) return;
        Vector4 b = img.sprite.border;
        float mul = img.sprite.rect.height / size.y;
        if (b.y > 0 || b.w > 0) mul = Mathf.Min(img.sprite.rect.width / Mathf.Max(1, size.x), img.sprite.rect.height / size.y);
        img.pixelsPerUnitMultiplier = Mathf.Max(0.05f, mul);
    }

    // ── 배치 ──────────────────────────────────────────────
    /// <summary> 창 기준 시안 px 사각형 (테두리 10px 제외) </summary>
    private static void Place(Transform t, float x0, float y0, float x1, float y1)
    {
        if (t == null) return;
        SetRectTL(t, (x0 - INSET) * _sx, (y0 - INSET) * _sy, (x1 - x0) * _sx, (y1 - y0) * _sy);
    }

    /// <summary> 팝업 패널 기준 시안 px 사각형 </summary>
    private static void PlaceP(Transform t, float x0, float y0, float x1, float y1)
    {
        if (t == null) return;
        SetRectTL(t, x0 * _k, y0 * _k, (x1 - x0) * _k, (y1 - y0) * _k);
    }

    private static void SetRectTL(Transform t, float left, float top, float width, float height)
    {
        SetRect(t, new Vector2(0, 1), new Vector2(left + width * 0.5f, -(top + height * 0.5f)), new Vector2(width, height));
    }

    private static void SetRect(Transform t, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        if (t == null) return;
        RectTransform rt = (RectTransform)t;
        Undo.RecordObject(rt, "rt");
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    private static void Stretch(Transform t)
    {
        if (t == null) return;
        RectTransform rt = (RectTransform)t;
        Undo.RecordObject(rt, "rt");
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = Vector2.zero;
    }

    private static void SetActive(Transform t, bool active)
    {
        if (t == null) return;
        Undo.RecordObject(t.gameObject, "active");
        t.gameObject.SetActive(active);
    }

    private static Transform Find(Transform root, string name)
    {
        if (root == null) return null;
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
        {
            if (t.name == name) return t;
        }
        Debug.LogWarning("[CollectJelliesUI] '" + root.name + "' 아래에서 '" + name + "' 를 찾지 못했어요.");
        return null;
    }

    // ════════════════════════════════════════════════════════
    //  프리팹 / 스프라이트 도우미
    // ════════════════════════════════════════════════════════

    private static void ConfigureSprites()
    {
        AssetDatabase.Refresh();
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { SPR.TrimEnd('/') }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti == null) continue;
            string name = Path.GetFileNameWithoutExtension(path);
            Vector4 border = Borders.TryGetValue(name, out Vector4 b) ? b : Vector4.zero;
            bool ok = ti.textureType == TextureImporterType.Sprite && !ti.mipmapEnabled &&
                      ti.textureCompression == TextureImporterCompression.Uncompressed && ti.spriteBorder == border;
            if (ok) continue;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.filterMode = FilterMode.Bilinear;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.spriteBorder = border;
            ti.SaveAndReimport();
        }
    }

    // ════════════════════════════════════════════════════════
    //  0. 젤리 아이콘 (Jelly 프리팹 → 정면 PNG)
    // ════════════════════════════════════════════════════════
    [MenuItem("Tools/CollectJellies UI/0. Render Jelly Icons")]
    public static void RenderJellyIcons()
    {
        if (!AssetDatabase.IsValidFolder(JELLY_ICON.TrimEnd('/')))
        {
            Directory.CreateDirectory(JELLY_ICON);
            AssetDatabase.Refresh();
        }

        Scene scene = EditorSceneManager.NewPreviewScene();
        RenderTexture rt = new RenderTexture(JELLY_ICON_SIZE, JELLY_ICON_SIZE, 24, RenderTextureFormat.ARGB32);
        rt.antiAliasing = 4;
        Texture2D tex = new Texture2D(JELLY_ICON_SIZE, JELLY_ICON_SIZE, TextureFormat.RGBA32, false);
        var saved = new List<string>();
        try
        {
            // 조명 (정면 위쪽 키 라이트 + 약한 보조광)
            CreateLight(scene, new Vector3(35, 200, 0), 1.25f);
            CreateLight(scene, new Vector3(-20, 20, 0), 0.45f);

            GameObject camGO = new GameObject("JellyIconCamera", typeof(Camera));
            SceneManager.MoveGameObjectToScene(camGO, scene);
            Camera cam = camGO.GetComponent<Camera>();
            cam.scene = scene;
            cam.enabled = false;
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0, 0, 0, 0);
            cam.targetTexture = rt;
            UniversalAdditionalCameraData camData = camGO.AddComponent<UniversalAdditionalCameraData>();
            camData.renderPostProcessing = false;
            camData.antialiasing = AntialiasingMode.None;

            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { JELLY_PREF.TrimEnd('/') }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (asset == null) continue;

                GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(asset, scene);
                go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                // 이펙트(파티클/트레일)는 빼고 몸통 메시만 찍는다
                foreach (Renderer r in go.GetComponentsInChildren<Renderer>(true))
                {
                    if (r is ParticleSystemRenderer || r is TrailRenderer || r is LineRenderer) r.enabled = false;
                }
                Bounds b = new Bounds();
                bool has = false;
                foreach (Renderer r in go.GetComponentsInChildren<Renderer>(false))
                {
                    if (!r.enabled || !(r is MeshRenderer || r is SkinnedMeshRenderer)) continue;
                    if (!has) { b = r.bounds; has = true; } else b.Encapsulate(r.bounds);
                }
                if (!has) { Object.DestroyImmediate(go); continue; }

                // 얼굴이 +Z 쪽이므로 +Z 에서 -Z 방향으로 본다
                float size = Mathf.Max(b.size.x, b.size.y) * 0.5f * 1.08f;
                cam.orthographicSize = size;
                cam.nearClipPlane = 0.01f;
                cam.farClipPlane = b.size.z + 20f;
                camGO.transform.position = new Vector3(b.center.x, b.center.y, b.max.z + 10f);
                camGO.transform.rotation = Quaternion.Euler(0, 180, 0);

                RenderCamera(cam, rt);
                RenderTexture prev = RenderTexture.active;
                RenderTexture.active = rt;
                tex.ReadPixels(new Rect(0, 0, JELLY_ICON_SIZE, JELLY_ICON_SIZE), 0, 0);
                tex.Apply();
                RenderTexture.active = prev;

                string outPath = JELLY_ICON + asset.name + ".png";
                File.WriteAllBytes(outPath, tex.EncodeToPNG());
                saved.Add(outPath);
                Object.DestroyImmediate(go);
            }
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(scene);
            rt.Release();
            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(tex);
        }

        AssetDatabase.Refresh();
        foreach (string p in saved)
        {
            TextureImporter ti = AssetImporter.GetAtPath(p) as TextureImporter;
            if (ti == null) continue;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.SaveAndReimport();
        }
        Debug.Log("[CollectJelliesUI] 젤리 아이콘 " + saved.Count + "개 저장: " + JELLY_ICON);
    }

    private static void CreateLight(Scene scene, Vector3 euler, float intensity)
    {
        GameObject go = new GameObject("JellyIconLight", typeof(Light));
        SceneManager.MoveGameObjectToScene(go, scene);
        go.transform.rotation = Quaternion.Euler(euler);
        Light l = go.GetComponent<Light>();
        l.type = LightType.Directional;
        l.intensity = intensity;
        l.shadows = LightShadows.None;
    }

    private static void RenderCamera(Camera cam, RenderTexture rt)
    {
        var request = new UniversalRenderPipeline.SingleCameraRequest { destination = rt };
        if (RenderPipeline.SupportsRenderRequest(cam, request)) RenderPipeline.SubmitRenderRequest(cam, request);
        else cam.Render();
    }

    /// <summary> 스킨 이름에 맞는 젤리 아이콘을 Image 에 넣는다 </summary>
    private static void SetJellyIcon(Transform t, string skin)
    {
        if (t == null || !SkinJelly.TryGetValue(skin, out string jelly)) return;
        Image img = t.GetComponent<Image>();
        Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(JELLY_ICON + jelly + ".png");
        if (img == null) return;
        if (s == null) { Debug.LogWarning("[CollectJelliesUI] 젤리 아이콘 없음: " + jelly); return; }
        Undo.RecordObject(img, "img");
        img.sprite = s;
        img.preserveAspect = true;
    }

    /// <summary> 한글이 보이는 TMP 폰트(Jua, Dynamic). 없으면 만든다 </summary>
    private static TMP_FontAsset LoadTmpFont()
    {
        TMP_FontAsset fa = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(TMP_FONT);
        if (fa != null) return fa;
        Font f = AssetDatabase.LoadAssetAtPath<Font>(FONT);
        if (f == null) return null;
        fa = TMP_FontAsset.CreateFontAsset(f, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
        if (fa == null) return null;
        fa.name = "Jua-Regular SDF";
        AssetDatabase.CreateAsset(fa, TMP_FONT);
        fa.material.name = fa.name + " Material";
        AssetDatabase.AddObjectToAsset(fa.material, fa);
        foreach (Texture2D t in fa.atlasTextures)
        {
            t.name = fa.name + " Atlas";
            AssetDatabase.AddObjectToAsset(t, fa);
        }
        AssetDatabase.SaveAssets();
        return fa;
    }

    private static Sprite LoadSprite(string name)
    {
        Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(SPR + name + ".png");
        if (s == null) Debug.LogWarning("[CollectJelliesUI] 스프라이트 없음: " + name);
        return s;
    }

    private static GameObject NewUI(string name, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.layer = LayerMask.NameToLayer("UI");
        ((RectTransform)go.transform).sizeDelta = size;
        go.GetComponent<Image>().raycastTarget = false;
        return go;
    }

    private static GameObject Simple(string sprite, Vector2 size, bool preserve = true)
    {
        GameObject go = NewUI(sprite, size);
        Image img = go.GetComponent<Image>();
        img.sprite = LoadSprite(sprite);
        img.type = Image.Type.Simple;
        img.preserveAspect = preserve;
        return go;
    }

    private static GameObject Sliced(string sprite, Vector2 size)
    {
        GameObject go = NewUI(sprite, size);
        Image img = go.GetComponent<Image>();
        img.sprite = LoadSprite(sprite);
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = img.sprite != null ? img.sprite.rect.height / size.y : 1f;
        return go;
    }

    private static GameObject Child(GameObject parent, string name, string sprite, Image.Type type)
    {
        GameObject go = NewUI(name, Vector2.zero);
        go.transform.SetParent(parent.transform, false);
        Image img = go.GetComponent<Image>();
        img.sprite = LoadSprite(sprite);
        img.type = type;
        img.preserveAspect = type == Image.Type.Simple;
        Stretch(go.transform);
        return go;
    }

    private static GameObject Label(GameObject parent, string name, string text, Color color, bool outline, int size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(parent.transform, false);
        Text t = go.GetComponent<Text>();
        t.text = text;
        ApplyFont(t, size, color, outline, TextAnchor.MiddleCenter);
        return go;
    }

    /// <summary> 프리팹 저장. labelName 이 있으면 Label 자식(여백 L,B,R,T)을 붙인다 </summary>
    private static void SavePrefab(string name, GameObject root, string labelName = null, Color labelColor = default, bool outline = false, int size = 0, Vector4 padding = default)
    {
        root.name = name;
        if (labelName != null)
        {
            GameObject l = Label(root, labelName, "", labelColor, outline, size);
            RectTransform rt = (RectTransform)l.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(padding.x, padding.y);
            rt.offsetMax = new Vector2(-padding.z, -padding.w);
        }
        PrefabUtility.SaveAsPrefabAsset(root, PREF + name + ".prefab");
        Object.DestroyImmediate(root);
    }
}
