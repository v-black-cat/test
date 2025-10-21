using UnityEngine;
using UnityEngine.EventSystems;

public class ClickableArea : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private float progressIncrement = 10f;
    private GameManager gameManager;

    private void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (gameManager != null && !gameManager.IsStageCleared())
        {
            gameManager.OnClickableAreaClicked(progressIncrement);
        }
    }
}
