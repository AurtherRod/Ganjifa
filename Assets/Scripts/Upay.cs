using UnityEngine;

public class Upay : MonoBehaviour
{
    [SerializeField] TMPro.TextMeshProUGUI UpayText;

    void Start()
    {
        UpayText.text = GameManager.Instance.GetUpay();
    }
}
