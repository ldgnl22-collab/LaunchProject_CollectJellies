using GravityCollect;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

/// <summary>
/// 로비 및 스킨 창에서 장착한 3D 젤리 프리팹을 투명 RenderTexture로 실시간 렌더링하고,
/// Cinemachine 가상 카메라로 로비 뷰 ↔ 스킨 프리뷰 뷰를 부드럽게 전환하는 컨트롤러.
/// </summary>
public class LobbyJellyShowcase : MonoBehaviour
{
    public const string ShowcaseLayerName = "LobbyShowcase";

    [Header("Stage References")]
    [SerializeField] private Transform _jellySpawnPoint;
    [SerializeField] private Camera _showcaseCamera;
    [SerializeField] private RenderTexture _renderTexture;

    [Header("Cinemachine Virtual Cameras")]
    [SerializeField] private CinemachineCamera _lobbyVCam;
    [SerializeField] private CinemachineCamera _skinVCam;

    [Header("UI RawImage Outputs")]
    [SerializeField] private RawImage _lobbyJellyRawImg;
    [SerializeField] private RawImage _skinPreviewRawImg;

    [Header("Skin 3D Prefabs (Index 0 ~ 8)")]
    [SerializeField] private GameObject[] _arrSkinPrefabs;

    [Header("Presentation Settings")]
    [SerializeField] private float _targetVisualHeight = 1.15f;
    [SerializeField] private bool _enableGentleSway = true;
    [SerializeField] private float _swayAngle = 10f;
    [SerializeField] private float _swaySpeed = 1.25f;
    [SerializeField] private float _bobAmplitude = 0.035f;
    [SerializeField] private float _bobSpeed = 2.0f;
    [SerializeField] private bool _allowLobbyJump = false;
    [Tooltip("젤리 선택 시 점프 높이. 화면에 남은 공간이 부족하면 잘리지 않게 자동으로 더 낮아진다.")]
    [SerializeField, Range(0f, 1.5f)] private float _skinJumpHeight = 0.5f;

    [Header("Brightness & Pastel Tone Match")]
    [SerializeField, Range(0f, 1.2f)] private float _showcaseSelfGlowAdd = 0.06f;
    [SerializeField, Range(0f, 1.2f)] private float _showcaseEdgeGlowAdd = 0.08f;
    [SerializeField, Range(0f, 0.5f)] private float _showcasePastelLift = 0.0f;

    private static readonly int SelfGlowId = Shader.PropertyToID("_SelfGlow");
    private static readonly int EdgeGlowId = Shader.PropertyToID("_EdgeGlow");
    private static readonly int TopColorId = Shader.PropertyToID("_TopColor");
    private static readonly int BottomColorId = Shader.PropertyToID("_BottomColor");
    private static readonly int WrapId = Shader.PropertyToID("_Wrap");
    private static readonly int HighlightStrengthId = Shader.PropertyToID("_HighlightStrength");

    private readonly System.Collections.Generic.List<Material> _clonedMaterials = new System.Collections.Generic.List<Material>();

    private GameObject _currentJellyObj;
    private SlimeMotion _currentMotion;
    private int _currentSkinIndex = -1;
    private Vector3 _baseLocalPos;
    private bool _isSkinView = false;

    public int CurrentSkinIndex => _currentSkinIndex;
    public RenderTexture OutputTexture => _renderTexture;

    private void Awake()
    {
        EnsureCameraSetup();
        BindRawImages();
    }

    private void Start()
    {
        int savedIdx = UIManager.Instance != null
            ? UIManager.Instance.SelectedSkinIndex
            : PlayerPrefs.GetInt("SelectedSkinIndex", 0);

        ShowSkin(savedIdx, false);
        SetViewMode(false);
    }

    private void Update()
    {
        // 로비 또는 스킨 프리뷰 RawImage가 화면에 보일 때만 3D 쇼케이스 카메라 렌더링 (타 창에서 GPU 절전)
        bool shouldRender =
            (_lobbyJellyRawImg != null && _lobbyJellyRawImg.gameObject.activeInHierarchy) ||
            (_skinPreviewRawImg != null && _skinPreviewRawImg.gameObject.activeInHierarchy);

        if (_showcaseCamera != null && _showcaseCamera.enabled != shouldRender)
        {
            _showcaseCamera.enabled = shouldRender;
        }

        if (!shouldRender || !_enableGentleSway || _currentJellyObj == null)
        {
            return;
        }

        float sway = Mathf.Sin(Time.unscaledTime * _swaySpeed) * (_isSkinView ? _swayAngle * 0.6f : _swayAngle);
        float bob = Mathf.Sin(Time.unscaledTime * _bobSpeed) * _bobAmplitude;

        _currentJellyObj.transform.localRotation = Quaternion.Euler(0f, sway, 0f);
        _currentJellyObj.transform.localPosition = _baseLocalPos + new Vector3(0f, bob, 0f);
    }

