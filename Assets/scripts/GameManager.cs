
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private MemoryCard firstCard;
    private MemoryCard secondCard;

    private int moves = 0;
    private int matchedPairs = 0;

    private bool canChoose = true;

    private void Awake()
    {
        Instance = this;
    }

    public void CardSelected(MemoryCard card)
    {
        if (!canChoose)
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
                Debug.Log("You Win!");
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
}
