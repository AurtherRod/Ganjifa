using TMPro;
using UnityEngine;

public class CardSelector : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI tMPro;

    public void SetCardText(int i)
    {
        GameManager.Instance.SelectCard(GameManager.Instance.CardUpays[i].Card);
        tMPro.text = GameManager.Instance.CardUpays[i].Card.ToString();
    }

    public void SetTimePeriodText(int i)
    {
        GameManager.Instance.SelectedTimePeriod = (TimePeriod)i;
        tMPro.text = GameManager.Instance.SelectedTimePeriod.ToString();
    }
}