    /// <summary> 선택한 인덱스의 3D 젤리 프리팹을 스폰하여 로비 및 스킨 프리뷰에 표시 </summary>
    public void ShowSkin(int skinIndex, bool playJump = false)
    {
        if (_arrSkinPrefabs == null || _arrSkinPrefabs.Length == 0 || _jellySpawnPoint == null)
        {
            return;
        }

        int clampedIdx = Mathf.Clamp(skinIndex, 0, _arrSkinPrefabs.Length - 1);
        GameObject prefab = _arrSkinPrefabs[clampedIdx];
        if (prefab == null)
        {
            return;
        }

        if (_currentSkinIndex == clampedIdx && _currentJellyObj != null)
        {
            if (playJump)
            {
                PlayJumpReaction();
            }
            return;
        }

        ClearSpawnedJelly();

        _currentSkinIndex = clampedIdx;
        _currentJellyObj = Instantiate(prefab, _jellySpawnPoint);
        _currentJellyObj.name = $"ShowcaseJelly_{prefab.name}";
        _currentJellyObj.transform.localPosition = Vector3.zero;
        _currentJellyObj.transform.localRotation = Quaternion.identity;
        _currentJellyObj.transform.localScale = Vector3.one;

        // 쇼케이스 전용 레이어 지정
        int showcaseLayer = LayerMask.NameToLayer(ShowcaseLayerName);
        if (showcaseLayer >= 0)
        {
            SetLayerRecursive(_currentJellyObj, showcaseLayer);
        }

        // 물리/충돌 컴포넌트가 있다면 쇼케이스에서는 비활성화
        foreach (Rigidbody rb in _currentJellyObj.GetComponentsInChildren<Rigidbody>(true))
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
        foreach (Collider col in _currentJellyObj.GetComponentsInChildren<Collider>(true))
        {
            col.enabled = false;
        }

        // 프리팹마다 다른 높이(왕관·마법사 모자 등)를 자동 정규화하여 중앙에 맞춤
        NormalizeJellyBounds(_currentJellyObj);
        _baseLocalPos = _currentJellyObj.transform.localPosition;

        // 로비 배경 톤에 맞게 쇼케이스 전용 인스턴스 머티리얼 밝기·글로우 보정 (원본 머티리얼 에셋 미변경)
        ApplyShowcaseBrightness(_currentJellyObj);

        _currentMotion = _currentJellyObj.GetComponentInChildren<SlimeMotion>(true);
        if (_currentMotion != null)
        {
            _currentMotion.useClipHop = true;
            _currentMotion.jumpHeight = _skinJumpHeight;
            ApplyJumpFrameLimit(_currentJellyObj, _currentMotion);
        }

        EnsureCameraSetup();
        BindRawImages();

        if (playJump && Application.isPlaying)
        {
            PlayJumpReaction();
        }
    }

    /// <summary> Cinemachine 가상 카메라 우선순위 전환 (false: 로비 히어로 뷰, true: 스킨 클로즈업 뷰) </summary>
    public void SetViewMode(bool isSkinView)
    {
        _isSkinView = isSkinView;

        if (_lobbyVCam != null)
        {
            _lobbyVCam.Priority = isSkinView ? 10 : 20;
        }

        if (_skinVCam != null)
        {
            _skinVCam.Priority = isSkinView ? 30 : 10;
        }
    }

    /// <summary> 스킨 창 프리뷰 터치 또는 스킨 장착 시 귀여운 점프 리액션 재생 (로비 화면에서는 점프 금지) </summary>
    public void PlayJumpReaction()
    {
        if (!_isSkinView && !_allowLobbyJump)
        {
            return;
        }

        if (_currentMotion != null)
        {
            _currentMotion.Jump();
        }
    }

