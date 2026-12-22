using GravityCollect;
using UnityEngine;
// using UnityEngine.UI;

/// <summary> 선택된 스테이지에 맞춰 기획서 규격의 맵과 플레이어를 스폰하는 로더 </summary>
public class StageMapLoader : MonoBehaviour
{
    [Header("Stage Map Prefabs (1 ~ 24)")]
    [SerializeField] private GameObject[] _arrStageMapPrefab;

    [Header("Stage SkyBox Materials (1 ~ 24)")]
    [SerializeField] private Material[] _arrStageSkybox;
    
    [Header("Player Prefab")]
    [SerializeField] private GameObject _playerPrefab;

    [Header("Skin 3D Prefabs (Index 0 ~ 8)")]
    [SerializeField] private GameObject[] _arrSkinPrefabs;

    [Header("Challenge Mode")]
    [SerializeField] private ChallengeMapGenerator _challengeMapGenerator;

    [Header("Spawn Settings")]
    [SerializeField] private Vector3 _defaultPlayerSpawnPos = new Vector3(0f, 1f, 0f);

    private GameObject _spawnedMapObj;
    private GameObject _spawnedPlayerObj;
    private Transform _endPointTransform;

    public GameObject SpawnedMapObj => _spawnedMapObj;
    public GameObject SpawnedPlayerObj => _spawnedPlayerObj;
    public Transform EndPointTransform => _endPointTransform;
    public int StageCount => _arrStageMapPrefab != null ? _arrStageMapPrefab.Length : 0;

    private void Start()
    {
        LoadStageAndSpawn();
    }

    /// <summary> 선택된 스테이지(또는 챌린지 모드)에 맞는 맵과 플레이어 생성 </summary>
    public void LoadStageAndSpawn()
    {
        bool isChallengeMode = UIManager.Instance != null
            && UIManager.Instance.ECurGameModeType == EGameModeType.Infinite;

        if (isChallengeMode)
        {
            LoadChallengeModeAndSpawn();
        }
        else
        {
            if (_challengeMapGenerator != null)
            {
                _challengeMapGenerator.gameObject.SetActive(false);
            }

            int stageIndex = UIManager.Instance != null ? UIManager.Instance.SelectedStageIndex : 0;
            SpawnMap(stageIndex);
            SpawnPlayer();
        }

        // GameSceneUI에 플레이어 바인딩 요청
        GameSceneUI gameUI = Object.FindFirstObjectByType<GameSceneUI>();
        if (gameUI != null)
        {
            gameUI.TryBindPlayer();
        }
    }

    private void LoadChallengeModeAndSpawn()
    {
        if (_challengeMapGenerator == null)
        {
            _challengeMapGenerator = Object.FindFirstObjectByType<ChallengeMapGenerator>(FindObjectsInactive.Include);
        }

        if (_challengeMapGenerator == null)
        {
            Debug.LogWarning("[StageMapLoader] 씬에 ChallengeMapGenerator가 없습니다.");
            return;
        }

        _challengeMapGenerator.gameObject.SetActive(true);
        SpawnPlayerAt(new Vector3(0f, 1f, 0.5f), Quaternion.identity);
    }

    private void SpawnMap(int stageIndex)
    {
        if (_arrStageMapPrefab == null || _arrStageMapPrefab.Length == 0)
        {
            Debug.LogWarning("[StageMapLoader] 등록된 맵 프리팹이 없습니다.");
            return;
        }

        // 범위 보정 (0 ~ 배열 크기-1)
        int clampedIndex = Mathf.Clamp(stageIndex, 0, _arrStageMapPrefab.Length - 1);
        ApplyStageSkybox(clampedIndex);

        GameObject mapPrefab = _arrStageMapPrefab[clampedIndex];

        if (mapPrefab != null)
        {
            _spawnedMapObj = Instantiate(mapPrefab, Vector3.zero, Quaternion.identity);
            _spawnedMapObj.name = $"Map_Stage_{clampedIndex + 1}_{mapPrefab.name}";
            _endPointTransform = FindPointTransform(_spawnedMapObj.transform, "End_Point", "EndPoint");
        }
    }

    private void ApplyStageSkybox(int stageIndex)
    {
        if (_arrStageSkybox == null || stageIndex < 0 || stageIndex >= _arrStageSkybox.Length)
        {
            return;
        }

        Material skyboxMat = _arrStageSkybox[stageIndex];
        if (skyboxMat != null)
        {
            RenderSettings.skybox = skyboxMat;
            DynamicGI.UpdateEnvironment();
        }
    }

