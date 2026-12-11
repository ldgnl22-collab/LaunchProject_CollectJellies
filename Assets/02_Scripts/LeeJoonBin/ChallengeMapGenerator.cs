using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

[System.Serializable]
public struct ChallengeThemeDate
{
    public string ThemeName;
    public Material SideMaterial;
    public Material TopMaterial;
    public Material SkyboxMaterial;
}

public class ChallengeMapGenerator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform _player;
    [SerializeField] private ChallengeChunk _startChunk;
    [SerializeField] private ChallengeChunk[] _challengeChunks;

    [Header("Settings")]
    [SerializeField] private int _poolSize;
    [SerializeField] private int _initialSpawnCount;
    [SerializeField] private int _maxSpawnCount;
    [SerializeField] private float _spawnTriggerDistance;

    [Header("Difficulty")] 
    [SerializeField] private int _basicCount;
    [SerializeField] private int _chunksPerTheme;

    [Header("Speed")]
    [SerializeField] private float _startSpeed;
    [SerializeField] private float _speedStep;
    [SerializeField] private float _speedStepDistance;
    [SerializeField] private float _maxSpeed;
    
    [Header("Theme")]
    [SerializeField] private ChallengeThemeDate[] _themeData;
   
    private ObjectPool<ChallengeChunk>[] _mapPools;
    
    private readonly Queue<(ChallengeChunk chunk, int poolIndex, int themeIndex)> _activeChunks = new();
    
    private ChallengeChunk _lastChunk;
    private ChallengeChunk _currentChunk;
    private PlayerMove _playerMove;
    private Vector3 _lastPlayerPos;
    private float _traveledDistance;
    private float _curSpeed;
    private int _groundLayer;
    private int _spawnedCount;
    private int _head;

    private void Start()
    {
        _groundLayer = LayerMask.GetMask("Ground");
        InitPools();
        SpawnStartChunk();

        for (int i = 0; i < _initialSpawnCount; i++)
        {
            SpawnNextChunk();
        }
    }

    private void Update()
    {
        if (_player == null)
        {
            RotateAction playerAction = FindFirstObjectByType<RotateAction>();
            if (playerAction == null) return;
            _player = playerAction.transform;
            _playerMove = playerAction.GetComponent<PlayerMove>();
            _lastPlayerPos = _player.position;
            if (_playerMove != null && _startSpeed > 0f)
            {
                _curSpeed = _startSpeed;
                _playerMove.SetMoveSpeed(_curSpeed);
            }
        }

        float distToFront = Vector3.Distance(_player.position, _lastChunk.ExitPoint.position);
        if (distToFront < _spawnTriggerDistance)
        {
            SpawnNextChunk();
            ReturnChunk();
        }

        UpdateSkybox();
        UpdatePlayerSpeed();
    }

    private void InitPools()
    {
        _mapPools = new ObjectPool<ChallengeChunk>[_challengeChunks.Length];
        for (int i = 0; i < _challengeChunks.Length; i++)
        {
            _mapPools[i] = new ObjectPool<ChallengeChunk>(_challengeChunks[i], _poolSize, transform);
        }
    }

    private void SpawnStartChunk() // 시작 청크 만들기
    {
        _spawnedCount = 0;
        _head = 0;

        ChallengeChunk startChunk = Instantiate(_startChunk, Vector3.zero, Quaternion.identity, transform) ;
        int themeIndex = ApplyCurrentTheme(startChunk);
        ApplySkybox(themeIndex);
        
        _lastChunk = startChunk;
        _currentChunk = startChunk;
        _activeChunks.Enqueue((startChunk, -1, themeIndex));
    }

    private void SpawnNextChunk()
    {
        int selectedIndex = PickWeightedPrefabIndes();
        if (selectedIndex < 0) return;

        ChallengeChunk nextChunk = _mapPools[selectedIndex].TakePool();
        if (nextChunk == null) return;

        nextChunk.SnapToExit(_lastChunk.ExitPoint);
        int themeIndex = ApplyCurrentTheme(nextChunk);

        _head += (int)nextChunk.TurnType;
        _spawnedCount++;
        _lastChunk = nextChunk;
        _activeChunks.Enqueue((nextChunk, selectedIndex, themeIndex));
    }

    private void ReturnChunk() // 지나온 청크 반납
    {
        while(_activeChunks.Count > _maxSpawnCount)
        {
            var (oldest, poolIndex, _) = _activeChunks.Dequeue();

            if (poolIndex < 0) Destroy(oldest.gameObject);
            else _mapPools[poolIndex].ReturnPool(oldest);
        }
    }

    // 가중치 뽑기
    private int PickWeightedPrefabIndes()
    {
        float totalWeight = 0;
        List<int> candidates = new List<int>(_challengeChunks.Length);

        for (int i = 0; i < _challengeChunks.Length; i++)
        {
            ChallengeChunk prefab = _challengeChunks[i];
            
            if(_spawnedCount < _basicCount && prefab.IsJumpChunk) continue;
            
            int nextHeading = _head + (int)prefab.TurnType;
            if (nextHeading < -1 || nextHeading > 1) continue;
            
            candidates.Add(i);
            totalWeight += Mathf.Max(0.1f, prefab.BaseWeight);
        }
        
        if(candidates.Count == 0) return -1;
        
        float roll = Random.Range(0f, totalWeight);
        float acc = 0f;

        for (int i = 0; i < candidates.Count; i++)
        {
            int idx = candidates[i];
            acc += Mathf.Max(0.1f, _challengeChunks[idx].BaseWeight);
            if (roll < acc) return idx;
        }
        return candidates[candidates.Count - 1]; 
    }

    // 테마 적용하기
    private int ApplyCurrentTheme(ChallengeChunk chunk)
    {
        int themeIndex = (_spawnedCount / Mathf.Max(1, _chunksPerTheme)) % _themeData.Length;
        ChallengeThemeDate themeData = _themeData[themeIndex];
        
        chunk.ApplyTheme(themeData.SideMaterial, themeData.TopMaterial);
        return themeIndex;
    }

    private void UpdateSkybox()
    {
        if (!Physics.Raycast(_player.position + Vector3.up * 0.5f, Vector3.down, out RaycastHit hit, 3f, _groundLayer))
            return;

        ChallengeChunk hitChunk = hit.collider.GetComponentInParent<ChallengeChunk>();
        if (hitChunk == null || hitChunk == _currentChunk) return;

        _currentChunk = hitChunk;

        foreach (var (chunk, _, themeIndex) in _activeChunks)
        {
            if (chunk == hitChunk)
            {
                ApplySkybox(themeIndex);
                break;
            }
        }
    }

    private void ApplySkybox(int themeIndex)
    {
        Material skybox = _themeData[themeIndex].SkyboxMaterial;
        if (skybox != null && RenderSettings.skybox != skybox)
        {
            RenderSettings.skybox = skybox;
        }
    }

    // 이동 거리에 따라 플레이어 속도 점진적 증가
    private void UpdatePlayerSpeed()
    {
        if (_playerMove == null || _speedStepDistance <= 0f || _maxSpeed <= 0f) return;

        Vector3 curPos = _player.position;
        float dx = curPos.x - _lastPlayerPos.x;
        float dz = curPos.z - _lastPlayerPos.z;
        _traveledDistance += Mathf.Sqrt(dx * dx + dz * dz);
        _lastPlayerPos = curPos;

        float targetSpeed = Mathf.Min(_maxSpeed, _startSpeed + (_traveledDistance / _speedStepDistance) * _speedStep);
        if (targetSpeed > _curSpeed + 0.01f)
        {
            _curSpeed = targetSpeed;
            _playerMove.SetMoveSpeed(_curSpeed);
        }
    }
}
