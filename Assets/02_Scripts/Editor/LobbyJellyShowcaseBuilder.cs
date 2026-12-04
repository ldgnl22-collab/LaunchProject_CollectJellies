using System.IO;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

/// <summary>
/// 01_Lobby 씬에 3D 젤리 쇼케이스(RenderTexture + Cinemachine 로비/스킨 카메라 + 조명)를 자동 세팅하는 에디터 툴.
/// 메뉴: Tools > CollectJellies UI > 3. Setup Lobby 3D Jelly Showcase
/// </summary>
public static class LobbyJellyShowcaseBuilder
{
    private const string RT_PATH = "Assets/04_Arts/00_Image/Generated_UI/LobbyJellyPreviewRT.renderTexture";
    private const string JELLY_PREFAB_DIR = "Assets/03_Prefabs/ChouChou1008/Jelly/";
    private const string UI_SPRITE_DIR = "Assets/04_Arts/00_Image/CollectJelliesUI/";
    private const string STAGE_NAME = "LobbyJellyStage";
    private const string RAW_VIEW_NAME = "CJ_Jelly3DView";

    private static readonly string[] SkinPrefabNames =
    {
        "Slime_Blue",
        "Slime_Yellow",
        "Slime_Mint",
        "Slime_Pink",
        "Slime_Purple",
        "Slime_Gray",
        "Slime_Gold",
        "Jelly_Galaxy",
        "Slime_Sky"
    };

    [MenuItem("Tools/CollectJellies UI/3. Setup Lobby 3D Jelly Showcase")]
    public static void SetupLobby3DShowcase()
    {
        GameObject canvasGO = GameObject.Find("Canvas");
        if (canvasGO == null || canvasGO.transform.Find("LobbyWindow") == null)
        {
            Debug.LogError("[LobbyJellyShowcaseBuilder] 01_Lobby 씬이 열려 있지 않거나 Canvas/LobbyWindow를 찾을 수 없습니다.");
            return;
        }

        int showcaseLayer = EnsureLayer(LobbyJellyShowcase.ShowcaseLayerName);
        if (showcaseLayer < 0)
        {
            Debug.LogError("[LobbyJellyShowcaseBuilder] 빈 레이어를 찾을 수 없어 'LobbyShowcase' 레이어를 생성하지 못했습니다.");
            return;
        }

        // 메인 카메라가 쇼케이스 레이어를 찍지 않도록 제외
        if (Camera.main != null)
        {
            Undo.RecordObject(Camera.main, "Exclude LobbyShowcase from Main Camera");
            Camera.main.cullingMask &= ~(1 << showcaseLayer);
        }

        RenderTexture rt = CreateOrLoadRenderTexture();

        // 기존 LobbyJellyStage 제거 후 깔끔히 재생성
        GameObject existingStage = GameObject.Find(STAGE_NAME);
        if (existingStage != null)
        {
            Undo.DestroyObjectImmediate(existingStage);
        }

        GameObject stageRoot = new GameObject(STAGE_NAME);
        Undo.RegisterCreatedObjectUndo(stageRoot, "Create LobbyJellyStage");
        Vector3 stageOrigin = new Vector3(0f, -200f, 0f);
        stageRoot.transform.position = stageOrigin;
        stageRoot.layer = showcaseLayer;

        // 1. 스폰 포인트
        GameObject spawnGO = new GameObject("JellySpawnPoint");
        spawnGO.transform.SetParent(stageRoot.transform, false);
        spawnGO.transform.localPosition = Vector3.zero;
        spawnGO.layer = showcaseLayer;

        // 2. 로비 씬 조명 세팅: 기존 역광 Directional Light는 비활성화하고 정면 KeyLight를 Main Sun으로 지정
        foreach (Light sceneLight in Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
        {
            if (sceneLight.type == LightType.Directional && !sceneLight.transform.IsChildOf(stageRoot.transform))
            {
                Undo.RecordObject(sceneLight.gameObject, "Disable Default Backlit Directional Light");
                sceneLight.gameObject.SetActive(false);
            }
        }

        Light keyLight = CreateStageLight(stageRoot.transform, "KeyLight", new Vector3(32f, 165f, 0f), 1.15f, new Color(1f, 0.99f, 0.97f), showcaseLayer, isMainSun: true);
        CreateStageLight(stageRoot.transform, "FillLight", new Vector3(-20f, 25f, 0f), 0.45f, new Color(0.86f, 0.90f, 1f), showcaseLayer, isMainSun: false);

        // 배경(BG_Lobby_Main)과 어울리는 차분한 파스텔 하늘/라벤더/핑크 Ambient 환경광 (과노출 방지)
        RenderSettings.sun = keyLight;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.58f, 0.68f, 0.86f, 1f);
        RenderSettings.ambientEquatorColor = new Color(0.64f, 0.60f, 0.78f, 1f);
        RenderSettings.ambientGroundColor = new Color(0.70f, 0.60f, 0.74f, 1f);
        RenderSettings.ambientIntensity = 0.9f;

        // 3. 쇼케이스 전용 카메라 + CinemachineBrain (투명 RenderTexture 출력)
        GameObject camGO = new GameObject("ShowcaseCamera");
        camGO.transform.SetParent(stageRoot.transform, false);
        camGO.transform.localPosition = new Vector3(0.32f, 0.25f, 3.0f);
        camGO.transform.LookAt(spawnGO.transform.position);
        camGO.layer = showcaseLayer;

        Camera cam = camGO.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0f, 0f, 0f, 0f);
        cam.cullingMask = 1 << showcaseLayer;
        cam.targetTexture = rt;
        cam.fieldOfView = 30f;
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 50f;
        cam.depth = -10f;

