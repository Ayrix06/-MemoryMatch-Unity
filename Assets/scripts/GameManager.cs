
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private MemoryCard firstCard;
    private MemoryCard secondCard;

    private int moves = 0;
    private int matchedPairs = 0;

    private bool canChoose = true;
    private float timeRemaining = 120f;
    private bool gameOver = false;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private GameObject gameOverText;
     [SerializeField] private GameObject winText;
     [SerializeField] private TMP_Text movesText;
     [SerializeField] private GameObject restartButton;
    private void Awake()
    {
        Instance = this;
    }

    public void CardSelected(MemoryCard card)
    {
      if (!canChoose || gameOver)
    return;

        if (firstCard == null)
        {
            firstCard = card;
            return;
        }

        if (secondCard == null)
        {
            secondCard = card;
            moves++;
            movesText.text = "MOVES: " + moves;

            CheckMatch();
        }
    }

    private void CheckMatch()
    {
        if (firstCard.cardId == secondCard.cardId)
        {
            firstCard = null;
            secondCard = null;
            matchedPairs++;

            Debug.Log("Match found!");

          if (matchedPairs == 8)
{
    winText.SetActive(true);
    restartButton.SetActive(true);
    Debug.Log("You Win!");
}
        }
        else
        {
            canChoose = false;
            Invoke(nameof(FlipCardsBack), 1f);
        }
    }

    private void FlipCardsBack()
    {
        firstCard.FlipBack();
        secondCard.FlipBack();

        firstCard = null;
        secondCard = null;

        canChoose = true;
    }
   
private void Update()
{
    if (gameOver)
        return;

    timeRemaining -= Time.deltaTime;
    timeRemaining = Mathf.Max(0f, timeRemaining);

    int minutes = Mathf.FloorToInt(timeRemaining / 60f);
    int seconds = Mathf.FloorToInt(timeRemaining % 60f);

    timerText.text = $"TIME: {minutes:00}:{seconds:00}";

    if (timeRemaining <= 0)
    {
        gameOver = true;
        gameOverText.SetActive(true);
        restartButton.SetActive(true);
        Debug.Log("Time's up! Game Over!");
    }
}
public void RestartGame()
{
    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
}
}
