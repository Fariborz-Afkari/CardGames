using UnityEngine;

namespace Hokm
{
    [CreateAssetMenu(fileName = "Player_", menuName = "Hokm/Player Definition")]
    public class PlayerDefinition : ScriptableObject
    {
        public int PlayerId;
        public string PlayerName;
        public int AvatarIndex;
        public bool IsHuman;
        public int BankCardCount;
    }
}