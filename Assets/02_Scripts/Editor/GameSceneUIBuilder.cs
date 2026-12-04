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
    private const string TITLE_SCENE = "Assets/01_Scenes/00_Tilte.unity";
    private const string LOBBY_SCENE = "Assets/01_Scenes/01_Lobby.unity";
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
            GAME_UI + "Panel_GamePopup.png",
            GAME_UI + "Preview_Ctrl_ThreeSplit.png",
            GAME_UI + "Preview_Ctrl_BottomBtn.png",
            GAME_UI + "Preview_Ctrl_Swipe.png"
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

    [MenuItem("Tools/CollectJellies UI/8. Polish Title Loading & Lobby Remaining UI")]
    public static void PolishRemainingUI()
    {
        Font jua = AssetDatabase.LoadAssetAtPath<Font>(FONT_PATH);
        Sprite spLoadingBG = Load(GEN_LOBBY + "BG_Lobby_Stage.png");
        Sprite spGaugeTrack = Load(CJ_UI + "Gauge_Track.png");
        Sprite spGaugeFill = Load(CJ_UI + "Gauge_Fill.png");
        Sprite spBtnYellow = Load(CJ_UI + "Btn_Yellow.png");
        Sprite spBtnLavender = Load(CJ_UI + "Btn_Lavender.png");
        Sprite spPrevThree = Load(GAME_UI + "Preview_Ctrl_ThreeSplit.png");
        Sprite spPrevBottom = Load(GAME_UI + "Preview_Ctrl_BottomBtn.png");
        Sprite spPrevSwipe = Load(GAME_UI + "Preview_Ctrl_Swipe.png");

        // ------------------------------------------------------------------
        // 1. 00_Tilte.unity LoadingWindow 스프라이트 적용
        // ------------------------------------------------------------------
        Scene titleScene = EditorSceneManager.GetSceneByPath(TITLE_SCENE);
        bool openedTitle = false;
        if (!titleScene.isLoaded)
        {
            titleScene = EditorSceneManager.OpenScene(TITLE_SCENE, OpenSceneMode.Additive);
            openedTitle = true;
        }

        GameObject titleCanvasGO = FindCanvasInScene(titleScene);
        if (titleCanvasGO != null)
        {
            Transform loading = titleCanvasGO.transform.Find("LoadingWindow");
            if (loading != null)
            {
                SetImgNoRaycast(loading.Find("LoadingBG"), spLoadingBG, Image.Type.Simple, Color.white, false);
                SetImgNoRaycast(loading.Find("LoadingGaugeBG"), spGaugeTrack, Image.Type.Sliced, Color.white, false);
                SetImgNoRaycast(loading.Find("LoadingGaugeBG/LoadingGaugeImg"), spGaugeFill, Image.Type.Filled, Color.white, false);
            }
            EditorSceneManager.MarkSceneDirty(titleScene);
            EditorSceneManager.SaveScene(titleScene);
        }
        if (openedTitle) EditorSceneManager.CloseScene(titleScene, true);

        // ------------------------------------------------------------------
        // 2. 01_Lobby.unity 풀스크린 배경 업그레이드 + ControlSelectWindow 연동
        // ------------------------------------------------------------------
        Scene lobbyScene = EditorSceneManager.GetSceneByPath(LOBBY_SCENE);
        bool openedLobby = false;
        if (!lobbyScene.isLoaded)
        {
            lobbyScene = EditorSceneManager.OpenScene(LOBBY_SCENE, OpenSceneMode.Additive);
            openedLobby = true;
        }

        GameObject lobbyCanvasGO = FindCanvasInScene(lobbyScene);
        if (lobbyCanvasGO != null)
        {
            Transform canvas = lobbyCanvasGO.transform;

            // SkinBG, ControlSelectBG, LoadingBG -> AI 파스텔 하늘 배경 적용 & 중복 CJ_SkyFrame 제거
            UpgradeLobbyWindowBG(canvas.Find("SkinWindow/SkinBG"), spLoadingBG);
            UpgradeLobbyWindowBG(canvas.Find("ControlSelectWindow/ControlSelectBG"), spLoadingBG);
            UpgradeLobbyWindowBG(canvas.Find("LoadingWindow/LoadingBG"), spLoadingBG);

            // ControlSelectWindow 프리뷰 카드 내부를 동적 다이어그램 + 설명 텍스트로 정리
            Transform ctrlWin = canvas.Find("ControlSelectWindow");
            Image diagramImg = null;
            Text descTxt = null;
            if (ctrlWin != null)
            {
                Transform card = ctrlWin.Find("ControlPreviewImg/CJ_CardPanel");
                if (card != null)
                {
                    for (int i = card.childCount - 1; i >= 0; i--)
                    {
                        Transform ch = card.GetChild(i);
                        if (ch.name == "Ornament") continue;
                        Object.DestroyImmediate(ch.gameObject);
                    }

                    GameObject diagGO = new GameObject("CJ_ControlPreviewDiagram", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                    diagGO.layer = card.gameObject.layer;
                    diagGO.transform.SetParent(card, false);
                    RectTransform drt = (RectTransform)diagGO.transform;
                    drt.anchorMin = new Vector2(0.06f, 0.25f);
                    drt.anchorMax = new Vector2(0.94f, 0.90f);
                    drt.pivot = new Vector2(0.5f, 0.5f);
                    drt.offsetMin = Vector2.zero;
                    drt.offsetMax = Vector2.zero;
                    drt.localScale = Vector3.one;

                    diagramImg = diagGO.GetComponent<Image>();
                    diagramImg.sprite = spPrevThree;
                    diagramImg.preserveAspect = true;
                    diagramImg.color = Color.white;
                    diagramImg.raycastTarget = false;

                    descTxt = EnsureText(card, "CJ_ControlDescTxt",
                        "화면 좌/우를 터치하여 방향을 전환하고,\n중앙을 터치해 점프하세요!",
                        jua, 40, Color.white, true, TextAnchor.MiddleCenter,
                        new Vector2(0.06f, 0.04f), new Vector2(0.94f, 0.24f));
                }

                // Edit Mode 초기 탭 하이라이트도 기본값(Control1Btn = 화면 3분할)과 일치시킴
                ApplyEditControlTab(ctrlWin.Find("Control1Btn"), spBtnYellow, true);
                ApplyEditControlTab(ctrlWin.Find("Control2Btn"), spBtnLavender, false);
                ApplyEditControlTab(ctrlWin.Find("Control3Btn"), spBtnLavender, false);
            }

            // LobbySceneUI 직렬화 참조 연결
            LobbySceneUI lobbyUI = null;
            foreach (GameObject root in lobbyScene.GetRootGameObjects())
            {
                lobbyUI = root.GetComponentInChildren<LobbySceneUI>(true);
                if (lobbyUI != null) break;
            }
            if (lobbyUI != null)
            {
                SerializedObject so = new SerializedObject(lobbyUI);
                SerializedProperty arrProp = so.FindProperty("_arrControlPreviewSprite");
                if (arrProp != null)
                {
                    arrProp.arraySize = 3;
                    arrProp.GetArrayElementAtIndex(0).objectReferenceValue = spPrevThree;
                    arrProp.GetArrayElementAtIndex(1).objectReferenceValue = spPrevBottom;
                    arrProp.GetArrayElementAtIndex(2).objectReferenceValue = spPrevSwipe;
                }
                SetObjProp(so, "_controlTabSelectedSprite", spBtnYellow);
                SetObjProp(so, "_controlTabNormalSprite", spBtnLavender);
                SetObjProp(so, "_controlPreviewDiagramImg", diagramImg);
                SetObjProp(so, "_controlDescTxt", descTxt);
                so.ApplyModifiedProperties();
                EditorUtility.SetDirty(lobbyUI);
            }

            EditorSceneManager.MarkSceneDirty(lobbyScene);
            EditorSceneManager.SaveScene(lobbyScene);
        }
        if (openedLobby) EditorSceneManager.CloseScene(lobbyScene, true);

        // ------------------------------------------------------------------
        // 3. Atlas_GameUI (프리뷰 3종 추가) 및 Atlas_CollectJelliesUI(교체 4종 반영) 전체 재패킹
        // ------------------------------------------------------------------
        CreateGameUIAtlas();
        AssetDatabase.SaveAssets();

        Debug.Log("[GameSceneUIBuilder] 00_Tilte 로딩창 + 01_Lobby 배경/조작법 선택 UI + SpriteAtlas 재패킹 및 저장 완료!");
    }

    private static GameObject FindCanvasInScene(Scene scene)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == "Canvas") return root;
            Canvas c = root.GetComponentInChildren<Canvas>(true);
            if (c != null) return c.gameObject;
        }
        return null;
    }

    private static void SetImgNoRaycast(Transform t, Sprite sp, Image.Type type, Color col, bool preserveAspect)
    {
        if (t == null) return;
        Image img = t.GetComponent<Image>();
        if (img == null) return;
        img.sprite = sp;
        img.type = type;
        img.color = col;
        img.preserveAspect = preserveAspect;
        img.raycastTarget = false;
        EditorUtility.SetDirty(img);
    }

    private static void UpgradeLobbyWindowBG(Transform bg, Sprite sp)
    {
        if (bg == null) return;
        SetImgNoRaycast(bg, sp, Image.Type.Simple, Color.white, false);
        Transform skyFrame = bg.Find("CJ_SkyFrame");
        if (skyFrame != null)
        {
            Object.DestroyImmediate(skyFrame.gameObject);
        }
    }

    private static void ApplyEditControlTab(Transform btnT, Sprite sp, bool selected)
    {
        if (btnT == null) return;
        Button btn = btnT.GetComponent<Button>();
        if (btn == null) return;
        Image pill = btn.targetGraphic as Image;
        if (pill == null || pill.gameObject == btn.gameObject) return;
        if (sp != null) pill.sprite = sp;
        pill.color = selected ? Color.white : new Color(0.92f, 0.90f, 0.98f, 0.96f);
        pill.transform.localScale = selected ? new Vector3(1.03f, 1.03f, 1f) : new Vector3(0.96f, 0.96f, 1f);
        EditorUtility.SetDirty(pill);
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

    [MenuItem("Tools/CollectJellies UI/9. Add Control Option to SettingPopups")]
    public static void AddControlOptionToSettingPopups()
    {
        Font jua = AssetDatabase.LoadAssetAtPath<Font>(FONT_PATH);
        Sprite spBtnYellow = Load(CJ_UI + "Btn_Yellow.png");
        Sprite spBtnLavender = Load(CJ_UI + "Btn_Lavender.png");

        // ------------------------------------------------------------------
        // 1. 01_Lobby.unity SettingPopup -> "조작 방식" + "변경" 버튼 생성 및 연동
        // ------------------------------------------------------------------
        Scene lobbyScene = EditorSceneManager.GetSceneByPath(LOBBY_SCENE);
        bool openedLobby = false;
        if (!lobbyScene.isLoaded)
        {
            lobbyScene = EditorSceneManager.OpenScene(LOBBY_SCENE, OpenSceneMode.Additive);
            openedLobby = true;
        }

        GameObject lobbyCanvasGO = FindCanvasInScene(lobbyScene);
        if (lobbyCanvasGO != null)
        {
            Transform settingBG = lobbyCanvasGO.transform.Find("SettingPopup/SettingPopupBG");
            if (settingBG != null)
            {
                EnsureText(settingBG, "CJ_ControlModeTitleTxt", "조작 방식", jua, 48, Ink, false, TextAnchor.MiddleLeft,
                    new Vector2(0.13f, 0.292f), new Vector2(0.55f, 0.342f));
                Text curModeTxt = EnsureText(settingBG, "CJ_ControlModeCurTxt", "현재: 화면 3분할", jua, 32, SubInk, false, TextAnchor.MiddleLeft,
                    new Vector2(0.13f, 0.252f), new Vector2(0.55f, 0.292f));

                Transform oldBtn = settingBG.Find("ControlChangeBtn");
                if (oldBtn != null) Object.DestroyImmediate(oldBtn.gameObject);

                GameObject btnGO = new GameObject("ControlChangeBtn", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                btnGO.layer = settingBG.gameObject.layer;
                btnGO.transform.SetParent(settingBG, false);
                RectTransform brt = (RectTransform)btnGO.transform;
                brt.anchorMin = new Vector2(0.56f, 0.256f);
                brt.anchorMax = new Vector2(0.87f, 0.338f);
                brt.pivot = new Vector2(0.5f, 0.5f);
                brt.offsetMin = Vector2.zero;
                brt.offsetMax = Vector2.zero;
                brt.localScale = Vector3.one;

                Image btnImg = btnGO.GetComponent<Image>();
                btnImg.sprite = spBtnYellow;
                btnImg.type = Image.Type.Sliced;
                btnImg.color = Color.white;
                btnImg.raycastTarget = true;

                Button btn = btnGO.GetComponent<Button>();
                btn.targetGraphic = btnImg;

                EnsureText(btnGO.transform, "Label", "변경", jua, 46, Ink, false, TextAnchor.MiddleCenter);

                LobbySceneUI lobbyUI = null;
                foreach (GameObject root in lobbyScene.GetRootGameObjects())
                {
                    lobbyUI = root.GetComponentInChildren<LobbySceneUI>(true);
                    if (lobbyUI != null) break;
                }
                if (lobbyUI != null)
                {
                    SerializedObject so = new SerializedObject(lobbyUI);
                    SetObjProp(so, "_controlChangeBtnImg", btnImg);
                    SetObjProp(so, "_controlChangeBtn", btn);
                    SetObjProp(so, "_settingCurControlTxt", curModeTxt);
                    so.ApplyModifiedProperties();
                    EditorUtility.SetDirty(lobbyUI);
                }
            }

            EditorSceneManager.MarkSceneDirty(lobbyScene);
            EditorSceneManager.SaveScene(lobbyScene);
        }
        if (openedLobby) EditorSceneManager.CloseScene(lobbyScene, true);

        // ------------------------------------------------------------------
        // 2. 02_Game.unity SettingPopup -> 인게임 즉시 조작법 전환 3버튼 추가 및 연동
        // ------------------------------------------------------------------
        Scene gameScene = EditorSceneManager.GetSceneByPath(GAME_SCENE);
        bool openedGame = false;
        if (!gameScene.isLoaded)
        {
            gameScene = EditorSceneManager.OpenScene(GAME_SCENE, OpenSceneMode.Additive);
            openedGame = true;
        }

        GameObject gameCanvasGO = FindCanvasInScene(gameScene);
        if (gameCanvasGO != null)
        {
            Transform settingBG = gameCanvasGO.transform.Find("SettingPopup/SettingPopupBG");
            if (settingBG != null)
            {
                Transform oldRow = settingBG.Find("CJ_InGameControlRow");
                if (oldRow != null) Object.DestroyImmediate(oldRow.gameObject);

                GameObject row = new GameObject("CJ_InGameControlRow", typeof(RectTransform));
                row.layer = settingBG.gameObject.layer;
                row.transform.SetParent(settingBG, false);
                RectTransform rrt = (RectTransform)row.transform;
                rrt.anchorMin = new Vector2(0.08f, 0.205f);
                rrt.anchorMax = new Vector2(0.92f, 0.298f);
                rrt.pivot = new Vector2(0.5f, 0.5f);
                rrt.offsetMin = Vector2.zero;
                rrt.offsetMax = Vector2.zero;
                rrt.localScale = Vector3.one;

                EnsureText(row.transform, "CJ_CtrlLabel", "조작", jua, 36, Ink, false, TextAnchor.MiddleLeft,
                    new Vector2(0.00f, 0.05f), new Vector2(0.16f, 0.95f));

                string[] names = { "CtrlBtn_ThreeSplit", "CtrlBtn_BottomBtn", "CtrlBtn_Swipe" };
                string[] labels = { "3분할", "버튼", "스와이프" };
                float[] xMins = { 0.17f, 0.455f, 0.74f };
                float[] xMaxs = { 0.435f, 0.72f, 1.00f };
                Button[] ctrlBtns = new Button[3];

                for (int i = 0; i < 3; i++)
                {
                    GameObject bGO = new GameObject(names[i], typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                    bGO.layer = row.layer;
                    bGO.transform.SetParent(row.transform, false);
                    RectTransform rt = (RectTransform)bGO.transform;
                    rt.anchorMin = new Vector2(xMins[i], 0.06f);
                    rt.anchorMax = new Vector2(xMaxs[i], 0.94f);
                    rt.pivot = new Vector2(0.5f, 0.5f);
                    rt.offsetMin = Vector2.zero;
                    rt.offsetMax = Vector2.zero;
                    rt.localScale = Vector3.one;

                    Image img = bGO.GetComponent<Image>();
                    img.sprite = (i == 0) ? spBtnYellow : spBtnLavender;
                    img.type = Image.Type.Sliced;
                    img.color = Color.white;
                    img.raycastTarget = true;

                    Button b = bGO.GetComponent<Button>();
                    b.targetGraphic = img;
                    ctrlBtns[i] = b;

                    EnsureText(bGO.transform, "Label", labels[i], jua, 30, Ink, false, TextAnchor.MiddleCenter);
                }

                GameSceneUI gameUI = null;
                foreach (GameObject root in gameScene.GetRootGameObjects())
                {
                    gameUI = root.GetComponentInChildren<GameSceneUI>(true);
                    if (gameUI != null) break;
                }
                if (gameUI != null)
                {
                    SerializedObject so = new SerializedObject(gameUI);
                    SerializedProperty arrProp = so.FindProperty("_arrSettingControlBtn");
                    if (arrProp != null)
                    {
                        arrProp.arraySize = 3;
                        for (int i = 0; i < 3; i++)
                        {
                            arrProp.GetArrayElementAtIndex(i).objectReferenceValue = ctrlBtns[i];
                        }
                    }
                    SetObjProp(so, "_settingCtrlSelectedSprite", spBtnYellow);
                    SetObjProp(so, "_settingCtrlNormalSprite", spBtnLavender);
                    so.ApplyModifiedProperties();
                    EditorUtility.SetDirty(gameUI);
                }
            }

            EditorSceneManager.MarkSceneDirty(gameScene);
            EditorSceneManager.SaveScene(gameScene);
        }
        if (openedGame) EditorSceneManager.CloseScene(gameScene, true);

        AssetDatabase.SaveAssets();
        Debug.Log("[GameSceneUIBuilder] 01_Lobby 및 02_Game 설정 팝업에 조작 방식 변경 UI 추가 및 연동 완료!");
    }

    [MenuItem("Tools/CollectJellies UI/10. Setup Half-Star FillAmount on Clear & Fail Popups")]
    public static void SetupHalfStarFillPopups()
    {
        Sprite spStarGold = Load(CJ_UI + "Star_Gold.png");
        Sprite spStarEmpty = Load(CJ_UI + "Star_Empty.png");

        Scene gameScene = EditorSceneManager.GetSceneByPath(GAME_SCENE);
        bool openedGame = false;
        if (!gameScene.isLoaded)
        {
            gameScene = EditorSceneManager.OpenScene(GAME_SCENE, OpenSceneMode.Additive);
            openedGame = true;
        }

        GameObject gameCanvasGO = FindCanvasInScene(gameScene);
        if (gameCanvasGO == null)
        {
            Debug.LogError("[GameSceneUIBuilder] 02_Game 씬에서 Canvas를 찾을 수 없습니다.");
            if (openedGame) EditorSceneManager.CloseScene(gameScene, true);
            return;
        }

        Transform canvas = gameCanvasGO.transform;

        // ------------------------------------------------------------------
        // 1. ClearResultPopup 상단 별 3개 -> Star_Empty(배경) + CJ_StarFill(Star_Gold Filled Horizontal)
        // ------------------------------------------------------------------
        Image[] clearStarFills = new Image[3];
        Transform clearStars = canvas.Find("ClearResultPopup/ClearStarsGroup");
        if (clearStars != null)
        {
            string[] clearNames = { "Star1Img", "Star2Img", "Star3Img" };
            for (int i = 0; i < 3; i++)
            {
                Transform starSlot = clearStars.Find(clearNames[i]);
                if (starSlot == null) continue;
                SetImgNoRaycast(starSlot, spStarEmpty, Image.Type.Simple, Color.white, true);
                clearStarFills[i] = CreateStarFillOverlay(starSlot, spStarGold, 1f);
            }
        }

        // ------------------------------------------------------------------
        // 2. FailResultPopup 위쪽 카드(FailScoreBG) -> 기존 점수 텍스트 제거 후 별 3개 배치
        // ------------------------------------------------------------------
        Image[] failStarFills = new Image[3];
        Transform failScoreBG = canvas.Find("FailResultPopup/FailScoreBG");
        if (failScoreBG != null)
        {
            Transform oldHeader = failScoreBG.Find("CJ_ScoreHeader");
            if (oldHeader != null) Object.DestroyImmediate(oldHeader.gameObject);

            Transform failScoreImg = failScoreBG.Find("FailScoreImg");
            if (failScoreImg != null)
            {
                HidePlaceholderImg(failScoreImg);
                Transform oldTxt = failScoreImg.Find("CJ_FailScoreTxt");
                if (oldTxt != null) Object.DestroyImmediate(oldTxt.gameObject);
            }

            Transform oldGroup = failScoreBG.Find("CJ_FailStarsGroup");
            if (oldGroup != null) Object.DestroyImmediate(oldGroup.gameObject);

            GameObject groupGO = new GameObject("CJ_FailStarsGroup", typeof(RectTransform));
            groupGO.layer = failScoreBG.gameObject.layer;
            groupGO.transform.SetParent(failScoreBG, false);
            RectTransform grt = (RectTransform)groupGO.transform;
            grt.anchorMin = new Vector2(0.08f, 0.12f);
            grt.anchorMax = new Vector2(0.92f, 0.88f);
            grt.pivot = new Vector2(0.5f, 0.5f);
            grt.offsetMin = Vector2.zero;
            grt.offsetMax = Vector2.zero;
            grt.localScale = Vector3.one;

            float[] xMins = { 0.02f, 0.35f, 0.68f };
            float[] xMaxs = { 0.32f, 0.65f, 0.98f };

            for (int i = 0; i < 3; i++)
            {
                GameObject slotGO = new GameObject($"FailStar{i + 1}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                slotGO.layer = groupGO.layer;
                slotGO.transform.SetParent(groupGO.transform, false);
                RectTransform srt = (RectTransform)slotGO.transform;
                srt.anchorMin = new Vector2(xMins[i], 0.06f);
                srt.anchorMax = new Vector2(xMaxs[i], 0.94f);
                srt.pivot = new Vector2(0.5f, 0.5f);
                srt.offsetMin = Vector2.zero;
                srt.offsetMax = Vector2.zero;
                srt.localScale = Vector3.one;

                Image baseImg = slotGO.GetComponent<Image>();
                baseImg.sprite = spStarEmpty;
                baseImg.type = Image.Type.Simple;
                baseImg.color = Color.white;
                baseImg.preserveAspect = true;
                baseImg.raycastTarget = false;

                failStarFills[i] = CreateStarFillOverlay(slotGO.transform, spStarGold, 0f);
            }
        }

        // ------------------------------------------------------------------
        // 3. GameSceneUI 직렬화 참조 연결
        // ------------------------------------------------------------------
        GameSceneUI gameUI = null;
        foreach (GameObject root in gameScene.GetRootGameObjects())
        {
            gameUI = root.GetComponentInChildren<GameSceneUI>(true);
            if (gameUI != null) break;
        }
        if (gameUI != null)
        {
            SerializedObject so = new SerializedObject(gameUI);
            SetObjProp(so, "_failScoreTxt", null);

            SerializedProperty clearArr = so.FindProperty("_arrClearStarFillImg");
            if (clearArr != null)
            {
                clearArr.arraySize = 3;
                for (int i = 0; i < 3; i++) clearArr.GetArrayElementAtIndex(i).objectReferenceValue = clearStarFills[i];
            }

            SerializedProperty failArr = so.FindProperty("_arrFailStarFillImg");
            if (failArr != null)
            {
                failArr.arraySize = 3;
                for (int i = 0; i < 3; i++) failArr.GetArrayElementAtIndex(i).objectReferenceValue = failStarFills[i];
            }

            SerializedProperty targetProp = so.FindProperty("_jelliesForThreeStars");
            if (targetProp != null && targetProp.intValue <= 0)
            {
                targetProp.intValue = 6;
            }

            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(gameUI);
        }

        EditorSceneManager.MarkSceneDirty(gameScene);
        EditorSceneManager.SaveScene(gameScene);
        if (openedGame) EditorSceneManager.CloseScene(gameScene, true);

        AssetDatabase.SaveAssets();
        Debug.Log("[GameSceneUIBuilder] 02_Game 실패창 위쪽 카드(별 3개) 및 클리어창 상단 별 3개 반칸 FillAmount 적용 및 저장 완료!");
    }

    private static Image CreateStarFillOverlay(Transform starSlot, Sprite spStarGold, float initialFill)
    {
        Transform existing = starSlot.Find("CJ_StarFill");
        if (existing != null) Object.DestroyImmediate(existing.gameObject);

        GameObject fillGO = new GameObject("CJ_StarFill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        fillGO.layer = starSlot.gameObject.layer;
        fillGO.transform.SetParent(starSlot, false);
        RectTransform frt = (RectTransform)fillGO.transform;
        // Star_Empty 외곽 그림자 여백과 정확히 겹치도록 1.5% 중앙 정렬 인셋 적용
        frt.anchorMin = new Vector2(0.015f, 0.015f);
        frt.anchorMax = new Vector2(0.985f, 0.985f);
        frt.pivot = new Vector2(0.5f, 0.5f);
        frt.offsetMin = Vector2.zero;
        frt.offsetMax = Vector2.zero;
        frt.localScale = Vector3.one;

        Image fillImg = fillGO.GetComponent<Image>();
        fillImg.sprite = spStarGold;
        fillImg.type = Image.Type.Filled;
        fillImg.fillMethod = Image.FillMethod.Horizontal;
        fillImg.fillOrigin = (int)Image.OriginHorizontal.Left;
        fillImg.fillAmount = initialFill;
        fillImg.color = Color.white;
        fillImg.preserveAspect = true;
        fillImg.raycastTarget = false;
        return fillImg;
    }
}