    private Transform FindPointTransform(Transform root, string exactName, string altName)
    {
        Transform direct = root.Find(exactName);
        if (direct != null)
        {
            return direct;
        }

        foreach (Transform child in root.GetComponentsInChildren<Transform>())
        {
            if (child.name.Equals(exactName) || child.name.Contains(altName))
            {
                return child;
            }
        }

        return null;
    }

    private void SpawnPlayer()
    {
        // 씬 내에 이미 플레이어가 존재하는지 확인
        RotateAction existingPlayer = Object.FindFirstObjectByType<RotateAction>();
        if (existingPlayer != null)
        {
            _spawnedPlayerObj = existingPlayer.gameObject;
            FixPlayerGroundCheckDistance(_spawnedPlayerObj);
            ApplySelectedSkin(_spawnedPlayerObj);
            ApplyStageGimmicks(_spawnedPlayerObj);
            return;
        }

        if (_playerPrefab == null)
        {
            Debug.LogWarning("[StageMapLoader] Player 프리팹이 등록되지 않았습니다.");
            return;
        }

        // 스폰 위치 및 회전 계산 (맵 내 Start_Point 오브젝트를 우선 탐색)
        Vector3 spawnPos = _defaultPlayerSpawnPos;
        Quaternion spawnRot = Quaternion.identity;

        if (_spawnedMapObj != null)
        {
            Transform startPointTr = FindPointTransform(_spawnedMapObj.transform, "Start_Point", "StartPoint");

            if (startPointTr != null)
            {
                // Start_Point 발판 바로 위에 슬라임 배치
                spawnPos = startPointTr.position + startPointTr.up * 0.5f;
                spawnRot = startPointTr.rotation;
            }
        }

        SpawnPlayerAt(spawnPos, spawnRot);
    }

    private void SpawnPlayerAt(Vector3 spawnPos, Quaternion spawnRot)
    {
        RotateAction existingPlayer = Object.FindFirstObjectByType<RotateAction>();
        if (existingPlayer != null)
        {
            _spawnedPlayerObj = existingPlayer.gameObject;
            _spawnedPlayerObj.transform.SetPositionAndRotation(spawnPos, spawnRot);
            FixPlayerGroundCheckDistance(_spawnedPlayerObj);
            ApplySelectedSkin(_spawnedPlayerObj);
            ApplyStageGimmicks(_spawnedPlayerObj);
            return;
        }

        if (_playerPrefab == null)
        {
            Debug.LogWarning("[StageMapLoader] Player 프리팹이 등록되지 않았습니다.");
            return;
        }

        _spawnedPlayerObj = Instantiate(_playerPrefab, spawnPos, spawnRot);
        _spawnedPlayerObj.name = "Player";

        // 바닥 감지 거리 보정 (원인 해결)
        FixPlayerGroundCheckDistance(_spawnedPlayerObj);
        ApplySelectedSkin(_spawnedPlayerObj);
        ApplyStageGimmicks(_spawnedPlayerObj);
    }

    /// <summary> 스폰된 맵 프리팹의 StageGimmick 설정(좌우 반전, 블랙아웃 등)을 플레이어/UI에 적용 </summary>
    private void ApplyStageGimmicks(GameObject playerObj)
    {
        if (playerObj == null)
        {
            return;
        }

        StageGimmick gimmick = _spawnedMapObj != null ? _spawnedMapObj.GetComponent<StageGimmick>() : null;

        RotateAction rotateAction = playerObj.GetComponent<RotateAction>();
        if (rotateAction != null)
        {
            rotateAction.SetInverted(gimmick != null && gimmick.InvertLeftRight);
        }

        GameSceneUI gameUI = Object.FindFirstObjectByType<GameSceneUI>(FindObjectsInactive.Include);
        if (gameUI != null)
        {
            if (gimmick != null && gimmick.EnableBlackOut)
            {
                gameUI.ConfigureBlackOut(
                    true,
                    gimmick.BrightDuration,
                    gimmick.DarkDuration,
                    gimmick.FadeDuration,
                    gimmick.DarkAlpha);
            }
            else
            {
                gameUI.ConfigureBlackOut(false, 0f, 0f, 0f, 0f);
            }
        }
    }

