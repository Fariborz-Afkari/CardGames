using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Hokm
{
    public class GameFlowController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameUIController ui;
        [SerializeField] private List<CardDefinition> allCardDefinitions;
        [SerializeField] private PlayerDefinition humanDefinition;
        [SerializeField] private List<PlayerDefinition> aiDefinitions;

        public GameData Data { get; private set; }
        public GameState State { get; private set; }
        public GameEngine Engine { get; private set; }
        public bool HasActiveGame => Data != null && State != null && State.IsRunning;

        private AiPlayer[] _ai;
        private Coroutine _flow;

        private void Awake()
        {
            State  = new GameState();
            Engine = new GameEngine();
        }

        public void StartNewGame(GameMode mode, AiDifficulty diff, float speed)
        {
            StopFlow();

            Data = new GameData { Mode = mode, Difficulty = diff, Speed = Mathf.Max(0.2f, speed) };

            int count = mode == GameMode.TwoPlayer ? 2 : 4;
            Data.Players.Clear();
            Data.Players.Add(new PlayerData(humanDefinition, 0));       // team 0
            for (int i = 1; i < count; i++)
            {
                var def = aiDefinitions[(i - 1) % aiDefinitions.Count];
                Data.Players.Add(new PlayerData(def, i % 2));
            }

            _ai = new AiPlayer[count];
            for (int i = 1; i < count; i++) _ai[i] = new AiPlayer(diff);

            Data.HakemIndex = Random.Range(0, count);
            Data.TeamScores[0] = Data.TeamScores[1] = 0;
            Data.RoundNumber = 1;

            State.Reset();
            State.IsRunning = true;

            ui.BuildPlayers(Data);
            ui.SetHakem(Data.HakemIndex);   // نشانگر حاکم از ابتدا روی حاکم باشد
            ui.ShowStartPanels(false);
            ui.UpdateContinueButton();

            _flow = StartCoroutine(RunGame());
        }

        public void StopFlow()
        {
            if (_flow != null) { StopCoroutine(_flow); _flow = null; }
            if (State != null) State.IsRunning = false;
            if (ui != null) { ui.ClearTurnIndicators(); ui.SetHakem(-1); }
        }

        // ────────────────────────────────────────────── Game Loop
        private IEnumerator RunGame()
        {
            while (!Data.GameOver)
                yield return RunRound();

            ui.ShowWinner(Data.WinnerTeam);
            State.IsRunning = false;
            ui.UpdateContinueButton();
        }

        private IEnumerator RunRound()
        {
            // reset
            Data.TeamTricks[0] = Data.TeamTricks[1] = 0;
            Data.CurrentTrick.Clear();
            Data.CurrentTrickPlayerIndices.Clear();
            Data.TrumpChosen = false;
            foreach (var p in Data.Players) { p.Hand.Clear(); p.TricksWon = 0; p.IsHakem = false; }
            ui.ClearAllCards();
            ui.ShowNotification($"دست {Data.RoundNumber}");

            // shuffle + deal 13 each
            var deck = Engine.BuildShuffledDeck(allCardDefinitions);
            int idx = 0;
            for (int r = 0; r < 13; r++)
                for (int p = 0; p < Data.Players.Count; p++)
                    Data.Players[p].Hand.Add(deck[idx++]);

            ui.RefreshHand(Data.Players[0]);
            ui.PlayDeal();
            yield return Wait(0.4f);

            // hakem & trump
            Data.Players[Data.HakemIndex].IsHakem = true;
            if (Data.Players[Data.HakemIndex].IsHuman)
            {
                ui.ShowNotification("حکم را انتخاب کنید");
                ui.PromptTrumpChoice(OnHumanTrumpChosen);
                while (!Data.TrumpChosen) yield return null;
            }
            else
            {
                yield return Wait(0.7f);
                Data.Trump = ChooseAiTrump(Data.Players[Data.HakemIndex]);
                Data.TrumpChosen = true;
            }
            ui.SetHakem(Data.HakemIndex);
            ui.SetCurrentTurn(Data.HakemIndex);
            ui.UpdateAllCardCounts(Data);
            ui.ShowTrump(Data.Trump);
            yield return Wait(0.5f);

            // tricks
            Data.LeaderIndex = Data.HakemIndex;
            int totalTricks = 13;
            while (Data.TeamTricks[0] < 7 && Data.TeamTricks[1] < 7)
                yield return RunTrick();

            // round scoring
            int winnerTeam = Data.TeamTricks[0] >= 7 ? 0 : 1;
            int pts = Engine.ComputeRoundPoints(Data.TeamTricks, winnerTeam, totalTricks);
            Data.TeamScores[winnerTeam] += pts;
            ui.ShowNotification($"تیم {winnerTeam + 1} راند را برد (+{pts}) | امتیاز: {Data.TeamScores[0]} - {Data.TeamScores[1]}");
            yield return Wait(1.3f);

            if (Data.TeamScores[0] >= 7 || Data.TeamScores[1] >= 7)
            {
                Data.GameOver = true;
                Data.WinnerTeam = Data.TeamScores[0] >= 7 ? 0 : 1;
            }
            else
            {
                Data.RoundNumber++;
                Data.HakemIndex = winnerTeam;
            }
        }

        private IEnumerator RunTrick()
        {
            Data.CurrentTrick.Clear();
            Data.CurrentTrickPlayerIndices.Clear();

            for (int turn = 0; turn < Data.Players.Count; turn++)
            {
                int pi = (Data.LeaderIndex + turn) % Data.Players.Count;
                var player = Data.Players[pi];
                ui.SetCurrentTurn(pi);

                if (player.IsHuman)
                {
                    State.IsWaitingForHumanInput = true;
                    ui.ShowNotification("کارت خود را انتخاب کنید");
                    CardDefinition played = null;
                    ui.RequestCardChoice(Engine, player, Data.CurrentTrick, Data.Trump, c => played = c);
                    while (played == null) yield return null;
                    State.IsWaitingForHumanInput = false;

                    player.Hand.Remove(played);
                    Data.CurrentTrick.Add(played);
                    Data.CurrentTrickPlayerIndices.Add(pi);
                    ui.RefreshHand(player);
                    yield return ui.AnimateCardToBoard(played, turn);
                    yield return Wait(2f);  // طبق توضیح سند: ۲ ثانیه صبر بعد از پخش کارت
                }
                else
                {
                    yield return Wait(0.45f);
                    var card = _ai[pi].ChooseCard(player, Data.CurrentTrick, Data.Trump, Engine);
                    if (card == null) card = player.Hand[0];

                    player.Hand.Remove(card);
                    Data.CurrentTrick.Add(card);
                    Data.CurrentTrickPlayerIndices.Add(pi);
                    ui.RefreshHand(Data.Players[0]);
                    yield return ui.AnimateCardToBoard(card, turn);
                    yield return Wait(0.35f);
                }
                ui.UpdatePlayerCardCount(pi, player.Hand.Count);   // ← به‌روزرسانی تعداد کارت
            }

            yield return Wait(0.35f);
            int winIdx = Engine.ResolveTrickWinnerIndex(Data.CurrentTrick, Data.Trump);
            int winnerPi = Data.CurrentTrickPlayerIndices[winIdx];
            var winner = Data.Players[winnerPi];
            winner.TricksWon++;
            Data.TeamTricks[winner.TeamId]++;

            ui.HighlightTrickWinner(winnerPi);
            ui.AddToWinCards(winner.TeamId, Data.CurrentTrick[winIdx]);
            // نشانگر روی برنده دست باقی می‌ماند و در شروع دست بعد باز به‌روزرسانی می‌شود
            ui.SetCurrentTurn(winnerPi);
            yield return Wait(0.8f);

            Data.LeaderIndex = winnerPi;
            ui.ClearBoard();
        }

        // ────────────────────────────────────────────── helpers
        private void OnHumanTrumpChosen(CardSuit suit)
        {
            Data.Trump = suit;
            Data.TrumpChosen = true;
            ui.ShowTrump(suit);
        }

        private CardSuit ChooseAiTrump(PlayerData hakem)
        {
            int[] counts = new int[4];
            foreach (var c in hakem.Hand) counts[(int)c.Claw]++;
            int best = 0;
            for (int i = 1; i < 4; i++) if (counts[i] > counts[best]) best = i;
            return (CardSuit)best;
        }

        private IEnumerator Wait(float seconds)
        {
            float t = 0;
            while (t < seconds)
            {
                if (State == null || !State.IsPaused) t += Time.deltaTime;
                yield return null;
            }
        }
    }
}