using System.Collections;
using UnityEngine;

public enum Card
{
    Matsya,
    Kurma,
    Varaha,
    Narasimha,
    Vamana,
    Parashurama,
    Rama,
    Krishna,
    Buddha,
    Kalki
}

public enum TimePeriod
{
    Day,
    Night
}

[System.Serializable]
public class CardUpay
{
    public Card Card;
    public string[] DayUpay;
    public string[] NightUpay;
}



public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public Card SelectedCard;
    public TimePeriod SelectedTimePeriod;

    public CardUpay[] CardUpays;

    [SerializeField] GameObject GanjifaToTimeTransitionPanel;
    [SerializeField] GameObject TimeToUpayTransitionPanel;

    [SerializeField] float TransitionDuration = 5f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(Instance.gameObject);
            Instance = this;
        }
    }

    public void SelectCard(Card card)
    {
        SelectedCard = card;
        Debug.Log($"Selected Card: {SelectedCard}");
    }

    public void SelectTimePeriod(TimePeriod timePeriod)
    {
        SelectedTimePeriod = timePeriod;
        Debug.Log($"Selected Time Period: {SelectedTimePeriod}");
    }

    public void Transition_GanjifaToTime()
    {
        StartCoroutine(GanjifaToTimeTransition());
    }

    public void Transition_TimeToUpay()
    {
        StartCoroutine(TimeToUpayTransition());
    }

    public void ReloadScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }


    IEnumerator GanjifaToTimeTransition()
    {
        GanjifaToTimeTransitionPanel.SetActive(true);
        yield return new WaitForSeconds(TransitionDuration); // Simulate a delay for the transition
        GanjifaToTimeTransitionPanel.SetActive(false);
    }

    IEnumerator TimeToUpayTransition()
    {
        TimeToUpayTransitionPanel.SetActive(true);
        yield return new WaitForSeconds(TransitionDuration); // Simulate a delay for the transition
        TimeToUpayTransitionPanel.SetActive(false);
    }

    public string GetUpay()
    {
        return SelectedTimePeriod == TimePeriod.Day
            ? CardUpays[(int)SelectedCard].DayUpay[Random.Range(0, CardUpays[(int)SelectedCard].DayUpay.Length)]
            : CardUpays[(int)SelectedCard].NightUpay[Random.Range(0, CardUpays[(int)SelectedCard].NightUpay.Length)];
    }
}