    /// <summary> 로비에서 장착한 스킨(색상·표정·머티리얼·액세서리·오라)을 인게임 플레이어와 꼬리 젤리 풀에 적용 </summary>
    private void ApplySelectedSkin(GameObject playerObj)
    {
        int skinIndex = UIManager.Instance != null
            ? UIManager.Instance.SelectedSkinIndex
            : PlayerPrefs.GetInt("SelectedSkinIndex", 0);

        if (PoolManager.Instance != null)
        {
            PoolManager.Instance.PrepareSkinPool(skinIndex);
        }

        if (playerObj == null || _arrSkinPrefabs == null || _arrSkinPrefabs.Length == 0)
        {
            return;
        }

        int clampedIdx = Mathf.Clamp(skinIndex, 0, _arrSkinPrefabs.Length - 1);
        GameObject skinPrefab = _arrSkinPrefabs[clampedIdx];
        if (skinPrefab == null)
        {
            return;
        }

        MeshRenderer skinRenderer = skinPrefab.GetComponentInChildren<MeshRenderer>(true);
        MeshRenderer playerRenderer = playerObj.GetComponentInChildren<MeshRenderer>(true);
        if (skinRenderer != null && playerRenderer != null)
        {
            // 특수 젤리는 왕관·모자 등이 메시에 포함되어 있어 메시도 함께 교체
            MeshFilter skinFilter = skinRenderer.GetComponent<MeshFilter>();
            MeshFilter playerFilter = playerRenderer.GetComponent<MeshFilter>();
            if (skinFilter != null && playerFilter != null)
            {
                playerFilter.sharedMesh = skinFilter.sharedMesh;
            }

            playerRenderer.sharedMaterials = skinRenderer.sharedMaterials;
        }

        SlimeCharacter skinSlime = skinPrefab.GetComponentInChildren<SlimeCharacter>(true);
        SlimeCharacter playerSlime = playerObj.GetComponentInChildren<SlimeCharacter>(true);
        if (skinSlime != null && playerSlime != null)
        {
            playerSlime.SetColors(skinSlime.topColor, skinSlime.bottomColor);
            playerSlime.SetFace(skinSlime.face);
        }

        ApplySkinAura(skinPrefab, playerObj);

        Transform skinVisual = skinPrefab.transform.Find("Visual");
        Transform playerVisual = playerObj.transform.Find("Visual");
        if (skinVisual != null && playerVisual != null)
        {
            // 기존 추가 액세서리·이펙트 정리 (기본 바디 'default'만 유지)
            for (int i = playerVisual.childCount - 1; i >= 0; i--)
            {
                Transform child = playerVisual.GetChild(i);
                if (child.name != "default")
                {
                    Destroy(child.gameObject);
                }
            }

            SlimeMotion motion = playerObj.GetComponent<SlimeMotion>();
            for (int i = 0; i < skinVisual.childCount; i++)
            {
                Transform srcChild = skinVisual.GetChild(i);
                if (srcChild.name == "default")
                {
                    continue;
                }

                GameObject clone = Instantiate(srcChild.gameObject, playerVisual);
                clone.name = srcChild.name;
                clone.transform.localPosition = srcChild.localPosition;
                clone.transform.localRotation = srcChild.localRotation;
                clone.transform.localScale = srcChild.localScale;

                if (motion != null && srcChild.name == "AuraFX")
                {
                    ParticleSystem ps = clone.GetComponent<ParticleSystem>();
                    if (ps != null)
                    {
                        motion.aura = ps;
                    }
                }
            }
        }
    }

    /// <summary> 스킨 프리팹 루트의 AuraFX(불꽃·물방울 등)를 플레이어에 복제 </summary>
    private void ApplySkinAura(GameObject skinPrefab, GameObject playerObj)
    {
        Transform oldAura = playerObj.transform.Find("AuraFX");
        if (oldAura != null)
        {
            Destroy(oldAura.gameObject);
        }

        Transform srcAura = skinPrefab.transform.Find("AuraFX");
        if (srcAura == null)
        {
            return;
        }

        GameObject clone = Instantiate(srcAura.gameObject, playerObj.transform);
        clone.name = srcAura.name;
        clone.layer = playerObj.layer;

        SlimeMotion motion = playerObj.GetComponent<SlimeMotion>();
        if (motion != null)
        {
            motion.aura = clone.GetComponent<ParticleSystem>();
        }
    }

    /// <summary> 프리팹 기본값(0.2)으로 인해 바닥 감지가 실패하여 즉사하는 현상 방지 보정 </summary>
    private void FixPlayerGroundCheckDistance(GameObject playerObj)
    {
        if (playerObj == null)
        {
            return;
        }

        JumpActionSample jump = playerObj.GetComponent<JumpActionSample>();
        if (jump != null)
        {
            var field = typeof(JumpActionSample).GetField("_groundCheckDistance", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null)
            {
                float curDist = (float)field.GetValue(jump);
                if (curDist < 0.5f)
                {
                    field.SetValue(jump, 0.8f);
                }
            }
        }
    }
}