    /// <summary> 에디터 빌더에서 참조를 세팅하기 위한 헬퍼 </summary>
    public void ConfigureReferences(
        Transform spawnPoint,
        Camera showcaseCam,
        RenderTexture rt,
        CinemachineCamera lobbyVCam,
        CinemachineCamera skinVCam,
        RawImage lobbyRawImg,
        RawImage skinPreviewRawImg,
        GameObject[] skinPrefabs)
    {
        _jellySpawnPoint = spawnPoint;
        _showcaseCamera = showcaseCam;
        _renderTexture = rt;
        _lobbyVCam = lobbyVCam;
        _skinVCam = skinVCam;
        _lobbyJellyRawImg = lobbyRawImg;
        _skinPreviewRawImg = skinPreviewRawImg;
        _arrSkinPrefabs = skinPrefabs;

        EnsureCameraSetup();
        BindRawImages();
    }

    private void OnDestroy()
    {
        CleanupClonedMaterials();
    }

    private void ClearSpawnedJelly()
    {
        CleanupClonedMaterials();

        if (_jellySpawnPoint == null)
        {
            return;
        }

        for (int i = _jellySpawnPoint.childCount - 1; i >= 0; i--)
        {
            GameObject child = _jellySpawnPoint.GetChild(i).gameObject;
            if (Application.isPlaying)
            {
                Destroy(child);
            }
            else
            {
                DestroyImmediate(child);
            }
        }

        _currentJellyObj = null;
        _currentMotion = null;
    }

    private void CleanupClonedMaterials()
    {
        for (int i = 0; i < _clonedMaterials.Count; i++)
        {
            if (_clonedMaterials[i] == null) continue;
            if (Application.isPlaying) Destroy(_clonedMaterials[i]);
            else DestroyImmediate(_clonedMaterials[i]);
        }
        _clonedMaterials.Clear();
    }

    private void ApplyShowcaseBrightness(GameObject jellyObj)
    {
        if (jellyObj == null) return;

        foreach (Renderer r in jellyObj.GetComponentsInChildren<Renderer>(true))
        {
            if (!(r is MeshRenderer || r is SkinnedMeshRenderer)) continue;

            Material[] srcMats = r.sharedMaterials;
            if (srcMats == null || srcMats.Length == 0) continue;

            bool modified = false;
            Material[] instMats = new Material[srcMats.Length];
            for (int i = 0; i < srcMats.Length; i++)
            {
                Material src = srcMats[i];
                if (src == null) continue;

                // 젤리 몸통(SlimeURP) 머티리얼만 로비 톤에 맞춰 화사하게 보정 (눈/얼굴 데칼은 선명도 유지)
                if (src.HasProperty(SelfGlowId) && src.HasProperty(TopColorId))
                {
                    Material clone = new Material(src);
                    clone.name = src.name + "_LobbyShowcase";
                    clone.SetFloat(SelfGlowId, src.GetFloat(SelfGlowId) + _showcaseSelfGlowAdd);
                    if (clone.HasProperty(EdgeGlowId) && _showcaseEdgeGlowAdd > 0f)
                    {
                        clone.SetFloat(EdgeGlowId, src.GetFloat(EdgeGlowId) + _showcaseEdgeGlowAdd);
                    }
                    if (_showcasePastelLift > 0f)
                    {
                        clone.SetColor(TopColorId, Color.Lerp(src.GetColor(TopColorId), Color.white, _showcasePastelLift));
                        if (clone.HasProperty(BottomColorId))
                        {
                            clone.SetColor(BottomColorId, Color.Lerp(src.GetColor(BottomColorId), Color.white, _showcasePastelLift * 0.85f));
                        }
                    }

                    _clonedMaterials.Add(clone);
                    instMats[i] = clone;
                    modified = true;
                }
                else
                {
                    instMats[i] = src;
                }
            }

            if (modified)
            {
                r.sharedMaterials = instMats;
            }
        }
    }

