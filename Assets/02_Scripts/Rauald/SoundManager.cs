using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : Singleton<SoundManager>
{
    private const string BGM_VOLUME_KEY = "Sound_BgmVolume";
    private const string SFX_VOLUME_KEY = "Sound_SfxVolume";
    private const string BGM_MUTE_KEY = "Sound_BgmMute";
    private const string SFX_MUTE_KEY = "Sound_SfxMute";

    // BGM 오디오 소스
    [SerializeField] private AudioSource _bgm;
    // SFX 오디오 소스 풀링용
    [SerializeField] private AudioSource _sfx;

    // BGM 모음
    [SerializeField] private AudioClip[] _arrBGM;
    // SFX 모음
    [SerializeField] private AudioClip[] _arrSFX;

    // BGM 검색
    private Dictionary<BGMType, AudioClip> _dicBGM = new Dictionary<BGMType, AudioClip>();
    // SFX 검색
    private Dictionary<SFXType, AudioClip> _dicSFX = new Dictionary<SFXType, AudioClip>();

    // 현재 BGM
    private BGMType _curBGM = BGMType.None;

    // BGM 볼륨
    private float _bgmVolume;
    // SFX 볼륨
    private float _sfxVolume;

    // BGM 음소거
    private bool _isMuteBGM;
    private bool _isMuteSFX;

    public float CurrentBgmVolume => _bgmVolume;
    public float CurrentSfxVolume => _sfxVolume;
    public bool IsMuteBGM => _isMuteBGM;
    public bool IsMuteSFX => _isMuteSFX;

    public event System.Action OnSoundStateChanged;

    private void Awake()
    {
        SetSingleton();
        if (Instance == this)
        {
            Init();
        }
    }

    private void Start()
    {
        if (Instance == this && _dicBGM.ContainsKey(BGMType.Title))
        {
            PlayBGM(BGMType.Title);
        }
    }

    // 초기화
    public void Init()
    {
        // 로컬 저장된 볼륨 및 음소거 상태 불러오기
        _bgmVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(BGM_VOLUME_KEY, 1f));
        _sfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(SFX_VOLUME_KEY, 1f));
        _isMuteBGM = PlayerPrefs.GetInt(BGM_MUTE_KEY, 0) == 1;
        _isMuteSFX = PlayerPrefs.GetInt(SFX_MUTE_KEY, 0) == 1;

        _dicBGM.Clear();
        _dicSFX.Clear();

        if (_bgm != null)
        {
            _bgm.loop = true;
            _bgm.volume = _bgmVolume;
            _bgm.mute = _isMuteBGM;
        }

        if (_sfx != null)
        {
            _sfx.volume = _sfxVolume;
            _sfx.mute = _isMuteSFX;
        }

        // 배경음 dic에 넣기
        if (_arrBGM != null)
        {
            for (int i = 0; i < _arrBGM.Length; i++)
            {
                if (_arrBGM[i] != null)
                {
                    _dicBGM[(BGMType)i] = _arrBGM[i];
                }
            }
        }
        // 효과음 dic에 넣기
        if (_arrSFX != null)
        {
            for (int i = 0; i < _arrSFX.Length; i++)
            {
                if (_arrSFX[i] != null)
                {
                    _dicSFX[(SFXType)i] = _arrSFX[i];
                }
            }
        }
    }

    /// <summary> 배경음 플레이 </summary>
    /// <param name="bgm"> 배경음 종류 </param>
    public void PlayBGM(BGMType bgm)
    {
        // 현재 배경음이랑 같으면 스킵
        if (_curBGM == bgm)
            return;

        // 실행할 오디오
        AudioClip clip;
        
        // 오디오가 있는지 확인
        if (_bgm != null && _dicBGM.TryGetValue(bgm, out clip) && clip != null)
        {
            // 있다면 멈추고
            _bgm.Stop();
            // 넣고
            _curBGM = bgm;
            _bgm.clip = clip;
            _bgm.loop = true;

            // 배경음이 뮤트인지 확인
            if (!_isMuteBGM)
            {
                // 뮤트가 아니라면 배경음 플레이
                _bgm.Play();
            }
        }
#if UNITY_EDITOR
        else
        {
            Debug.LogError("배경음을 찾을 수 없습니다.");
        }
#endif
    }

    /// <summary> 배경음 볼륨 조절 </summary>
    /// <param name="volume"> 볼륨 </param>
    public void BGMVolume(float volume)
    {
        _bgmVolume = Mathf.Clamp01(volume);
        if (_bgmVolume > 0.001f && _isMuteBGM)
        {
            _isMuteBGM = false;
            PlayerPrefs.SetInt(BGM_MUTE_KEY, 0);
        }

        if (_bgm != null)
        {
            _bgm.volume = _bgmVolume;
            _bgm.mute = _isMuteBGM;
            if (!_isMuteBGM && _bgm.clip != null && !_bgm.isPlaying)
            {
                _bgm.Play();
            }
        }

        PlayerPrefs.SetFloat(BGM_VOLUME_KEY, _bgmVolume);
        PlayerPrefs.Save();
        OnSoundStateChanged?.Invoke();
    }

    /// <summary> 배경음 음소거 (환경설정) </summary>
    public void MuteBGM()
    {
        // 음소거 ON / OFF
        _isMuteBGM = !_isMuteBGM;
        PlayerPrefs.SetInt(BGM_MUTE_KEY, _isMuteBGM ? 1 : 0);
        PlayerPrefs.Save();

        if (_bgm != null)
        {
            _bgm.mute = _isMuteBGM;
            if (!_isMuteBGM && _bgm.clip != null && !_bgm.isPlaying)
            {
                _bgm.Play();
            }
        }

        OnSoundStateChanged?.Invoke();
    }

    /// <summary> 효과음 플레이 </summary>
    /// <param name="sfx"> 효과음 종류 </param>
    public void PlaySFX(SFXType sfx)
    {
        // SFX가 음소거 모드라면 틀지 않는다.
        if (_isMuteSFX || _sfx == null)
            return;

        // 실행할 오디오
        AudioClip clip;

        // 오디오가 있는지 확인
        if (_dicSFX.TryGetValue(sfx, out clip) && clip != null)
        {
            // 있다면 넣기
            _sfx.PlayOneShot(clip);
        }
#if UNITY_EDITOR
        else
        {
            Debug.LogError("효과음이 없습니다.");
        }
#endif
    }

    /// <summary> 효과음 볼륨 조절 </summary>
    /// <param name="volume"> 볼륨 </param>
    public void SFXVolume(float volume)
    {
        _sfxVolume = Mathf.Clamp01(volume);
        if (_sfxVolume > 0.001f && _isMuteSFX)
        {
            _isMuteSFX = false;
            PlayerPrefs.SetInt(SFX_MUTE_KEY, 0);
        }

        if (_sfx != null)
        {
            _sfx.volume = _sfxVolume;
            _sfx.mute = _isMuteSFX;
        }

        PlayerPrefs.SetFloat(SFX_VOLUME_KEY, _sfxVolume);
        PlayerPrefs.Save();
        OnSoundStateChanged?.Invoke();
    }

    /// <summary> 효과음 음소거 (환경설정) </summary>
    public void MuteSFX()
    {
        _isMuteSFX = !_isMuteSFX;
        PlayerPrefs.SetInt(SFX_MUTE_KEY, _isMuteSFX ? 1 : 0);
        PlayerPrefs.Save();

        if (_sfx != null)
        {
            _sfx.mute = _isMuteSFX;
        }

        OnSoundStateChanged?.Invoke();
    }
}