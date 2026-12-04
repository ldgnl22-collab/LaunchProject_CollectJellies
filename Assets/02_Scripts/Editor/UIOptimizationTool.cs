using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.U2D;
using UnityEngine.UI;

/// <summary>
/// 01_Lobby 및 02_Game 씬의 uGUI 성능 최적화 툴:
/// 1. SpriteAtlas 생성 및 패킹 (CollectJelliesUI, JellyIcon) → Draw Call 대폭 절감
/// 2. 동적 UI(ScrollRect, 게이지, 점수 HUD, 팝업)에 서브 Canvas 추가 → 불필요한 전체 Canvas Rebuild 차단
/// 3. 비상호작용 장식 Graphic의 RaycastTarget 해제 → 터치 판정 비용 절감
/// 4. 3D 젤리 RenderTexture 해상도 경량화 (512x512, MSAA 2x)
/// </summary>
public static class UIOptimizationTool
{
    private const string LOBBY_SCENE = "Assets/01_Scenes/01_Lobby.unity";
    private const string GAME_SCENE = "Assets/01_Scenes/02_Game.unity";
    private const string RT_PATH = "Assets/04_Arts/00_Image/Generated_UI/LobbyJellyPreviewRT.renderTexture";

    [MenuItem("Tools/CollectJellies UI/6. Optimize Lobby & Game UI")]
    public static void OptimizeAll()
    {
        // 1. SpriteAtlas 활성화 및 아틀라스 생성/패킹
        EditorSettings.spritePackerMode = SpritePackerMode.AlwaysOnAtlas;
        CreateOrUpdateAtlas(
            "Assets/04_Arts/00_Image/Atlas_CollectJelliesUI.spriteatlas",
            "Assets/04_Arts/00_Image/CollectJelliesUI"
        );
        SpriteAtlasUtility.PackAllAtlases(EditorUserBuildSettings.activeBuildTarget);

        // 2. 3D 젤리 RenderTexture 경량화 (512x512, MSAA 2x)
        OptimizeShowcaseRenderTexture();

        // 3. 01_Lobby 씬 최적화
        string lobbyReport = OptimizeLobbyScene();

        // 4. 02_Game 씬 최적화 (Additive 로드 후 저장·언로드하여 현재 01_Lobby 유지)
        string gameReport = OptimizeGameScene();

        AssetDatabase.SaveAssets();
        Debug.Log($"[UIOptimizationTool] UI 최적화 완료!\n- SpriteAtlas 2종 패킹 완료 (AlwaysOnAtlas)\n- RenderTexture: 512x512 MSAA 2x\n- {lobbyReport}\n- {gameReport}");
    }

    private static void CreateOrUpdateAtlas(string atlasPath, string folderPath)
    {
        Object folderAsset = AssetDatabase.LoadAssetAtPath<Object>(folderPath);
        if (folderAsset == null)
        {
            Debug.LogWarning($"[UIOptimizationTool] 아틀라스 대상 폴더를 찾지 못했습니다: {folderPath}");
            return;
        }

        SpriteAtlas atlas = AssetDatabase.LoadAssetAtPath<SpriteAtlas>(atlasPath);
        if (atlas == null)
        {
            atlas = new SpriteAtlas();
            AssetDatabase.CreateAsset(atlas, atlasPath);
        }

        // 9-slice UI 및 투명 엣지 깨짐 방지를 위해 회전·타이트 패킹 비활성 + 여백 4px
        SpriteAtlasPackingSettings packSettings = new SpriteAtlasPackingSettings
        {
            blockOffset = 1,
            enableRotation = false,
            enableTightPacking = false,
            enableAlphaDilation = false,
            padding = 4
        };
        atlas.SetPackingSettings(packSettings);

        SpriteAtlasTextureSettings texSettings = new SpriteAtlasTextureSettings
        {
            readable = false,
            generateMipMaps = false,
            sRGB = true,
            filterMode = FilterMode.Bilinear
        };
        atlas.SetTextureSettings(texSettings);

        TextureImporterPlatformSettings platformSettings = new TextureImporterPlatformSettings
        {
            name = "DefaultTexturePlatform",
            maxTextureSize = 2048,
            compressionQuality = 50,
            textureCompression = TextureImporterCompression.Compressed
        };
        atlas.SetPlatformSettings(platformSettings);

        Object[] existingPackables = atlas.GetPackables();
        if (existingPackables != null && existingPackables.Length > 0)
        {
            atlas.Remove(existingPackables);
        }
        atlas.Add(new[] { folderAsset });
        EditorUtility.SetDirty(atlas);
    }