        UniversalAdditionalCameraData urpData = camGO.AddComponent<UniversalAdditionalCameraData>();
        urpData.renderPostProcessing = false;
        urpData.antialiasing = AntialiasingMode.None;

        CinemachineBrain brain = camGO.AddComponent<CinemachineBrain>();
        brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, 0.45f);

        // 4. Cinemachine 가상 카메라 2종 (로비 뷰 ↔ 스킨 클로즈업 뷰)
        CinemachineCamera lobbyVCam = CreateVirtualCamera(
            stageRoot.transform,
            "VCam_Lobby",
            spawnGO.transform.position + new Vector3(0.32f, 0.26f, 3.05f),
            spawnGO.transform.position + new Vector3(0f, -0.02f, 0f),
            30f,
            20,
            showcaseLayer
        );

        CinemachineCamera skinVCam = CreateVirtualCamera(
            stageRoot.transform,
            "VCam_Skin",
            spawnGO.transform.position + new Vector3(0f, 0.12f, 2.55f),
            spawnGO.transform.position,
            28f,
            10,
            showcaseLayer
        );

        // 5. 9종 3D 젤리 프리팹 로드
        GameObject[] prefabs = new GameObject[SkinPrefabNames.Length];
        for (int i = 0; i < SkinPrefabNames.Length; i++)
        {
            string prefabPath = JELLY_PREFAB_DIR + SkinPrefabNames[i] + ".prefab";
            prefabs[i] = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefabs[i] == null)
            {
                Debug.LogWarning($"[LobbyJellyShowcaseBuilder] 프리팹을 찾지 못했습니다: {prefabPath}");
            }
        }

        // 6. LobbyBG/CJ_Slime 및 SkinPreviewImg/CJ_Slime에 3D RawImage 뷰 연결 (기존 RectTransform Pivot·Anchor 유지)
        Transform lobbySlime = canvasGO.transform.Find("LobbyWindow/LobbyBG/CJ_Slime");
        RawImage lobbyRaw = AttachRawImageView(lobbySlime, rt, addTapButton: true);

        Transform skinPreviewSlime = canvasGO.transform.Find("SkinWindow/SkinPreviewBG/SkinPreviewImg/CJ_Slime");
        RawImage skinRaw = AttachRawImageView(skinPreviewSlime, rt, addTapButton: true);

        // 7. LobbyJellyShowcase 컴포넌트 세팅 및 0번 스킨 미리보기 스폰
        LobbyJellyShowcase showcase = stageRoot.AddComponent<LobbyJellyShowcase>();
        showcase.ConfigureReferences(
            spawnGO.transform,
            cam,
            rt,
            lobbyVCam,
            skinVCam,
            lobbyRaw,
            skinRaw,
            prefabs
        );

        // 로비/프리뷰 3D 젤리 터치 시 점프 리액션 연결
        WireJumpButton(lobbyRaw, showcase);
        WireJumpButton(skinRaw, showcase);

        showcase.ShowSkin(0, false);
        showcase.SetViewMode(false);
        cam.Render();

        // 8. LobbySceneUI에 쇼케이스 및 슬롯 선택 스프라이트 연결
        LobbySceneUI lobbyUI = Object.FindFirstObjectByType<LobbySceneUI>();
        if (lobbyUI != null)
        {
            SerializedObject so = new SerializedObject(lobbyUI);
            SerializedProperty propShowcase = so.FindProperty("_jellyShowcase");
            if (propShowcase != null) propShowcase.objectReferenceValue = showcase;

            Sprite normalSp = AssetDatabase.LoadAssetAtPath<Sprite>(UI_SPRITE_DIR + "Slot.png");
            Sprite selectedSp = AssetDatabase.LoadAssetAtPath<Sprite>(UI_SPRITE_DIR + "Slot_Selected.png");
            SerializedProperty propNormal = so.FindProperty("_skinSlotNormalSprite");
            SerializedProperty propSelected = so.FindProperty("_skinSlotSelectedSprite");
            if (propNormal != null && normalSp != null) propNormal.objectReferenceValue = normalSp;
            if (propSelected != null && selectedSp != null) propSelected.objectReferenceValue = selectedSp;

            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(lobbyUI);
        }

        EditorUtility.SetDirty(stageRoot);
        EditorSceneManager.MarkSceneDirty(canvasGO.scene);
        EditorSceneManager.SaveScene(canvasGO.scene);
        AssetDatabase.SaveAssets();

        Debug.Log("[LobbyJellyShowcaseBuilder] 01_Lobby 3D 젤리 쇼케이스(RenderTexture + Cinemachine) 세팅 및 저장 완료!");
    }

    private static int EnsureLayer(string layerName)
    {
        int existing = LayerMask.NameToLayer(layerName);
        if (existing >= 0) return existing;

        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty layersProp = tagManager.FindProperty("layers");
        for (int i = 8; i < layersProp.arraySize; i++)
        {
            SerializedProperty sp = layersProp.GetArrayElementAtIndex(i);
            if (string.IsNullOrEmpty(sp.stringValue))
            {
                sp.stringValue = layerName;
                tagManager.ApplyModifiedProperties();
                AssetDatabase.SaveAssets();
                return i;
            }
        }
        return -1;
    }

    private static RenderTexture CreateOrLoadRenderTexture()
    {
        string dir = Path.GetDirectoryName(RT_PATH);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }

        RenderTexture rt = AssetDatabase.LoadAssetAtPath<RenderTexture>(RT_PATH);
        if (rt == null)
        {
            rt = new RenderTexture(1024, 1024, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 4;
            rt.name = "LobbyJellyPreviewRT";
            rt.Create();
            AssetDatabase.CreateAsset(rt, RT_PATH);
            AssetDatabase.SaveAssets();
        }
        return rt;
    }

    private static Light CreateStageLight(Transform parent, string name, Vector3 euler, float intensity, Color color, int layer, bool isMainSun)
    {
        GameObject lightGO = new GameObject(name);
        lightGO.transform.SetParent(parent, false);
        lightGO.transform.localRotation = Quaternion.Euler(euler);
        lightGO.layer = layer;

        Light l = lightGO.AddComponent<Light>();
        l.type = LightType.Directional;
        l.intensity = intensity;
        l.color = color;
        l.shadows = LightShadows.None;
        // URP Main Light(GetMainLight)는 전체 마스크로 두어야 확실히 바인딩됨
        l.cullingMask = isMainSun ? ~0 : (1 << layer);
        return l;
    }

    private static CinemachineCamera CreateVirtualCamera(
        Transform parent,
        string name,
        Vector3 worldPos,
        Vector3 lookTarget,
        float fov,
        int priority,
        int layer)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = worldPos;
        go.transform.LookAt(lookTarget);
        go.layer = layer;

        CinemachineCamera vcam = go.AddComponent<CinemachineCamera>();
        vcam.Priority = priority;
        vcam.Lens.FieldOfView = fov;
        vcam.Lens.NearClipPlane = 0.1f;
        vcam.Lens.FarClipPlane = 50f;
        return vcam;
    }

    private static RawImage AttachRawImageView(Transform parentSlime, RenderTexture rt, bool addTapButton)
    {
        if (parentSlime == null) return null;

        // 기존 2D Image 컴포넌트만 비활성화 (RectTransform Anchor/Pivot 그대로 유지!)
        Image oldImg = parentSlime.GetComponent<Image>();
        if (oldImg != null)
        {
            Undo.RecordObject(oldImg, "Disable 2D Slime Image");
            oldImg.enabled = false;
        }

        // 기존 3D 뷰 자식이 있으면 재사용 또는 재생성
        Transform existing = parentSlime.Find(RAW_VIEW_NAME);
        if (existing != null)
        {
            Undo.DestroyObjectImmediate(existing.gameObject);
        }

        GameObject viewGO = new GameObject(RAW_VIEW_NAME, typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage), typeof(AspectRatioFitter));
        Undo.RegisterCreatedObjectUndo(viewGO, "Create CJ_Jelly3DView");
        viewGO.layer = parentSlime.gameObject.layer;
        viewGO.transform.SetParent(parentSlime, false);

        RectTransform rtView = (RectTransform)viewGO.transform;
        rtView.anchorMin = Vector2.zero;
        rtView.anchorMax = Vector2.one;
        rtView.pivot = new Vector2(0.5f, 0.5f);
        rtView.anchoredPosition = Vector2.zero;
        rtView.sizeDelta = Vector2.zero;
        rtView.localScale = Vector3.one;

        RawImage raw = viewGO.GetComponent<RawImage>();
        raw.texture = rt;
        raw.color = Color.white;
        raw.raycastTarget = addTapButton;

        AspectRatioFitter fitter = viewGO.GetComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        fitter.aspectRatio = 1f;

        if (addTapButton)
        {
            Button btn = viewGO.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            btn.targetGraphic = raw;
        }

        return raw;
    }

    private static void WireJumpButton(RawImage rawImg, LobbyJellyShowcase showcase)
    {
        if (rawImg == null || showcase == null) return;
        Button btn = rawImg.GetComponent<Button>();
        if (btn == null) return;

        while (btn.onClick.GetPersistentEventCount() > 0)
        {
            UnityEventTools.RemovePersistentListener(btn.onClick, 0);
        }
        UnityEventTools.AddPersistentListener(btn.onClick, showcase.PlayJumpReaction);
    }

    private static readonly string[] SkinJellyIconFiles =
    {
        "Slime_Blue.png",
        "Slime_Yellow.png",
        "Slime_Mint.png",
        "Slime_Pink.png",
        "Slime_Purple.png",
        "Slime_Gray.png",
        "Slime_Gold.png",
        "Jelly_Galaxy.png",
        "Slime_Sky.png"
    };

    [MenuItem("Tools/CollectJellies UI/4. Fix SkinWindow Layout & Icons")]
    public static void FixSkinWindowLayoutAndIcons()
    {
        GameObject canvasGO = GameObject.Find("Canvas");
        if (canvasGO == null)
        {
            Debug.LogError("[LobbyJellyShowcaseBuilder] Canvas를 찾을 수 없습니다.");
            return;
        }

        Transform skinWindow = canvasGO.transform.Find("SkinWindow");
        if (skinWindow == null)
        {
            Debug.LogError("[LobbyJellyShowcaseBuilder] Canvas/SkinWindow를 찾을 수 없습니다.");
            return;
        }

        // 1. SkinScroll 좌우 대칭 Anchor + 중앙 Pivot 설정 (화면 밖 이탈 방지)
        Transform skinScroll = skinWindow.Find("SkinScroll");
        if (skinScroll != null)
        {
            RectTransform srt = (RectTransform)skinScroll;
            Undo.RecordObject(srt, "Fix SkinScroll RectTransform");
            srt.anchorMin = new Vector2(0.04f, 0.08f);
            srt.anchorMax = new Vector2(0.96f, 0.605f);
            srt.pivot = new Vector2(0.5f, 0.5f);
            srt.anchoredPosition = Vector2.zero;
            srt.sizeDelta = Vector2.zero;
            srt.localScale = Vector3.one;

            Transform viewport = skinScroll.Find("Viewport");
            if (viewport != null)
            {
                RectTransform vrt = (RectTransform)viewport;
                Undo.RecordObject(vrt, "Fix SkinScroll Viewport");
                vrt.anchorMin = Vector2.zero;
                vrt.anchorMax = Vector2.one;
                vrt.pivot = new Vector2(0.5f, 0.5f);
                vrt.anchoredPosition = Vector2.zero;
                vrt.sizeDelta = Vector2.zero;

                Transform content = viewport.Find("Content");
                if (content != null)
                {
                    RectTransform crt = (RectTransform)content;
                    Undo.RecordObject(crt, "Fix SkinScroll Content");
                    crt.anchorMin = new Vector2(0f, 1f);
                    crt.anchorMax = new Vector2(1f, 1f);
                    crt.pivot = new Vector2(0.5f, 1f);
                    crt.anchoredPosition = Vector2.zero;

                    // 반응형 3열 그리드 피터 부착 및 즉시 계산
                    ResponsiveGridFitter fitter = content.GetComponent<ResponsiveGridFitter>();
                    if (fitter == null)
                    {
                        fitter = Undo.AddComponent<ResponsiveGridFitter>(content.gameObject);
                    }

                    Sprite slotMaskSprite = AssetDatabase.LoadAssetAtPath<Sprite>(UI_SPRITE_DIR + "Slot.png");
                    const string jellyIconDir = "Assets/04_Arts/00_Image/ChouChou1008/JellyIcon/";

                    int slotIdx = 0;
                    for (int i = 0; i < content.childCount; i++)
                    {
                        Transform slot = content.GetChild(i);
                        if (!slot.name.StartsWith("SkinSlot")) continue;

                        RectTransform slotRt = (RectTransform)slot;
                        Undo.RecordObject(slotRt, "Fix SkinSlot Pivot");
                        slotRt.pivot = new Vector2(0.5f, 0.5f);

                        // 3D 젤리 아이콘으로 교체 + 비율 유지
                        Transform cjSlot = slot.Find("CJ_SkinSlot_Selected") ?? slot.Find("CJ_SkinSlot");
                        if (cjSlot != null)
                        {
                            RectTransform cjRt = (RectTransform)cjSlot;
                            Undo.RecordObject(cjRt, "Fix CJ_SkinSlot Stretch");
                            cjRt.anchorMin = Vector2.zero;
                            cjRt.anchorMax = Vector2.one;
                            cjRt.pivot = new Vector2(0.5f, 0.5f);
                            cjRt.offsetMin = Vector2.zero;
                            cjRt.offsetMax = Vector2.zero;

                            Transform iconT = cjSlot.Find("Icon");
                            if (iconT != null && slotIdx < SkinJellyIconFiles.Length)
                            {
                                Sprite jellySp = AssetDatabase.LoadAssetAtPath<Sprite>(jellyIconDir + SkinJellyIconFiles[slotIdx]);
                                Image iconImg = iconT.GetComponent<Image>();
                                if (iconImg != null && jellySp != null)
                                {
                                    Undo.RecordObject(iconImg, "Update Skin Slot Jelly Icon");
                                    iconImg.sprite = jellySp;
                                    iconImg.preserveAspect = true;
                                    iconImg.color = Color.white;
                                }

                                RectTransform irt = (RectTransform)iconT;
                                Undo.RecordObject(irt, "Fix Skin Icon Rect");
                                irt.anchorMin = new Vector2(0.14f, 0.30f);
                                irt.anchorMax = new Vector2(0.86f, 0.88f);
                                irt.pivot = new Vector2(0.5f, 0.5f);
                                irt.offsetMin = Vector2.zero;
                                irt.offsetMax = Vector2.zero;
                            }
                        }

                        // 잠금 오버레이를 사각형에서 둥근 슬롯 모양으로 정리
                        Transform locked = slot.Find("LockedImg");
                        if (locked != null)
                        {
                            RectTransform lrt = (RectTransform)locked;
                            Undo.RecordObject(lrt, "Fix LockedImg Rect");
                            lrt.anchorMin = Vector2.zero;
                            lrt.anchorMax = Vector2.one;
                            lrt.pivot = new Vector2(0.5f, 0.5f);
                            lrt.offsetMin = Vector2.zero;
                            lrt.offsetMax = Vector2.zero;

                            Image lockBg = locked.GetComponent<Image>();
                            if (lockBg != null && slotMaskSprite != null)
                            {
                                Undo.RecordObject(lockBg, "Fix LockedImg Rounded Sprite");
                                lockBg.sprite = slotMaskSprite;
                                lockBg.type = Image.Type.Simple;
                                lockBg.color = new Color(0.14f, 0.09f, 0.32f, 0.42f);
                            }

                            Transform lockIcon = locked.Find("CJ_Icon_Lock");
                            if (lockIcon != null)
                            {
                                RectTransform lirt = (RectTransform)lockIcon;
                                Undo.RecordObject(lirt, "Fix Lock Icon Center");
                                lirt.anchorMin = new Vector2(0.32f, 0.34f);
                                lirt.anchorMax = new Vector2(0.68f, 0.72f);
                                lirt.pivot = new Vector2(0.5f, 0.5f);
                                lirt.offsetMin = Vector2.zero;
                                lirt.offsetMax = Vector2.zero;
                            }
                        }

                        slotIdx++;
                    }

                    fitter.FitNow();
                    EditorUtility.SetDirty(content.gameObject);
                }
            }
        }

        EditorSceneManager.MarkSceneDirty(canvasGO.scene);
        EditorSceneManager.SaveScene(canvasGO.scene);
        Debug.Log("[LobbyJellyShowcaseBuilder] SkinWindow 3D 젤리 아이콘 교체 + 반응형 3열 Pivot 정렬 + 둥근 잠금 마스크 적용 완료!");
    }

    [MenuItem("Tools/CollectJellies UI/5. Fix StageWindow & Clean Unused Lobby Images")]
    public static void FixStageWindowAndCleanUnused()
    {
        GameObject canvasGO = GameObject.Find("Canvas");
        if (canvasGO == null)
        {
            Debug.LogError("[LobbyJellyShowcaseBuilder] Canvas를 찾을 수 없습니다.");
            return;
        }

        // 1. 상단 모드 버튼 부모 사각 배경 투명 처리
        Transform stageWindow = canvasGO.transform.Find("StageWindow");
        if (stageWindow != null)
        {
            ClearParentImageAlpha(stageWindow.Find("NormalModeBtn"));
            ClearParentImageAlpha(stageWindow.Find("InfiniteModeBtn"));

            // 2. StageItem_1~16 내부 스테이지 정보 카드 구성
            Font juaFont = AssetDatabase.LoadAssetAtPath<Font>("Assets/04_Arts/Fonts/Jua-Regular.ttf");
            Sprite ornamentSp = AssetDatabase.LoadAssetAtPath<Sprite>(UI_SPRITE_DIR + "Ornament_Top.png");
            Sprite plaqueSp = AssetDatabase.LoadAssetAtPath<Sprite>(UI_SPRITE_DIR + "Plaque_Simple.png");
            Sprite castleSp = AssetDatabase.LoadAssetAtPath<Sprite>(UI_SPRITE_DIR + "Castle_Island.png");
            Sprite creamSp = AssetDatabase.LoadAssetAtPath<Sprite>(UI_SPRITE_DIR + "Panel_Cream.png");
            Sprite starEmptySp = AssetDatabase.LoadAssetAtPath<Sprite>(UI_SPRITE_DIR + "Star_Empty.png");
            Sprite starGoldSp = AssetDatabase.LoadAssetAtPath<Sprite>(UI_SPRITE_DIR + "Star_Gold.png");
            Sprite frameCardSp = AssetDatabase.LoadAssetAtPath<Sprite>(UI_SPRITE_DIR + "Frame_Card.png");

            Transform content = stageWindow.Find("StageScroll/Viewport/Content");
            if (content != null)
            {
                HorizontalLayoutGroup hlg = content.GetComponent<HorizontalLayoutGroup>();
                if (hlg != null)
                {
                    Undo.RecordObject(hlg, "Fix StageScroll Layout");
                    hlg.padding = new RectOffset(28, 28, 12, 12);
                    hlg.spacing = 22f;
                    hlg.childAlignment = TextAnchor.MiddleLeft;
                }

                int stageIdx = 0;
                for (int i = 0; i < content.childCount; i++)
                {
                    Transform item = content.GetChild(i);
                    if (!item.name.StartsWith("StageItem_")) continue;

                    int stageNum = stageIdx + 1;
                    bool isFirst = (stageIdx == 0);
                    string themeTitle = stageIdx < 4 ? "기본 스테이지"
                                      : stageIdx < 8 ? "점프 스테이지"
                                      : stageIdx < 12 ? "중력 반전 스테이지"
                                      : "복합 스테이지";
                    string themeDesc = stageIdx < 4 ? "젤리를 모아 골인하세요!"
                                     : stageIdx < 8 ? "점프하여 높은 지형을\n넘어가요!"
                                     : stageIdx < 12 ? "중력을 바꿔 길을\n찾아가세요!"
                                     : "점프와 중력 반전으로\n도전하세요!";
                    Color themeTint = stageIdx < 4 ? Color.white
                                    : stageIdx < 8 ? new Color(0.84f, 0.97f, 1f, 1f)
                                    : stageIdx < 12 ? new Color(0.92f, 0.80f, 1f, 1f)
                                    : new Color(1f, 0.91f, 0.76f, 1f);

                    // 기존 생성분 제거 후 재생성
                    DestroyChildIfExists(item, "CJ_StageDetail");
                    DestroyChildIfExists(item, "CJ_StageCompactNum");

                    // 2-A. 선택 시(확장 520px) 상세 정보 그룹
                    GameObject detailGO = CreateUIObj("CJ_StageDetail", item, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f));
                    detailGO.transform.SetAsFirstSibling();

                    // 상단 장식
                    if (ornamentSp != null)
                    {
                        GameObject orn = CreateUIImage("Ornament", detailGO.transform, ornamentSp, Image.Type.Simple, Color.white,
                            new Vector2(0.18f, 0.92f), new Vector2(0.82f, 1.0f));
                        orn.GetComponent<Image>().preserveAspect = true;
                    }

                    // 스테이지 번호 명패
                    GameObject plaqueGO = CreateUIImage("StagePlaque", detailGO.transform, plaqueSp, Image.Type.Sliced, Color.white,
                        new Vector2(0.12f, 0.80f), new Vector2(0.88f, 0.92f));
                    CreateUIText("StageNumTxt", plaqueGO.transform, $"스테이지 {stageNum}", juaFont, 50, Color.white, true,
                        Vector2.zero, Vector2.one);

                    // 테마 일러스트
                    if (castleSp != null)
                    {
                        GameObject themeGO = CreateUIImage("ThemeIsland", detailGO.transform, castleSp, Image.Type.Simple, themeTint,
                            new Vector2(0.10f, 0.46f), new Vector2(0.90f, 0.78f));
                        themeGO.GetComponent<Image>().preserveAspect = true;
                    }

                    // 설명 크림 패널
                    GameObject infoPanel = CreateUIImage("InfoPanel", detailGO.transform, creamSp, Image.Type.Sliced, Color.white,
                        new Vector2(0.08f, 0.21f), new Vector2(0.92f, 0.44f));
                    Color ink = new Color32(0x2E, 0x26, 0x6B, 0xFF);
                    Color subInk = new Color32(0x4B, 0x3A, 0x8C, 0xFF);
                    CreateUIText("ThemeTitleTxt", infoPanel.transform, themeTitle, juaFont, 38, ink, false,
                        new Vector2(0.06f, 0.54f), new Vector2(0.94f, 0.92f));
                    CreateUIText("ThemeDescTxt", infoPanel.transform, themeDesc, juaFont, 28, subInk, false,
                        new Vector2(0.06f, 0.08f), new Vector2(0.94f, 0.56f));

                    // 클리어 별 3개 그룹
                    GameObject starsGO = CreateUIObj("StarsGroup", detailGO.transform, new Vector2(0.14f, 0.05f), new Vector2(0.86f, 0.18f), new Vector2(0.5f, 0.5f));
                    for (int s = 0; s < 3; s++)
                    {
                        float x0 = s * 0.34f;
                        float x1 = x0 + 0.32f;
                        GameObject star = CreateUIImage($"Star_{s + 1}", starsGO.transform, starEmptySp, Image.Type.Simple, Color.white,
                            new Vector2(x0, 0f), new Vector2(x1, 1f));
                        star.GetComponent<Image>().preserveAspect = true;
                    }

                    // 2-B. 접힘 시(100px) 표시할 컴팩트 번호
                    GameObject compactGO = CreateUIText("CJ_StageCompactNum", item, $"{stageNum}", juaFont, 46, Color.white, true,
                        new Vector2(0.05f, 0.40f), new Vector2(0.95f, 0.60f));
                    compactGO.transform.SetSiblingIndex(1);

                    // 2-C. 잠금 오버레이(StageLockImg): 자물쇠 아이콘 제거 + 숫자를 비잠금 카드와 동일한 높이(0.40~0.60)·크기(46)로 통일
                    Transform lockT = item.Find("StageLockImg");
                    if (lockT != null)
                    {
                        lockT.SetAsLastSibling();
                        Image lockBg = lockT.GetComponent<Image>();
                        if (lockBg != null && frameCardSp != null)
                        {
                            Undo.RecordObject(lockBg, "Style StageLockImg");
                            lockBg.sprite = frameCardSp;
                            lockBg.type = Image.Type.Sliced;
                            lockBg.color = new Color(0.20f, 0.16f, 0.42f, 0.80f);
                        }

                        // 자물쇠 아이콘을 포함한 기존 자식 전부 제거
                        for (int c = lockT.childCount - 1; c >= 0; c--)
                        {
                            Undo.DestroyObjectImmediate(lockT.GetChild(c).gameObject);
                        }
                        CreateUIText("CJ_LockStageNum", lockT, $"{stageNum}", juaFont, 46, new Color(0.95f, 0.92f, 1f, 0.95f), true,
                            new Vector2(0.05f, 0.40f), new Vector2(0.95f, 0.60f));
                    }

                    bool isLockedNow = lockT != null && lockT.gameObject.activeSelf;
                    detailGO.SetActive(isFirst && !isLockedNow);
                    compactGO.SetActive(!isFirst && !isLockedNow);

                    stageIdx++;
                }
            }

            // LobbySceneUI에 별 스프라이트 연결
            LobbySceneUI lobbyUI = Object.FindFirstObjectByType<LobbySceneUI>();
            if (lobbyUI != null)
            {
                SerializedObject so = new SerializedObject(lobbyUI);
                SerializedProperty pGold = so.FindProperty("_stageStarGoldSprite");
                SerializedProperty pEmpty = so.FindProperty("_stageStarEmptySprite");
                if (pGold != null && starGoldSp != null) pGold.objectReferenceValue = starGoldSp;
                if (pEmpty != null && starEmptySp != null) pEmpty.objectReferenceValue = starEmptySp;
                so.ApplyModifiedProperties();
                EditorUtility.SetDirty(lobbyUI);
            }
        }

        // 3. 로비 씬 내 미사용(비활성) 배경 장식 오브젝트 정리
        int removedObjCount = 0;
        Transform lobbyBG = canvasGO.transform.Find("LobbyWindow/LobbyBG");
        if (lobbyBG != null)
        {
            for (int i = lobbyBG.childCount - 1; i >= 0; i--)
            {
                Transform ch = lobbyBG.GetChild(i);
                if (!ch.gameObject.activeSelf && ch.name.StartsWith("CJ_"))
                {
                    Undo.DestroyObjectImmediate(ch.gameObject);
                    removedObjCount++;
                }
            }
        }
        Transform stageBG = canvasGO.transform.Find("StageWindow/StageBG");
        if (stageBG != null)
        {
            for (int i = stageBG.childCount - 1; i >= 0; i--)
            {
                Transform ch = stageBG.GetChild(i);
                if (!ch.gameObject.activeSelf && ch.name.StartsWith("CJ_"))
                {
                    Undo.DestroyObjectImmediate(ch.gameObject);
                    removedObjCount++;
                }
            }
        }

        // 4. 프로젝트 전 씬에서 미사용 중인 CollectJelliesUI 이미지/프리팹 5종 삭제
        string[] unusedAssets =
        {
            "Assets/04_Arts/00_Image/CollectJelliesUI/Btn_Circle_Forward.png",
            "Assets/04_Arts/00_Image/CollectJelliesUI/Btn_Yellow_Play.png",
            "Assets/04_Arts/00_Image/CollectJelliesUI/Crystal.png",
            "Assets/04_Arts/00_Image/CollectJelliesUI/Toggle_On.png",
            "Assets/04_Arts/00_Image/CollectJelliesUI/Cube_Pink.png",
            "Assets/03_Prefabs/ChouChou1008/CollectJelliesUI/CJ_Button_Circle_Forward.prefab",
            "Assets/03_Prefabs/ChouChou1008/CollectJelliesUI/CJ_Button_Play.prefab",
            "Assets/03_Prefabs/ChouChou1008/CollectJelliesUI/CJ_Crystal.prefab",
            "Assets/03_Prefabs/ChouChou1008/CollectJelliesUI/CJ_Toggle_On.prefab",
            "Assets/03_Prefabs/ChouChou1008/CollectJelliesUI/CJ_Cube_Pink.prefab",
            "Assets/04_Arts/00_Image/Atlas_JellyIcons.spriteatlas",
            "Assets/04_Arts/00_Image/ChouChou1008/JellyIcon",
            "Assets/04_Arts/00_Image/LeeJoonBin/9slice_resizable",
            "Assets/04_Arts/00_Image/LeeJoonBin/fixed_size"
        };
        int deletedAssetCount = 0;
        foreach (string path in unusedAssets)
        {
            if (AssetDatabase.LoadMainAssetAtPath(path) != null || AssetDatabase.IsValidFolder(path))
            {
                if (AssetDatabase.DeleteAsset(path)) deletedAssetCount++;
            }
        }

        EditorSceneManager.MarkSceneDirty(canvasGO.scene);
        EditorSceneManager.SaveScene(canvasGO.scene);
        AssetDatabase.SaveAssets();
        Debug.Log($"[LobbyJellyShowcaseBuilder] StageWindow 수정 완료! (미사용 씬 오브젝트 {removedObjCount}개 제거, 미사용 에셋 {deletedAssetCount}개 삭제)");
    }

    private static void ClearParentImageAlpha(Transform t)
    {
        if (t == null) return;
        Image img = t.GetComponent<Image>();
        if (img != null)
        {
            Undo.RecordObject(img, "Clear Mode Button Background Alpha");
            img.color = new Color(1f, 1f, 1f, 0f);
        }
    }

    private static void DestroyChildIfExists(Transform parent, string childName)
    {
        Transform c = parent.Find(childName);
        if (c != null) Undo.DestroyObjectImmediate(c.gameObject);
    }

    private static GameObject CreateUIObj(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false);
        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.localScale = Vector3.one;
        return go;
    }

    private static GameObject CreateUIImage(string name, Transform parent, Sprite sprite, Image.Type type, Color color, Vector2 anchorMin, Vector2 anchorMax)
    {
        GameObject go = CreateUIObj(name, parent, anchorMin, anchorMax, new Vector2(0.5f, 0.5f));
        go.AddComponent<CanvasRenderer>();
        Image img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.type = type;
        img.color = color;
        img.raycastTarget = false;
        return go;
    }

    private static GameObject CreateUIText(string name, Transform parent, string text, Font font, int fontSize, Color color, bool outline, Vector2 anchorMin, Vector2 anchorMax)
    {
        GameObject go = CreateUIObj(name, parent, anchorMin, anchorMax, new Vector2(0.5f, 0.5f));
        go.AddComponent<CanvasRenderer>();
        Text txt = go.AddComponent<Text>();
        txt.text = text;
        if (font != null) txt.font = font;
        txt.fontSize = fontSize;
        txt.color = color;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.horizontalOverflow = HorizontalWrapMode.Wrap;
        txt.verticalOverflow = VerticalWrapMode.Overflow;
        txt.lineSpacing = 1.08f;
        txt.raycastTarget = false;
        if (outline)
        {
            Outline ol = go.AddComponent<Outline>();
            ol.effectColor = new Color32(0x2E, 0x26, 0x6B, 0xFF);
            ol.effectDistance = new Vector2(3f, -3f);
        }
        return go;
    }
}