    private void NormalizeJellyBounds(GameObject jellyObj)
    {
        Bounds bounds = new Bounds();
        bool hasBounds = false;

        foreach (Renderer r in jellyObj.GetComponentsInChildren<Renderer>(false))
        {
            if (r is MeshRenderer || r is SkinnedMeshRenderer)
            {
                if (!hasBounds)
                {
                    bounds = r.bounds;
                    hasBounds = true;
                }
                else
                {
                    bounds.Encapsulate(r.bounds);
                }
            }
        }

        if (!hasBounds)
        {
            return;
        }

        /*float maxDim = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
        if (maxDim > 0.001f)
        {
            float scale = _targetVisualHeight / maxDim;
            jellyObj.transform.localScale = Vector3.one * scale;
        }*/

        // 스케일 적용 후 바운즈 중심을 스폰 포인트에 맞춤
        Bounds scaledBounds = new Bounds();
        hasBounds = false;
        foreach (Renderer r in jellyObj.GetComponentsInChildren<Renderer>(false))
        {
            if (r is MeshRenderer || r is SkinnedMeshRenderer)
            {
                if (!hasBounds)
                {
                    scaledBounds = r.bounds;
                    hasBounds = true;
                }
                else
                {
                    scaledBounds.Encapsulate(r.bounds);
                }
            }
        }

        if (hasBounds)
        {
            Vector3 worldOffset = _jellySpawnPoint.position - scaledBounds.center;
            jellyObj.transform.position += worldOffset;
        }
    }

    /// <summary> 스킨 카메라 화면의 남은 공간을 계산해, 점프해도 젤리(장식 포함)가 잘리지 않도록 움직임을 제한 </summary>
    private void ApplyJumpFrameLimit(GameObject jellyObj, SlimeMotion motion)
    {
        if (_skinVCam == null)
        {
            return;
        }

        Bounds bounds = new Bounds();
        bool hasBounds = false;
        foreach (Renderer r in jellyObj.GetComponentsInChildren<Renderer>(false))
        {
            if (!(r is MeshRenderer || r is SkinnedMeshRenderer)) continue;
            if (!hasBounds) bounds = r.bounds;
            else bounds.Encapsulate(r.bounds);
            hasBounds = true;
        }

        float scale = jellyObj.transform.lossyScale.y;
        if (!hasBounds || scale < 0.0001f || bounds.extents.x < 0.0001f)
        {
            return;
        }

        // 스킨 카메라 기준 젤리 꼭대기 위치와 그 거리에서의 화면 절반 크기 (RenderTexture는 정사각형)
        Vector3 top = new Vector3(bounds.center.x, bounds.max.y + _bobAmplitude, bounds.center.z);
        Vector3 topInCam = _skinVCam.transform.InverseTransformPoint(top);
        float halfView = topInCam.z * Mathf.Tan(_skinVCam.Lens.FieldOfView * 0.5f * Mathf.Deg2Rad);

        float maxRise = (halfView * 0.96f - topInCam.y) / scale;
        float maxSpread = (halfView * 0.92f - Mathf.Abs(topInCam.x)) / bounds.extents.x;
        float restTop = (bounds.max.y - jellyObj.transform.position.y) / scale;
        motion.SetFrameLimit(restTop, maxRise, maxSpread);
    }

    private void EnsureCameraSetup()
    {
        if (_showcaseCamera == null)
        {
            return;
        }

        _showcaseCamera.clearFlags = CameraClearFlags.SolidColor;
        _showcaseCamera.backgroundColor = new Color(0f, 0f, 0f, 0f);
        if (_renderTexture != null)
        {
            _showcaseCamera.targetTexture = _renderTexture;
        }

        int showcaseLayer = LayerMask.NameToLayer(ShowcaseLayerName);
        if (showcaseLayer >= 0)
        {
            _showcaseCamera.cullingMask = 1 << showcaseLayer;
        }

        UniversalAdditionalCameraData urpData = _showcaseCamera.GetComponent<UniversalAdditionalCameraData>();
        if (urpData != null)
        {
            urpData.renderPostProcessing = false;
            urpData.antialiasing = AntialiasingMode.None;
        }
    }

    private void BindRawImages()
    {
        if (_renderTexture == null)
        {
            return;
        }

        if (_lobbyJellyRawImg != null)
        {
            _lobbyJellyRawImg.texture = _renderTexture;
            _lobbyJellyRawImg.color = Color.white;
            if (!_allowLobbyJump)
            {
                _lobbyJellyRawImg.raycastTarget = false;
                Button lobbyBtn = _lobbyJellyRawImg.GetComponent<Button>();
                if (lobbyBtn != null)
                {
                    lobbyBtn.enabled = false;
                }
            }
        }

        if (_skinPreviewRawImg != null)
        {
            _skinPreviewRawImg.texture = _renderTexture;
            _skinPreviewRawImg.color = Color.white;
        }
    }

    private static void SetLayerRecursive(GameObject obj, int layer)
    {
        obj.layer = layer;
        foreach (Transform child in obj.transform)
        {
            SetLayerRecursive(child.gameObject, layer);
        }
    }
}
