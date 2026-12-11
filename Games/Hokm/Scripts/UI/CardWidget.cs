using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace Hokm
{
    public class CardWidget : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private Image cardImage;
        [SerializeField] private Image backImage;
        [SerializeField] private Text  cardLabel;
        [SerializeField] private Button button;

        public CardDefinition Card { get; private set; }
        public System.Action<CardWidget> OnClicked;

        private bool _interactable = true;

        public void Bind(CardDefinition card, bool faceUp = true)
        {
            Card = card;
            if (cardImage) { cardImage.sprite = card ? card.Image : null; cardImage.enabled = faceUp; }
            if (backImage) backImage.enabled = !faceUp;
            if (cardLabel) cardLabel.text = card ? card.Name : string.Empty;
        }

        public void SetInteractable(bool value)
        {
            _interactable = value;
            if (button) button.interactable = value;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!_interactable || Card == null) return;
            OnClicked?.Invoke(this);
        }
    }
}