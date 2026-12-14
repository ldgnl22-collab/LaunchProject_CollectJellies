using UnityEngine;
using System.Collections.Generic;
using GravityCollect;

public class JellySpawner : MonoBehaviour 
{
    [SerializeField] private int _maxSlime = 30;
    
    private JellyCollector _jellyCollector;
    private JellyTrail _trail;
    private SlimeMotion _motion;
    
    private void Awake() => CacheComponent();

    private void OnEnable()
    {
        _jellyCollector.OnCollected += Spawn;
        _jellyCollector.OnReturn += Return;
    }

    private void OnDisable()
    {
        _jellyCollector.OnCollected -= Spawn;
        _jellyCollector.OnReturn -= Return;
    }
  

    private void Spawn()
    {
        if (_trail.FollowerCount >= _maxSlime)
        {
            return;
        }
        
        if (PoolManager.Instance == null || PoolManager.Instance._objectPool == null)
        {
            return; // 풀이 정리된 상태(로비 복귀 로딩 중 등)
        }

        JellyManager slime = PoolManager.Instance._objectPool.TakePool();
        if (slime == null)
        {
            return;
        }

        _trail.AddFollower(slime.Follower);
    }

    private void Return()
    {
        JellyFollower follower = _trail.RemoveLastFollower();

        if (ReferenceEquals(follower, null))
        {
            _motion.Die();
            return;
            // 없앨 젤리가 없으면 플레이어 사망
        }

        if (follower == null)
        {
            return; // 풀 정리로 이미 파괴된 젤리 → 사망 처리 없이 무시
        }

        if (PoolManager.Instance == null || PoolManager.Instance._objectPool == null)
        {
            return;
        }

        JellyManager jelly = follower.GetComponent<JellyManager>();
        PoolManager.Instance._objectPool.ReturnPool(jelly);
    }

    private void CacheComponent()
    {
        _jellyCollector= GetComponent<JellyCollector>();
        _trail = GetComponent<JellyTrail>();
        _motion = GetComponent<SlimeMotion>();
    }
}