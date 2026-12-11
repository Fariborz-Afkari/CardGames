using System.Collections.Generic;
using UnityEngine;

namespace Hokm
{
    public class GameEngine
    {
        public List<CardDefinition> BuildShuffledDeck(List<CardDefinition> source)
        {
            var deck = new List<CardDefinition>(source);
            for (int i = deck.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (deck[i], deck[j]) = (deck[j], deck[i]);
            }
            return deck;
        }

        /// قانون پیروی از خال
        public bool CanPlayCard(PlayerData player, CardDefinition card, List<CardDefinition> trick)
        {
            if (card == null) return false;
            if (trick == null || trick.Count == 0) return true;

            var lead = trick[0].Claw;
            bool hasLead = player.Hand.Exists(c => c.Claw == lead);
            return !hasLead || card.Claw == lead;
        }

        /// برنده یک دست را برمی‌گرداند (index داخل trick)
        public int ResolveTrickWinnerIndex(List<CardDefinition> trick, CardSuit trump)
        {
            if (trick.Count == 0) return -1;
            var lead = trick[0].Claw;
            int best = 0;

            for (int i = 1; i < trick.Count; i++)
            {
                var c = trick[i];
                var w = trick[best];
                bool cTrump = c.Claw == trump;
                bool wTrump = w.Claw == trump;

                if (cTrump && !wTrump) best = i;
                else if (cTrump && wTrump) { if (c.Value > w.Value) best = i; }
                else if (!cTrump && !wTrump)
                {
                    bool cLead = c.Claw == lead;
                    bool wLead = w.Claw == lead;
                    if (cLead && !wLead) best = i;
                    else if (cLead && wLead && c.Value > w.Value) best = i;
                }
            }
            return best;
        }

        /// امتیاز راند
        /// 1 = برد عادی / 2 = کوت / 3 = بارکوت
        public int ComputeRoundPoints(int[] teamTricks, int winningTeam, int totalTricks)
        {
            int loser = 1 - winningTeam;
            if (teamTricks[loser] == 0 && teamTricks[winningTeam] == totalTricks) return 3; // بارکوت
            if (teamTricks[loser] == 0) return 2;                                           // کوت
            return 1;
        }
    }
}