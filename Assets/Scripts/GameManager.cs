using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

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
    Kalki,
    Day,
    Night
}

public enum TimePeriod
{
    Day,
    Night
}

[Serializable]
public class CardUpay
{
    public Card Card;
    public Sprite CardSprite;
    public string[] DayUpay;
    public string[] NightUpay;

    public bool IsValid()
    {
        if (Card == Card.Day || Card == Card.Night)
        {
            return true;
        }
        return DayUpay != null && DayUpay.Length > 0 && NightUpay != null && NightUpay.Length > 0;
    }
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public event Action<Card> OnCardSelected;
    public event Action<TimePeriod> OnTimePeriodSelected;
    public event Action OnTransitionStarted;
    public event Action OnTransitionCompleted;

    public Card SelectedCard { get; private set; }
    public TimePeriod SelectedTimePeriod { get; private set; }

    [SerializeField] private CardUpay[] cardUpays;
    [SerializeField] private GameObject transitionPanel;
    [SerializeField] private UnityEngine.UI.Image transitionImage;
    [SerializeField] private float transitionDuration = 5f;

    public CardUpay[] CardUpays => cardUpays;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Destroy(Instance.gameObject);
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        ValidateCardUpays();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        RefreshTransitionPanel();
    }

    private void RefreshTransitionPanel()
    {
        GameObject panel = GameObject.Find("TransitionPanel");
        if (panel != null)
        {
            transitionPanel = panel;
            Debug.Log("TransitionPanel found and assigned!");
        }
        else
        {
            Debug.LogWarning("TransitionPanel not found in scene!");
        }
        
        GameObject imageObj = GameObject.Find("TransitionImageIcon");
        if (imageObj != null)
        {
            transitionImage = imageObj.GetComponent<UnityEngine.UI.Image>();
            Debug.Log("TransitionImageIcon found and assigned!");
        }
        else
        {
            Debug.LogWarning("TransitionImageIcon not found in scene!");
        }
    }

    private void ValidateCardUpays()
    {
        if (cardUpays == null || cardUpays.Length == 0)
        {
            Debug.LogError("CardUpays array is not configured!");
            return;
        }

        for (int i = 0; i < cardUpays.Length; i++)
        {
            if (!cardUpays[i].IsValid())
            {
                Debug.LogError($"CardUpay at index {i} ({cardUpays[i].Card}) has invalid data!");
            }
        }
    }

    public void SelectCard(Card card)
    {
        SelectedCard = card;
        OnCardSelected?.Invoke(card);
        Debug.Log($"Selected Card: {SelectedCard}");
    }

    public void SelectTimePeriod(TimePeriod timePeriod)
    {
        SelectedTimePeriod = timePeriod;
        OnTimePeriodSelected?.Invoke(timePeriod);
        Debug.Log($"Selected Time Period: {SelectedTimePeriod}");
    }

    public void Transition_GanjifaToTime()
    {
        RefreshTransitionPanel();
        if (transitionPanel != null)
        {
            StartCoroutine(GanjifaToTimeTransition());
        }
        else
        {
            Debug.LogWarning("TransitionPanel is not assigned!");
        }
    }

    public void Transition_TimeToUpay()
    {
        RefreshTransitionPanel();
        if (transitionPanel != null)
        {
            StartCoroutine(TimeToUpayTransition());
        }
        else
        {
            Debug.LogWarning("TransitionPanel is not assigned!");
        }
    }

    public void ReloadScene()
    {
        SceneManager.LoadScene(0);
    }

    private IEnumerator GanjifaToTimeTransition()
    {
        OnTransitionStarted?.Invoke();
        if (transitionImage != null)
        {
            transitionImage.sprite = GetCurrentSelectionSprite();
        }
        transitionPanel.SetActive(true);
        yield return new WaitForSeconds(transitionDuration);
        transitionPanel.SetActive(false);
        OnTransitionCompleted?.Invoke();
    }

    private IEnumerator TimeToUpayTransition()
    {
        OnTransitionStarted?.Invoke();
        if (transitionImage != null)
        {
            transitionImage.sprite = GetTimePeriodSprite();
        }
        transitionPanel.SetActive(true);
        yield return new WaitForSeconds(transitionDuration);
        transitionPanel.SetActive(false);
        OnTransitionCompleted?.Invoke();
    }

    public string GetUpay()
    {
        if (cardUpays == null || cardUpays.Length == 0)
        {
            Debug.LogError("CardUpays is not configured!");
            return "Error: No upays available";
        }

        int cardIndex = (int)SelectedCard;
        if (cardIndex < 0 || cardIndex >= cardUpays.Length)
        {
            Debug.LogError($"Invalid card index: {cardIndex}");
            return "Error: Invalid card";
        }

        CardUpay selectedCardUpay = cardUpays[cardIndex];
        string[] upayArray = SelectedTimePeriod == TimePeriod.Day ? selectedCardUpay.DayUpay : selectedCardUpay.NightUpay;

        if (upayArray == null || upayArray.Length == 0)
        {
            Debug.LogError($"No upays available for {SelectedCard} during {SelectedTimePeriod}");
            return "Error: No upay available";
        }

        string upay = upayArray[UnityEngine.Random.Range(0, upayArray.Length)];
        return $" \"{upay}\" ";
    }

    public Sprite GetCurrentSelectionSprite()
    {
        if (cardUpays == null || cardUpays.Length == 0) return null;

        int cardIndex = (int)SelectedCard;
        if (cardIndex < 0 || cardIndex >= cardUpays.Length) return null;

        return cardUpays[cardIndex].CardSprite;
    }

    public Sprite GetTimePeriodSprite()
    {
        if (cardUpays == null || cardUpays.Length == 0) return null;

        Card timePeriodCard = SelectedTimePeriod == TimePeriod.Day ? Card.Day : Card.Night;
        int timePeriodIndex = (int)timePeriodCard;
        
        if (timePeriodIndex >= 0 && timePeriodIndex < cardUpays.Length)
        {
            return cardUpays[timePeriodIndex].CardSprite;
        }
        return null;
    }
}
