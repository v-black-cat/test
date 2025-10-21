using UnityEngine;
using UnityEngine.UI;

public class ProgressBar : MonoBehaviour
{
    [SerializeField] private Image fillImage;
    [SerializeField] private float maxValue = 100f;
    private float currentValue = 0f;

    public bool IsMax => currentValue >= maxValue;

    private void Start()
    {
        UpdateFillAmount();
    }

    public void AddProgress(float amount)
    {
        currentValue = Mathf.Min(currentValue + amount, maxValue);
        UpdateFillAmount();
    }

    public void ResetProgress()
    {
        currentValue = 0f;
        UpdateFillAmount();
    }

    private void UpdateFillAmount()
    {
        if (fillImage != null)
        {
            fillImage.fillAmount = currentValue / maxValue;
        }
    }

    public float GetProgress()
    {
        return currentValue;
    }
}
