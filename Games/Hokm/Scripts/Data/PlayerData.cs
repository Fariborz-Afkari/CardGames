using System.Collections.Generic;

namespace Hokm
{
    public class PlayerData
    {
        public int PlayerId;
        public string PlayerName;
        public int AvatarIndex;
        public bool IsHuman;
        public int BankCardCount;
        public int TeamId;
        public bool IsHakem;
        public int TricksWon;
        public readonly List<CardDefinition> Hand = new List<CardDefinition>();

        public PlayerData(PlayerDefinition def, int teamId)
        {
            PlayerId     = def.PlayerId;
            PlayerName   = def.PlayerName;
            AvatarIndex  = def.AvatarIndex;
            IsHuman      = def.IsHuman;
            BankCardCount = def.BankCardCount;
            TeamId       = teamId;
        }
    }
}