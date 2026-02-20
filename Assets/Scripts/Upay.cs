using TMPro;
using UnityEngine;

public class Upay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI upayText;

    private void Awake()
    {
        if (upayText == null)
        {
            Debug.LogError("UpayText is not assigned in Upay component!");
        }
    }

    private void Start()
    {
        DisplayUpay();
    }

    private void DisplayUpay()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager instance is null! Cannot get Upay.");
            if (upayText != null)
            {
                upayText.text = "Error: GameManager not found";
            }
            return;
        }

        if (upayText != null)
        {
            upayText.text = GameManager.Instance.GetUpay();
        }
    }

    public void RefreshUpay()
    {
        DisplayUpay();
    }
}
