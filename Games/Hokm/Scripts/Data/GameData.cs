using System.Collections.Generic;

namespace Hokm
{
    public class GameData
    {
        public GameMode Mode;
        public AiDifficulty Difficulty;
        public float Speed = 1f;

        public List<PlayerData> Players = new List<PlayerData>();
        public CardSuit Trump;
        public bool TrumpChosen;
        public int HakemIndex;
        public int LeaderIndex;
        public int RoundNumber = 1;

        public int[] TeamScores = new int[2];
        public int[] TeamTricks = new int[2];

        public readonly List<CardDefinition> CurrentTrick = new List<CardDefinition>();
        public readonly List<int> CurrentTrickPlayerIndices = new List<int>();

        public bool GameOver;
        public int WinnerTeam = -1;
    }
}