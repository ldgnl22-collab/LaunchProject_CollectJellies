using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 설정 팝업 내 BGM/SFX 볼륨 슬라이더, 게이지 바, 음소거 아이콘을
/// SoundManager 상태와 동기화하는 단일 책임 UI 컴포넌트
/// </summary>
public class SoundSettingsSectionUI : MonoBehaviour
{
    [Header("BGM Controls")]
    [SerializeField] private Button _bgmMuteBtn;
    [SerializeField] private Image _bgmIconImg;
    [SerializeField] private Slider _bgmSlider;
    [SerializeField] private Image _bgmGaugeImg;

    [Header("SFX Controls")]
    [SerializeField] private Button _sfxMuteBtn;
    [SerializeField] private Image _sfxIconImg;
    [SerializeField] private Slider _sfxSlider;
    [SerializeField] private Image _sfxGaugeImg;

    [Header("Speaker Sprites")]
    [SerializeField] private Sprite _speakerOnSprite;
    [SerializeField] private Sprite _speakerMuteSprite;

    private Image _resolvedBgmSpeakerImg;
    private Image _resolvedSfxSpeakerImg;
    private bool _isBound;

    private void Awake()
    {
        ResolveSpeakerImages();
        BindEvents();
    }

    private void OnEnable()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.OnSoundStateChanged += RefreshUI;
        }

        RefreshUI();
    }

    private void OnDisable()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.OnSoundStateChanged -= RefreshUI;
        }
    }

    /// <summary> 현재 SoundManager의 저장된 볼륨 및 음소거 상태를 UI에 반영 </summary>
    public void RefreshUI()
    {
        ResolveSpeakerImages();

        float bgmVol = SoundManager.Instance != null ? SoundManager.Instance.CurrentBgmVolume : 1f;
        float sfxVol = SoundManager.Instance != null ? SoundManager.Instance.CurrentSfxVolume : 1f;
        bool isMuteBgm = SoundManager.Instance != null && SoundManager.Instance.IsMuteBGM;
        bool isMuteSfx = SoundManager.Instance != null && SoundManager.Instance.IsMuteSFX;

        float displayBgm = isMuteBgm ? 0f : bgmVol;
        float displaySfx = isMuteSfx ? 0f : sfxVol;

        if (_bgmSlider != null)
        {
            _bgmSlider.SetValueWithoutNotify(displayBgm);
        }

        if (_bgmGaugeImg != null)
        {
            _bgmGaugeImg.fillAmount = displayBgm;
        }

        if (_sfxSlider != null)
        {
            _sfxSlider.SetValueWithoutNotify(displaySfx);
        }

        if (_sfxGaugeImg != null)
        {
            _sfxGaugeImg.fillAmount = displaySfx;
        }

        ApplySpeakerSprite(_resolvedBgmSpeakerImg, isMuteBgm || bgmVol <= 0.001f);
        ApplySpeakerSprite(_resolvedSfxSpeakerImg, isMuteSfx || sfxVol <= 0.001f);
    }

    private void BindEvents()
    {
        if (_isBound)
        {
            return;
        }

        _isBound = true;

        if (_bgmMuteBtn != null)
        {
            _bgmMuteBtn.onClick.AddListener(OnClickBgmMute);
        }

        if (_sfxMuteBtn != null)
        {
            _sfxMuteBtn.onClick.AddListener(OnClickSfxMute);
        }

        if (_bgmSlider != null)
        {
            _bgmSlider.onValueChanged.AddListener(OnChangedBgmVolume);
        }

        if (_sfxSlider != null)
        {
            _sfxSlider.onValueChanged.AddListener(OnChangedSfxVolume);
        }
    }

    private void OnClickBgmMute()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.MuteBGM();
        }
        else
        {
            RefreshUI();
        }
    }

    private void OnClickSfxMute()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.MuteSFX();
        }
        else
        {
            RefreshUI();
        }
    }

    private void OnChangedBgmVolume(float value)
    {
        if (_bgmGaugeImg != null)
        {
            _bgmGaugeImg.fillAmount = value;
        }

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.BGMVolume(value);
        }
    }

    private void OnChangedSfxVolume(float value)
    {
        if (_sfxGaugeImg != null)
        {
            _sfxGaugeImg.fillAmount = value;
        }

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.SFXVolume(value);
        }
    }

    private void ResolveSpeakerImages()
    {
        if (_resolvedBgmSpeakerImg == null)
        {
            _resolvedBgmSpeakerImg = ResolveSpeakerImage(_bgmMuteBtn, _bgmIconImg);
        }

        if (_resolvedSfxSpeakerImg == null)
        {
            _resolvedSfxSpeakerImg = ResolveSpeakerImage(_sfxMuteBtn, _sfxIconImg);
        }
    }

    private Image ResolveSpeakerImage(Button muteBtn, Image fallbackImg)
    {
        if (muteBtn != null && muteBtn.targetGraphic is Image targetImg && targetImg.sprite != null)
        {
            return targetImg;
        }

        if (fallbackImg != null && fallbackImg.sprite != null)
        {
            return fallbackImg;
        }

        if (muteBtn != null)
        {
            foreach (Image childImg in muteBtn.GetComponentsInChildren<Image>(true))
            {
                if (childImg != null && childImg.sprite != null)
                {
                    return childImg;
                }
            }
        }

        return fallbackImg;
    }

    private void ApplySpeakerSprite(Image targetImg, bool isMuted)
    {
        if (targetImg == null)
        {
            return;
        }

        Sprite sprite = isMuted ? _speakerMuteSprite : _speakerOnSprite;
        if (sprite != null)
        {
            targetImg.sprite = sprite;
        }

        targetImg.preserveAspect = true;
    }
}
