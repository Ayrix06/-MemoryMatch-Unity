
using UnityEngine;

public class MemoryCard : MonoBehaviour
{
    [SerializeField] private GameObject cardBackSymbol;
    [SerializeField] private GameObject cardFrontImage;

    public int cardId;

    private bool isFaceUp = false;

    public void FlipCard()
    {
        if (isFaceUp)
            return;

        isFaceUp = true;

        cardBackSymbol.SetActive(false);
        cardFrontImage.SetActive(true);

        GameManager.Instance.CardSelected(this);
    }

    public void FlipBack()
    {
        isFaceUp = false;

        cardBackSymbol.SetActive(true);
        cardFrontImage.SetActive(false);
    }
}
