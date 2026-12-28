using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary> 타이틀 씬(00_Tilte) UI 컨트롤러 </summary>
public class TitleSceneUI : MonoBehaviour
{
    [Header("Title Window UI")]
    [SerializeField] private Button _gameStartBtn;

    private void Awake()
    {
        if (_gameStartBtn != null)
        {
            _gameStartBtn.onClick.AddListener(OnClickGameStart);
        }
    }

    private void Start()
    {
        if (WindowManager.Instance != null)
        {
            WindowManager.Instance.ShowWindow(EWindowType.Title);
        }

        BindUpdateCheck();
    }

    private void OnDestroy()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.OnUpdateCheckFinished -= HandleUpdateCheckFinished;
        }
    }

    /// <summary> 업데이트 확인이 끝나기 전에는 게임 시작 버튼 잠금 </summary>
    private void BindUpdateCheck()
    {
        UIManager uiManager = UIManager.Instance;
        if (uiManager == null || uiManager.IsUpdateCheckDone)
        {
            SetGameStartInteractable(uiManager == null || !uiManager.IsUpdateRequired);
            return;
        }

        SetGameStartInteractable(false);
        uiManager.OnUpdateCheckFinished += HandleUpdateCheckFinished;
    }

    private void HandleUpdateCheckFinished(bool isUpdateRequired)
    {
        SetGameStartInteractable(!isUpdateRequired);
    }

    private void SetGameStartInteractable(bool interactable)
    {
        if (_gameStartBtn != null)
        {
            _gameStartBtn.interactable = interactable;
        }
    }

    /// <summary> 게임 시작 버튼 클릭 시 로딩 연출과 함께 로비 씬으로 이동 </summary>
    private void OnClickGameStart()
    {
        // 사운드 실행 임시 주석 처리
        /*
        try
        {
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlaySFX(SFXType.Button);
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning($"[TitleSceneUI] SoundManager 재생 실패: {ex.Message}");
        }
        */

        if (WindowManager.Instance != null)
        {
            WindowManager.Instance.LoadSceneWithLoading("01_Lobby");
        }
        else
        {
            SceneManager.LoadScene("01_Lobby");
        }
    }
}
