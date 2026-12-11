using UnityEngine;

namespace Hokm
{
    [CreateAssetMenu(fileName = "Card_", menuName = "Hokm/Card Definition")]
    public class CardDefinition : ScriptableObject
    {
        public int CardId;
        public string Name;
        public Sprite Image;
        public CardType CardType;      // رتبه
        public int Value;              // 2..14
        public CardSuit Claw;          // خال
        public string Description;
        public bool immediate;
        public bool WithDead;
    }
}