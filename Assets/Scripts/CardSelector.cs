using TMPro;
using UnityEngine;

public class CardSelector : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI tMPro;

    private void Awake()
    {
        if (tMPro == null)
        {
            Debug.LogError("TextMeshProUGUI is not assigned in CardSelector!");
        }
    }

    public void SetCardText(int index)
    {
        if (!ValidateGameManager()) return;
        if (GameManager.Instance.CardUpays == null || GameManager.Instance.CardUpays.Length == 0)
        {
            Debug.LogError("CardUpays array is empty! Configure it in GameManager Inspector.");
            return;
        }
        if (!ValidateIndex(index, GameManager.Instance.CardUpays.Length)) return;

        Card selectedCard = GameManager.Instance.CardUpays[index].Card;
        GameManager.Instance.SelectCard(selectedCard);
        
        if (tMPro != null)
        {
            tMPro.text = selectedCard.ToString();
        }
    }

    public void SetTimePeriodText(int index)
    {
        if (!ValidateGameManager()) return;
        if (!ValidateIndex(index, System.Enum.GetValues(typeof(TimePeriod)).Length)) return;

        TimePeriod timePeriod = (TimePeriod)index;
        GameManager.Instance.SelectTimePeriod(timePeriod);
        
        if (tMPro != null)
        {
            tMPro.text = timePeriod.ToString();
        }
    }

    private bool ValidateGameManager()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager instance is null!");
            return false;
        }
        return true;
    }

    private bool ValidateIndex(int index, int maxLength)
    {
        if (index < 0 || index >= maxLength)
        {
            Debug.LogError($"Invalid index: {index}. Must be between 0 and {maxLength - 1}");
            return false;
        }
        return true;
    }
}