    private static void OptimizeShowcaseRenderTexture()
    {
        RenderTexture rt = AssetDatabase.LoadAssetAtPath<RenderTexture>(RT_PATH);
        if (rt == null) return;

        if (rt.width != 512 || rt.height != 512 || rt.antiAliasing != 2)
        {
            rt.Release();
            rt.width = 512;
            rt.height = 512;
            rt.antiAliasing = 2;
            rt.Create();
            EditorUtility.SetDirty(rt);
        }
    }

    private static string OptimizeLobbyScene()
    {
        Scene scene = EditorSceneManager.GetSceneByPath(LOBBY_SCENE);
        bool openedHere = false;
        if (!scene.isLoaded)
        {
            scene = EditorSceneManager.OpenScene(LOBBY_SCENE, OpenSceneMode.Additive);
            openedHere = true;
        }

        GameObject canvasGO = FindRootCanvas(scene);
        if (canvasGO == null) return "01_Lobby: Canvas 없음";

        int subCanvases = 0;
        subCanvases += EnsureSubCanvas(canvasGO.transform, "SkinWindow/SkinScroll", needRaycaster: true);
        subCanvases += EnsureSubCanvas(canvasGO.transform, "StageWindow/StageScroll", needRaycaster: true);
        subCanvases += EnsureSubCanvas(canvasGO.transform, "LoadingWindow", needRaycaster: false);
        subCanvases += EnsureSubCanvas(canvasGO.transform, "SettingPopup", needRaycaster: true);
        subCanvases += EnsureSubCanvas(canvasGO.transform, "MissionPopup", needRaycaster: true);
        subCanvases += EnsureSubCanvas(canvasGO.transform, "StageConfirmPopup", needRaycaster: true);
        subCanvases += EnsureSubCanvas(canvasGO.transform, "NoticePopup", needRaycaster: true);

        (int before, int after) = CleanupRaycastTargets(canvasGO);

        // 512x512 변경된 RT에 젤리 1회 재렌더
        LobbyJellyShowcase showcase = Object.FindFirstObjectByType<LobbyJellyShowcase>();
        if (showcase != null)
        {
            Camera cam = showcase.GetComponentInChildren<Camera>(true);
            if (cam != null) cam.Render();
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        if (openedHere) EditorSceneManager.CloseScene(scene, true);

        return $"01_Lobby: 서브 Canvas {subCanvases}개 확보, RaycastTarget {before} → {after}";
    }

    private static string OptimizeGameScene()
    {
        Scene scene = EditorSceneManager.GetSceneByPath(GAME_SCENE);
        bool openedHere = false;
        if (!scene.isLoaded)
        {
            scene = EditorSceneManager.OpenScene(GAME_SCENE, OpenSceneMode.Additive);
            openedHere = true;
        }

        GameObject canvasGO = FindRootCanvas(scene);
        if (canvasGO == null)
        {
            if (openedHere) EditorSceneManager.CloseScene(scene, true);
            return "02_Game: Canvas 없음";
        }

        int subCanvases = 0;
        subCanvases += EnsureSubCanvas(canvasGO.transform, "InGameWindow/ScoreBG", needRaycaster: false);
        subCanvases += EnsureSubCanvas(canvasGO.transform, "InGameWindow/ControlType2_BottomButton", needRaycaster: true);
        subCanvases += EnsureSubCanvas(canvasGO.transform, "LoadingWindow", needRaycaster: false);
        subCanvases += EnsureSubCanvas(canvasGO.transform, "ClearResultPopup", needRaycaster: true);
        subCanvases += EnsureSubCanvas(canvasGO.transform, "FailResultPopup", needRaycaster: true);
        subCanvases += EnsureSubCanvas(canvasGO.transform, "SettingPopup", needRaycaster: true);

        (int before, int after) = CleanupRaycastTargets(canvasGO);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        if (openedHere) EditorSceneManager.CloseScene(scene, true);

        return $"02_Game: 서브 Canvas {subCanvases}개 확보, RaycastTarget {before} → {after}";
    }

    private static GameObject FindRootCanvas(Scene scene)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == "Canvas" && root.GetComponent<Canvas>() != null) return root;
            Canvas c = root.GetComponentInChildren<Canvas>(true);
            if (c != null) return c.gameObject;
        }
        return null;
    }

    private static int EnsureSubCanvas(Transform rootCanvas, string path, bool needRaycaster)
    {
        Transform target = rootCanvas.Find(path);
        if (target == null) return 0;

        Canvas sub = target.GetComponent<Canvas>();
        if (sub == null)
        {
            sub = target.gameObject.AddComponent<Canvas>();
        }
        // 계층 정렬 순서(Z-order) 그대로 유지하면서 메시 Rebuild만 독립 분리
        sub.overrideSorting = false;

        if (needRaycaster)
        {
            if (target.GetComponent<GraphicRaycaster>() == null)
            {
                target.gameObject.AddComponent<GraphicRaycaster>();
            }
        }
        return 1;
    }

    private static (int before, int after) CleanupRaycastTargets(GameObject rootCanvas)
    {
        HashSet<Graphic> mustKeep = new HashSet<Graphic>();

        // 1. 모든 Selectable(Button, Slider, Toggle, InputField 등) 본인 및 targetGraphic 보호
        foreach (Selectable sel in rootCanvas.GetComponentsInChildren<Selectable>(true))
        {
            if (sel.targetGraphic != null) mustKeep.Add(sel.targetGraphic);
            Graphic own = sel.GetComponent<Graphic>();
            if (own != null) mustKeep.Add(own);
        }

        // 2. ScrollRect 드래그 영역 & Viewport/Mask 보호
        foreach (ScrollRect sr in rootCanvas.GetComponentsInChildren<ScrollRect>(true))
        {
            Graphic own = sr.GetComponent<Graphic>();
            if (own != null) mustKeep.Add(own);
            if (sr.viewport != null)
            {
                Graphic vp = sr.viewport.GetComponent<Graphic>();
                if (vp != null) mustKeep.Add(vp);
            }
        }
        foreach (Mask m in rootCanvas.GetComponentsInChildren<Mask>(true))
        {
            Graphic g = m.GetComponent<Graphic>();
            if (g != null) mustKeep.Add(g);
        }

        // 3. 커스텀 포인터/드래그 이벤트 핸들러 보호
        foreach (MonoBehaviour mb in rootCanvas.GetComponentsInChildren<MonoBehaviour>(true))
        {
            if (mb is IPointerDownHandler || mb is IPointerUpHandler || mb is IPointerClickHandler || mb is IDragHandler || mb is IBeginDragHandler)
            {
                Graphic g = mb.GetComponent<Graphic>();
                if (g != null) mustKeep.Add(g);
            }
        }

        Graphic[] allGraphics = rootCanvas.GetComponentsInChildren<Graphic>(true);
        int before = 0;
        int after = 0;

        foreach (Graphic g in allGraphics)
        {
            if (g.raycastTarget) before++;

            bool keepByName =
                g.name.Contains("DimmedOverlay") ||
                g.name.Contains("SwipeTouchZone") ||
                g.name.Contains("TouchLeft") ||
                g.name.Contains("TouchCenter") ||
                g.name.Contains("TouchRight") ||
                g.name.Contains("Handle");

            bool shouldKeep = mustKeep.Contains(g) || keepByName;
            if (!shouldKeep && g.raycastTarget)
            {
                g.raycastTarget = false;
                EditorUtility.SetDirty(g);
            }

            if (g.raycastTarget) after++;
        }

        return (before, after);
    }
}
