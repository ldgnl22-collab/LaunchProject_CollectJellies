using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary> 강제 업데이트 요청 팝업 (업데이트 → 스토어 앱 정보창, 종료/뒤로가기 → 앱 종료) </summary>
public class ForceUpdatePopup : MonoBehaviour
{
    private const string MARKET_URL_FORMAT = "market://details?id={0}";
    private const string WEB_STORE_URL_FORMAT = "https://play.google.com/store/apps/details?id={0}";

    [SerializeField] private Button _updateBtn;
    [SerializeField] private Button _quitBtn;

    private void Awake()
    {
        if (_updateBtn != null)
        {
            _updateBtn.onClick.AddListener(OnClickUpdate);
        }

        if (_quitBtn != null)
        {
            _quitBtn.onClick.AddListener(OnClickQuit);
        }
    }

    private void Update()
    {
        // 안드로이드 뒤로가기는 Input System에서 Escape 키로 들어옴
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            OnClickQuit();
        }
    }

    private void OnClickUpdate()
    {
        string packageId = Application.identifier;
        try
        {
            Application.OpenURL(string.Format(MARKET_URL_FORMAT, packageId));
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning($"[ForceUpdatePopup] 스토어 앱 열기 실패, 웹으로 대체: {ex.Message}");
            Application.OpenURL(string.Format(WEB_STORE_URL_FORMAT, packageId));
        }

        // 팝업은 닫지 않음 → 업데이트하지 않고 돌아오면 계속 차단
    }

    private void OnClickQuit()
    {
        Application.Quit();
    }
}
