using System;
using UnityEngine;
using System.Collections.Generic;

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance { get ; private set; }
    
    // 직렬화 된 private 프리팹 변수
    
    [SerializeField] private JellyManager _object;
    [SerializeField] private JellyManager[] _arrSkinPrefabs;
    [SerializeField] private int _poolSize = 20;
    // public ObjectPool<객체> _객체명;
    public ObjectPool<JellyManager> _objectPool{get; private set;}
    
    private void Awake()
    {
        SetSingleton();
    }

    private void Start()
    {
        InitPoolCreate();
    }

    // ObjectPool 초기화
    private void InitPoolCreate()
    {
        if (_object == null) return;
        _objectPool = new ObjectPool<JellyManager>(_object, _poolSize, this.transform);
    }

    /// <summary> 게임 진입 시 장착 스킨 인덱스에 맞는 꼬리 젤리 풀 생성 </summary>
    public void PrepareSkinPool(int skinIndex)
    {
        ClearPool();

        JellyManager targetPrefab = _object;
        if (_arrSkinPrefabs != null && _arrSkinPrefabs.Length > 0)
        {
            int clampedIndex = Mathf.Clamp(skinIndex, 0, _arrSkinPrefabs.Length - 1);
            if (_arrSkinPrefabs[clampedIndex] != null)
            {
                targetPrefab = _arrSkinPrefabs[clampedIndex];
            }
        }

        if (targetPrefab == null) return;

        _objectPool = new ObjectPool<JellyManager>(targetPrefab, _poolSize, this.transform);
    }

    /// <summary> 로비 복귀 / 스킨 교체 시 기존 꼬리 젤리 풀 전체 정리 </summary>
    public void ClearPool()
    {
        if (_objectPool != null)
        {
            _objectPool.Clear();
            _objectPool = null;
        }
    }

    private void SetSingleton()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
