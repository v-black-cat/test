using UnityEngine;
using UnityEngine.UI;

public class TitleManager : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private Button settingsButton;

    private void Start()
    {
        if (startButton != null)
        {
            startButton.onClick.AddListener(OnStartButtonClicked);
        }

        if (settingsButton != null)
        {
            settingsButton.onClick.AddListener(OnSettingsButtonClicked);
        }
    }

    private void OnStartButtonClicked()
    {
        // ゲームシーン1へ移動
        if (SceneTransition.Instance != null)
        {
            SceneTransition.Instance.LoadScene("GameScene1");
        }
    }

    private void OnSettingsButtonClicked()
    {
        // 設定画面へ移動
        if (SceneTransition.Instance != null)
        {
            SceneTransition.Instance.LoadScene("SettingsScene");
        }
    }

    private void OnDestroy()
    {
        if (startButton != null)
        {
            startButton.onClick.RemoveListener(OnStartButtonClicked);
        }

        if (settingsButton != null)
        {
            settingsButton.onClick.RemoveListener(OnSettingsButtonClicked);
        }
    }
}
