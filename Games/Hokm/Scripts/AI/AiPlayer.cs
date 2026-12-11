using System.Collections.Generic;

namespace Hokm
{
    public class AiPlayer
    {
        private readonly AiDifficulty _level;
        private readonly System.Random _rng = new System.Random();

        public AiPlayer(AiDifficulty level) { _level = level; }

        public CardDefinition ChooseCard(PlayerData self, List<CardDefinition> trick, CardSuit trump, GameEngine engine)
        {
            var legal = new List<CardDefinition>();
            foreach (var c in self.Hand)
                if (engine.CanPlayCard(self, c, trick)) legal.Add(c);

            if (legal.Count == 0) return null;
            if (legal.Count == 1) return legal[0];

            switch (_level)
            {
                case AiDifficulty.Random: return legal[_rng.Next(legal.Count)];
                case AiDifficulty.Easy:   return PickLowest(legal, trump);
                case AiDifficulty.Medium: return PickMedium(legal, trick, trump);
                default:                  return PickHard(self, legal, trick, trump);
            }
        }

        private CardDefinition PickLowest(List<CardDefinition> legal, CardSuit trump)
        {
            CardDefinition best = legal[0];
            int bestCost = CostOf(best, trump);
            for (int i = 1; i < legal.Count; i++)
            {
                int cost = CostOf(legal[i], trump);
                if (cost < bestCost) { best = legal[i]; bestCost = cost; }
            }
            return best;
        }

        private int CostOf(CardDefinition c, CardSuit trump)
            => c.Value + (c.Claw == trump ? 100 : 0);

        private CardDefinition PickMedium(List<CardDefinition> legal, List<CardDefinition> trick, CardSuit trump)
        {
            if (trick.Count == 0) return PickLowest(legal, trump);

            var lead = trick[0].Claw;
            bool trumpPlayed = false;
            CardDefinition strongest = trick[0];
            foreach (var c in trick)
            {
                if (c.Claw == trump) trumpPlayed = true;
                if (IsStronger(c, strongest, lead, trump)) strongest = c;
            }

            foreach (var c in legal)
                if (IsStronger(c, strongest, lead, trump)) return c;

            return PickLowest(legal, trump);
        }

        private CardDefinition PickHard(PlayerData self, List<CardDefinition> legal, List<CardDefinition> trick, CardSuit trump)
        {
            // اگر شروع‌کننده است: یک خال غیرحکم قوی بازی کن
            if (trick.Count == 0)
            {
                CardDefinition best = null;
                foreach (var c in legal)
                    if (c.Claw != trump && (best == null || c.Value > best.Value)) best = c;
                return best ?? PickLowest(legal, trump);
            }
            return PickMedium(legal, trick, trump);
        }

        private bool IsStronger(CardDefinition a, CardDefinition b, CardSuit lead, CardSuit trump)
        {
            bool aT = a.Claw == trump, bT = b.Claw == trump;
            if (aT && !bT) return true;
            if (!aT && bT) return false;
            if (aT && bT) return a.Value > b.Value;
            bool aL = a.Claw == lead, bL = b.Claw == lead;
            if (aL && !bL) return true;
            if (!aL && bL) return false;
            return a.Value > b.Value;
        }
    }
}