using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private ProgressBar progressBar;
    [SerializeField] private Button stageClearButton;
    [SerializeField] private Image mainIllustration;

    [Header("Illustrations")]
    [SerializeField] private Sprite normalIllustration;
    [SerializeField] private Sprite clearedIllustration;

    [Header("Scene Settings")]
    [SerializeField] private string nextSceneName;
    [SerializeField] private float delayBeforeNextScene = 10f;

    private bool stageCleared = false;

    private void Start()
    {
        // 初期化
        if (stageClearButton != null)
        {
            stageClearButton.gameObject.SetActive(false);
            stageClearButton.onClick.AddListener(OnStageClearButtonClicked);
        }

        if (mainIllustration != null && normalIllustration != null)
        {
            mainIllustration.sprite = normalIllustration;
        }
    }

    public void OnClickableAreaClicked(float progressIncrement)
    {
        if (stageCleared || progressBar == null)
        {
            return;
        }

        // プログレスバーを増加
        progressBar.AddProgress(progressIncrement);

        // MAXになったらステージクリアボタンを表示
        if (progressBar.IsMax && stageClearButton != null)
        {
            stageClearButton.gameObject.SetActive(true);
        }
    }

    private void OnStageClearButtonClicked()
    {
        if (stageCleared)
        {
            return;
        }

        stageCleared = true;

        // イラストを変更
        if (mainIllustration != null && clearedIllustration != null)
        {
            mainIllustration.sprite = clearedIllustration;
        }

        // ステージクリアボタンを非表示
        if (stageClearButton != null)
        {
            stageClearButton.gameObject.SetActive(false);
        }

        // 10秒後に次のシーンへ移動
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            StartCoroutine(MoveToNextSceneAfterDelay());
        }
    }

    private IEnumerator MoveToNextSceneAfterDelay()
    {
        yield return new WaitForSeconds(delayBeforeNextScene);

        if (SceneTransition.Instance != null)
        {
            SceneTransition.Instance.LoadScene(nextSceneName);
        }
    }

    public bool IsStageCleared()
    {
        return stageCleared;
    }

    private void OnDestroy()
    {
        if (stageClearButton != null)
        {
            stageClearButton.onClick.RemoveListener(OnStageClearButtonClicked);
        }
    }
}
