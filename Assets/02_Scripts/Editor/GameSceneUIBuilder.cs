using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.U2D;
using UnityEngine.UI;

/// <summary>
/// 02_Game.unity의 HUD, 하단 조작 버튼, 클리어/실패 결과창, 설정 팝업, 로딩창에
/// 로비와 통일된 글로시 파스텔/골드/퍼플 UI 스프라이트를 적용하고 Atlas_GameUI를 패킹합니다.
/// 기존 모든 RectTransform Anchor와 Pivot을 100% 유지합니다.
/// </summary>
public static class GameSceneUIBuilder
{
    private const string GAME_SCENE = "Assets/01_Scenes/02_Game.unity";
    private const string GAME_UI = "Assets/04_Arts/00_Image/GameUI/";
    private const string CJ_UI = "Assets/04_Arts/00_Image/CollectJelliesUI/";
    private const string GEN_LOBBY = "Assets/04_Arts/00_Image/Generated_UI/Lobby/";
    private const string FONT_PATH = "Assets/04_Arts/Fonts/Jua-Regular.ttf";

    private static readonly Color Ink = new Color32(0x2E, 0x26, 0x6B, 0xFF);
    private static readonly Color SubInk = new Color32(0x4B, 0x3A, 0x8C, 0xFF);

    [MenuItem("Tools/CollectJellies UI/7. Apply Game Scene UI")]
    public static void ApplyGameSceneUI()
    {
        Scene scene = EditorSceneManager.GetSceneByPath(GAME_SCENE);
        bool openedHere = false;
        if (!scene.isLoaded)
        {
            scene = EditorSceneManager.OpenScene(GAME_SCENE, OpenSceneMode.Additive);
            openedHere = true;
        }

        GameObject canvasGO = null;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == "Canvas") { canvasGO = root; break; }
            Canvas c = root.GetComponentInChildren<Canvas>(true);
            if (c != null) { canvasGO = c.gameObject; break; }
        }

        if (canvasGO == null)
        {
            Debug.LogError("[GameSceneUIBuilder] 02_Game 씬에서 Canvas를 찾을 수 없습니다.");
            if (openedHere) EditorSceneManager.CloseScene(scene, true);
            return;
        }

        Font jua = AssetDatabase.LoadAssetAtPath<Font>(FONT_PATH);
        Transform canvas = canvasGO.transform;

        // Sprites
        Sprite spPause = Load(GAME_UI + "Btn_Circle_Pause.png");
        Sprite spScoreBar = Load(GAME_UI + "HUD_ScoreBar.png");
        Sprite spCtrlLeft = Load(GAME_UI + "Btn_Ctrl_Left.png");
        Sprite spCtrlJump = Load(GAME_UI + "Btn_Ctrl_Jump.png");
        Sprite spCtrlRight = Load(GAME_UI + "Btn_Ctrl_Right.png");
        Sprite spRibbonClear = Load(GAME_UI + "Ribbon_StageClear.png");
        Sprite spBgClear = Load(GAME_UI + "BG_ClearResult.png");
        Sprite spBgFail = Load(GAME_UI + "BG_FailResult.png");
        Sprite spJellySad = Load(GAME_UI + "Jelly_Fail_Sad.png");
        Sprite spJellyFailIcon = Load(GAME_UI + "Jelly_Fail_Icon.png");
        Sprite spPopupPanel = Load(GAME_UI + "Panel_GamePopup.png");

        Sprite spStarGold = Load(CJ_UI + "Star_Gold.png");
        Sprite spStarEmpty = Load(CJ_UI + "Star_Empty.png");
        Sprite spPlaqueOrnate = Load(CJ_UI + "Plaque_Ornate.png");
        Sprite spPlaqueSimple = Load(CJ_UI + "Plaque_Simple.png");
        Sprite spPanelCream = Load(CJ_UI + "Panel_Cream.png");
        Sprite spBtnYellow = Load(CJ_UI + "Btn_Yellow.png");
        Sprite spBtnYellowStart = Load(CJ_UI + "Btn_Yellow_Start.png");
        Sprite spBtnLavender = Load(CJ_UI + "Btn_Lavender.png");
        Sprite spBtnPurple = Load(CJ_UI + "Btn_Purple_Sparkle.png");
        Sprite spBtnClose = Load(CJ_UI + "Btn_Circle_Close.png");
        Sprite spBtnMusic = Load(CJ_UI + "Btn_Circle_Music.png");
        Sprite spBtnSpeaker = Load(CJ_UI + "Btn_Circle_Speaker.png");
        Sprite spSliderTrack = Load(CJ_UI + "Slider_Track.png");
        Sprite spSliderFill = Load(CJ_UI + "Slider_Fill.png");
        Sprite spSliderKnob = Load(CJ_UI + "Slider_Knob.png");
        Sprite spGaugeTrack = Load(CJ_UI + "Gauge_Track.png");
        Sprite spGaugeFill = Load(CJ_UI + "Gauge_Fill.png");
        Sprite spSlimeHappy = Load(CJ_UI + "Slime.png");
        Sprite spLoadingBG = Load(GEN_LOBBY + "BG_Lobby_Stage.png");

        // ------------------------------------------------------------------
        // 1. InGameWindow HUD & Controls
        // ------------------------------------------------------------------
        Transform inGame = canvas.Find("InGameWindow");
        Text scoreTxt = null;
        Text stageInfoTxt = null;
        if (inGame != null)
        {
            SetImg(inGame.Find("PauseBtn"), spPause, Image.Type.Simple, Color.white, preserveAspect: true);
            SetImg(inGame.Find("ScoreBG"), spScoreBar, Image.Type.Sliced, Color.white, preserveAspect: false);
            SetImg(inGame.Find("ScoreBG/ScoreStarImg"), spStarGold, Image.Type.Simple, Color.white, preserveAspect: true);
            Transform scoreVal = inGame.Find("ScoreBG/ScoreValueImg");
            HidePlaceholderImg(scoreVal);
            scoreTxt = EnsureText(scoreVal, "CJ_ScoreTxt", "0", jua, 44, Color.white, true, TextAnchor.MiddleCenter);

            Transform stageInfo = inGame.Find("StageInfoImg");
            SetImg(stageInfo, spPlaqueSimple, Image.Type.Sliced, Color.white, preserveAspect: false);
            stageInfoTxt = EnsureText(stageInfo, "CJ_StageInfoTxt", "STAGE 1", jua, 44, Color.white, true, TextAnchor.MiddleCenter);

            // ControlType 1 (3분할 터치) & ControlType 3 (스와이프) 투명 유지
            HidePlaceholderImg(inGame.Find("ControlType1_TouchThreeSplit/TouchLeftBtn"));
            HidePlaceholderImg(inGame.Find("ControlType1_TouchThreeSplit/TouchCenterBtn"));
            HidePlaceholderImg(inGame.Find("ControlType1_TouchThreeSplit/TouchRightBtn"));
            HidePlaceholderImg(inGame.Find("ControlType3_Swipe/SwipeTouchZone"));

            // ControlType 2 (하단 좌/점프/우 버튼)
            SetImg(inGame.Find("ControlType2_BottomButton/LeftMoveBtn"), spCtrlLeft, Image.Type.Simple, Color.white, preserveAspect: true);
            SetImg(inGame.Find("ControlType2_BottomButton/JumpBtn"), spCtrlJump, Image.Type.Simple, Color.white, preserveAspect: true);
            SetImg(inGame.Find("ControlType2_BottomButton/RightMoveBtn"), spCtrlRight, Image.Type.Simple, Color.white, preserveAspect: true);
        }

        // ------------------------------------------------------------------
        // 2. ClearResultPopup
        // ------------------------------------------------------------------
        Transform clearPop = canvas.Find("ClearResultPopup");
        Text clearScoreTxt = null;
        Text clearJellyTxt = null;
        if (clearPop != null)
        {
            SetImg(clearPop.Find("ClearResultBG"), spBgClear, Image.Type.Simple, Color.white, preserveAspect: false);

            Transform stars = clearPop.Find("ClearStarsGroup");
            if (stars != null)
            {
                SetImg(stars.Find("Star1Img"), spStarGold, Image.Type.Simple, Color.white, preserveAspect: true);
                SetImg(stars.Find("Star2Img"), spStarGold, Image.Type.Simple, Color.white, preserveAspect: true);
                SetImg(stars.Find("Star3Img"), spStarGold, Image.Type.Simple, Color.white, preserveAspect: true);

                // 별 아래에 STAGE CLEAR! 리본 배너 배치
                Transform existingRibbon = stars.Find("CJ_ClearRibbon");
                if (existingRibbon != null) Object.DestroyImmediate(existingRibbon.gameObject);
                GameObject ribbon = new GameObject("CJ_ClearRibbon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                ribbon.layer = stars.gameObject.layer;
                ribbon.transform.SetParent(stars, false);
                RectTransform rrt = (RectTransform)ribbon.transform;
                rrt.anchorMin = new Vector2(-0.04f, -0.22f);
                rrt.anchorMax = new Vector2(1.04f, 0.24f);
                rrt.pivot = new Vector2(0.5f, 0.5f);
                rrt.offsetMin = Vector2.zero;
                rrt.offsetMax = Vector2.zero;
                Image rImg = ribbon.GetComponent<Image>();
                rImg.sprite = spRibbonClear;
                rImg.preserveAspect = true;
                rImg.raycastTarget = false;
                EnsureText(ribbon.transform, "CJ_ClearRibbonTxt", "STAGE CLEAR!", jua, 52, Color.white, true, TextAnchor.MiddleCenter);
            }

            Transform clearScoreBG = clearPop.Find("ClearScoreBG");
            SetImg(clearScoreBG, spPanelCream, Image.Type.Sliced, Color.white, preserveAspect: false);
            EnsureText(clearScoreBG, "CJ_ScoreHeader", "점수", jua, 36, SubInk, false, TextAnchor.UpperCenter,
                new Vector2(0.08f, 0.56f), new Vector2(0.92f, 0.88f));
            Transform clearScoreImg = clearPop.Find("ClearScoreBG/ClearScoreImg");
            HidePlaceholderImg(clearScoreImg);
            clearScoreTxt = EnsureText(clearScoreImg, "CJ_ClearScoreTxt", "0", jua, 64, Ink, false, TextAnchor.MiddleCenter,
                new Vector2(0f, 0.08f), new Vector2(1f, 0.62f));

            Transform clearJellyBG = clearPop.Find("ClearJellyBG");
            SetImg(clearJellyBG, spPanelCream, Image.Type.Sliced, Color.white, preserveAspect: false);
            SetImg(clearPop.Find("ClearJellyBG/ClearJellyIconImg"), spSlimeHappy, Image.Type.Simple, Color.white, preserveAspect: true);
            Transform clearJellyCnt = clearPop.Find("ClearJellyBG/ClearJellyCntImg");
            HidePlaceholderImg(clearJellyCnt);
            clearJellyTxt = EnsureText(clearJellyCnt, "CJ_ClearJellyCntTxt", "× 0", jua, 58, Ink, false, TextAnchor.MiddleCenter);

            SetImg(clearPop.Find("ClearRetryBtn"), spBtnLavender, Image.Type.Sliced, Color.white, preserveAspect: false);
            HidePlaceholderImg(clearPop.Find("ClearRetryBtn/ClearRetryLabelImg"));
            EnsureText(clearPop.Find("ClearRetryBtn/ClearRetryLabelImg"), "CJ_Label", "다시하기", jua, 46, Ink, false, TextAnchor.MiddleCenter);

            SetImg(clearPop.Find("ClearNextBtn"), spBtnYellowStart, Image.Type.Sliced, Color.white, preserveAspect: false);
            HidePlaceholderImg(clearPop.Find("ClearNextBtn/ClearNextLabelImg"));
            EnsureText(clearPop.Find("ClearNextBtn/ClearNextLabelImg"), "CJ_Label", "다음", jua, 48, Ink, false, TextAnchor.MiddleCenter,
                new Vector2(0f, 0f), new Vector2(0.80f, 1f));

            SetImg(clearPop.Find("ClearMainBtn"), spBtnPurple, Image.Type.Sliced, Color.white, preserveAspect: false);
            HidePlaceholderImg(clearPop.Find("ClearMainBtn/ClearMainLabelImg"));
            EnsureText(clearPop.Find("ClearMainBtn/ClearMainLabelImg"), "CJ_Label", "메인으로", jua, 46, Color.white, true, TextAnchor.MiddleCenter,
                new Vector2(0f, 0f), new Vector2(0.82f, 1f));
        }

        // ------------------------------------------------------------------
        // 3. FailResultPopup
        // ------------------------------------------------------------------
        Transform failPop = canvas.Find("FailResultPopup");
        Text failScoreTxt = null;
        Text failJellyTxt = null;
        if (failPop != null)
        {
            SetImg(failPop.Find("FailResultBG"), spBgFail, Image.Type.Simple, Color.white, preserveAspect: false);

            Transform failTitle = failPop.Find("FailTitleImg");
            SetImg(failTitle, spJellySad, Image.Type.Simple, Color.white, preserveAspect: true);
            EnsureText(failTitle, "CJ_FailTitleTxt", "다시 도전할까?", jua, 52, Color.white, true, TextAnchor.UpperCenter,
                new Vector2(0.05f, 0.72f), new Vector2(0.95f, 1.05f));

            Transform failScoreBG = failPop.Find("FailScoreBG");
            SetImg(failScoreBG, spPanelCream, Image.Type.Sliced, Color.white, preserveAspect: false);
            EnsureText(failScoreBG, "CJ_ScoreHeader", "점수", jua, 36, SubInk, false, TextAnchor.UpperCenter,
                new Vector2(0.08f, 0.56f), new Vector2(0.92f, 0.88f));
            Transform failScoreImg = failPop.Find("FailScoreBG/FailScoreImg");
            HidePlaceholderImg(failScoreImg);
            failScoreTxt = EnsureText(failScoreImg, "CJ_FailScoreTxt", "0", jua, 64, Ink, false, TextAnchor.MiddleCenter,
                new Vector2(0f, 0.08f), new Vector2(1f, 0.62f));

            Transform failJellyBG = failPop.Find("FailJellyBG");
            SetImg(failJellyBG, spPanelCream, Image.Type.Sliced, Color.white, preserveAspect: false);
            SetImg(failPop.Find("FailJellyBG/FailJellyIconImg"), spJellyFailIcon, Image.Type.Simple, Color.white, preserveAspect: true);
            Transform failJellyCnt = failPop.Find("FailJellyBG/FailJellyCntImg");
            HidePlaceholderImg(failJellyCnt);
            failJellyTxt = EnsureText(failJellyCnt, "CJ_FailJellyCntTxt", "× 0", jua, 58, Ink, false, TextAnchor.MiddleCenter);

            SetImg(failPop.Find("FailRetryBtn"), spBtnYellow, Image.Type.Sliced, Color.white, preserveAspect: false);
            HidePlaceholderImg(failPop.Find("FailRetryBtn/FailRetryLabelImg"));
            EnsureText(failPop.Find("FailRetryBtn/FailRetryLabelImg"), "CJ_Label", "다시하기", jua, 46, Ink, false, TextAnchor.MiddleCenter);

            SetImg(failPop.Find("FailMainBtn"), spBtnPurple, Image.Type.Sliced, Color.white, preserveAspect: false);
            HidePlaceholderImg(failPop.Find("FailMainBtn/FailMainLabelImg"));
            EnsureText(failPop.Find("FailMainBtn/FailMainLabelImg"), "CJ_Label", "메인으로", jua, 46, Color.white, true, TextAnchor.MiddleCenter,
                new Vector2(0f, 0f), new Vector2(0.82f, 1f));
        }

        // ------------------------------------------------------------------
        // 4. SettingPopup (Pause Menu)
        // ------------------------------------------------------------------
        Transform settingPop = canvas.Find("SettingPopup");
        if (settingPop != null)
        {
            SetImg(settingPop.Find("DimmedOverlay"), null, Image.Type.Simple, new Color(0.10f, 0.07f, 0.25f, 0.62f), preserveAspect: false);
            Transform bg = settingPop.Find("SettingPopupBG");
            if (bg != null)
            {
                SetImg(bg, spPopupPanel, Image.Type.Sliced, Color.white, preserveAspect: false);
                Transform title = bg.Find("SettingTitleImg");
                SetImg(title, spPlaqueOrnate, Image.Type.Sliced, Color.white, preserveAspect: false);
                EnsureText(title, "CJ_SettingTitleTxt", "설정", jua, 54, Color.white, true, TextAnchor.MiddleCenter);

                SetImg(bg.Find("SettingCloseBtn"), spBtnClose, Image.Type.Simple, Color.white, preserveAspect: true);
                SetImg(bg.Find("BgmMuteBtn"), spBtnMusic, Image.Type.Simple, Color.white, preserveAspect: true);
                SetImg(bg.Find("SfxMuteBtn"), spBtnSpeaker, Image.Type.Simple, Color.white, preserveAspect: true);

                StyleSlider(bg.Find("BgmSlider"), spSliderTrack, spSliderFill, spSliderKnob);
                StyleSlider(bg.Find("SfxSlider"), spSliderTrack, spSliderFill, spSliderKnob);

                SetImg(bg.Find("ResumeBtn"), spBtnYellow, Image.Type.Sliced, Color.white, preserveAspect: false);
                HidePlaceholderImg(bg.Find("ResumeBtn/ResumeLabelImg"));
                EnsureText(bg.Find("ResumeBtn/ResumeLabelImg"), "CJ_Label", "계속하기", jua, 44, Ink, false, TextAnchor.MiddleCenter);

                SetImg(bg.Find("MainBtn"), spBtnPurple, Image.Type.Sliced, Color.white, preserveAspect: false);
                HidePlaceholderImg(bg.Find("MainBtn/MainLabelImg"));
                EnsureText(bg.Find("MainBtn/MainLabelImg"), "CJ_Label", "메인으로", jua, 44, Color.white, true, TextAnchor.MiddleCenter,
                    new Vector2(0f, 0f), new Vector2(0.82f, 1f));
            }
        }

        // ------------------------------------------------------------------
        // 5. LoadingWindow
        // ------------------------------------------------------------------
        Transform loading = canvas.Find("LoadingWindow");
        if (loading != null)
        {
            SetImg(loading.Find("LoadingBG"), spLoadingBG, Image.Type.Simple, Color.white, preserveAspect: false);
            SetImg(loading.Find("LoadingGaugeBG"), spGaugeTrack, Image.Type.Sliced, Color.white, preserveAspect: false);
            SetImg(loading.Find("LoadingGaugeBG/LoadingGaugeImg"), spGaugeFill, Image.Type.Filled, Color.white, preserveAspect: false);
        }

        // ------------------------------------------------------------------
        // 6. Wire GameSceneUI text & star references
        // ------------------------------------------------------------------
        GameSceneUI gameUI = null;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            gameUI = root.GetComponentInChildren<GameSceneUI>(true);
            if (gameUI != null) break;
        }
        if (gameUI != null)
        {
            SerializedObject so = new SerializedObject(gameUI);
            SetObjProp(so, "_scoreValueTxt", scoreTxt);
            SetObjProp(so, "_stageInfoTxt", stageInfoTxt);
            SetObjProp(so, "_starGoldSprite", spStarGold);
            SetObjProp(so, "_starEmptySprite", spStarEmpty);
            SetObjProp(so, "_clearScoreTxt", clearScoreTxt);
            SetObjProp(so, "_clearJellyCntTxt", clearJellyTxt);
            SetObjProp(so, "_failScoreTxt", failScoreTxt);
            SetObjProp(so, "_failJellyCntTxt", failJellyTxt);
            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(gameUI);
        }

        // 7. GameUI SpriteAtlas 생성 및 패킹
        CreateGameUIAtlas();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        if (openedHere) EditorSceneManager.CloseScene(scene, true);
        AssetDatabase.SaveAssets();

        Debug.Log("[GameSceneUIBuilder] 02_Game 씬 UI 이미지 적용 + 실시간 텍스트 연동 + Atlas_GameUI 패킹 및 저장 완료!");
    }

    private static void CreateGameUIAtlas()
    {
        const string atlasPath = "Assets/04_Arts/00_Image/Atlas_GameUI.spriteatlas";
        SpriteAtlas atlas = AssetDatabase.LoadAssetAtPath<SpriteAtlas>(atlasPath);
        if (atlas == null)
        {
            atlas = new SpriteAtlas();
            AssetDatabase.CreateAsset(atlas, atlasPath);
        }

        atlas.SetPackingSettings(new SpriteAtlasPackingSettings
        {
            blockOffset = 1,
            enableRotation = false,
            enableTightPacking = false,
            enableAlphaDilation = false,
            padding = 4
        });
        atlas.SetTextureSettings(new SpriteAtlasTextureSettings
        {
            readable = false,
            generateMipMaps = false,
            sRGB = true,
            filterMode = FilterMode.Bilinear
        });

        Object[] old = atlas.GetPackables();
        if (old != null && old.Length > 0) atlas.Remove(old);

        // 대형 풀스크린 배경 2장 제외, HUD/버튼/아이콘/리본/패널만 아틀라스 패킹
        string[] packFiles =
        {
            GAME_UI + "Btn_Circle_Pause.png",
            GAME_UI + "HUD_ScoreBar.png",
            GAME_UI + "Btn_Ctrl_Left.png",
            GAME_UI + "Btn_Ctrl_Jump.png",
            GAME_UI + "Btn_Ctrl_Right.png",
            GAME_UI + "Ribbon_StageClear.png",
            GAME_UI + "Jelly_Fail_Sad.png",
            GAME_UI + "Jelly_Fail_Icon.png",
            GAME_UI + "Panel_GamePopup.png"
        };
        var packList = new System.Collections.Generic.List<Object>();
        foreach (string p in packFiles)
        {
            Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(p);
            if (s != null) packList.Add(s);
        }
        if (packList.Count > 0) atlas.Add(packList.ToArray());
        EditorUtility.SetDirty(atlas);
        SpriteAtlasUtility.PackAllAtlases(EditorUserBuildSettings.activeBuildTarget);
    }

    private static Sprite Load(string path) => AssetDatabase.LoadAssetAtPath<Sprite>(path);

    private static void SetImg(Transform t, Sprite sp, Image.Type type, Color col, bool preserveAspect)
    {
        if (t == null) return;
        Image img = t.GetComponent<Image>();
        if (img == null) return;
        img.sprite = sp;
        img.type = type;
        img.color = col;
        img.preserveAspect = preserveAspect;
        EditorUtility.SetDirty(img);
    }

    private static void HidePlaceholderImg(Transform t)
    {
        if (t == null) return;
        Image img = t.GetComponent<Image>();
        if (img == null) return;
        img.sprite = null;
        img.color = new Color(1f, 1f, 1f, 0f);
        EditorUtility.SetDirty(img);
    }

    private static void StyleSlider(Transform sliderT, Sprite track, Sprite fill, Sprite knob)
    {
        if (sliderT == null) return;
        SetImg(sliderT, track, Image.Type.Sliced, Color.white, false);
        Transform fillT = sliderT.Find("Fill Area/Fill");
        if (fillT != null)
        {
            SetImg(fillT, fill, Image.Type.Sliced, Color.white, false);
            RectTransform frt = (RectTransform)fillT;
            frt.sizeDelta = new Vector2(0f, 0f);
        }
        Transform handleT = sliderT.Find("Handle Slide Area/Handle");
        if (handleT != null)
        {
            SetImg(handleT, knob, Image.Type.Simple, Color.white, true);
        }
    }

    private static Text EnsureText(Transform parent, string name, string text, Font font, int fontSize, Color color, bool outline, TextAnchor align)
    {
        return EnsureText(parent, name, text, font, fontSize, color, outline, align, Vector2.zero, Vector2.one);
    }

    private static Text EnsureText(Transform parent, string name, string text, Font font, int fontSize, Color color, bool outline, TextAnchor align, Vector2 aMin, Vector2 aMax)
    {
        if (parent == null) return null;
        Transform existing = parent.Find(name);
        if (existing != null) Object.DestroyImmediate(existing.gameObject);

        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false);
        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = aMin;
        rt.anchorMax = aMax;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.localScale = Vector3.one;

        Text txt = go.GetComponent<Text>();
        txt.text = text;
        if (font != null) txt.font = font;
        txt.fontSize = fontSize;
        txt.color = color;
        txt.alignment = align;
        txt.horizontalOverflow = HorizontalWrapMode.Overflow;
        txt.verticalOverflow = VerticalWrapMode.Overflow;
        txt.raycastTarget = false;

        if (outline)
        {
            Outline ol = go.AddComponent<Outline>();
            ol.effectColor = new Color32(0x2E, 0x26, 0x6B, 0xFF);
            ol.effectDistance = new Vector2(3f, -3f);
        }

        return txt;
    }

    private static void SetObjProp(SerializedObject so, string propName, Object val)
    {
        SerializedProperty p = so.FindProperty(propName);
        if (p != null) p.objectReferenceValue = val;
    }
}
