using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Hokm
{
    public class GameUIController : MonoBehaviour
    {
        [Header("Scene")]
        [SerializeField] private Button sceneBackButton;
        [SerializeField] private Text notificationText;

        [Header("Player Area")]
        [SerializeField] private RectTransform playerArea;
        [SerializeField] private GameObject playerPanelPrefab;

        [Header("Board")]
        [SerializeField] private Image[] boardSlots = new Image[4];   // Slot_00..03

        [Header("Player Banks (13)")]
        [SerializeField] private CardWidget[] bankCards = new CardWidget[13];

        [Header("Win Cards (one per team)")]
        [SerializeField] private RectTransform[] winCardsAreas = new RectTransform[2];

        [Header("Start Panel")]
        [SerializeField] private GameObject startPanel;
        [SerializeField] private Button newGameButton;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button helpButton;
        [SerializeField] private Button groupGameButton;
        [SerializeField] private Button startPanelBackButton;
        [SerializeField] private string mainSceneName = "Main";

        [Header("New Game Panel")]
        [SerializeField] private GameObject newGamePanel;
        [SerializeField] private Slider playerNumSlider;
        [SerializeField] private Text   lblNumPlayer;
        [SerializeField] private Slider hardnessSlider;
        [SerializeField] private Text   lblHardness;
        [SerializeField] private Slider speedSlider;
        [SerializeField] private Button startButton;
        [SerializeField] private Button newGamePanelBackButton;

        [Header("Help / Group")]
        [SerializeField] private GameObject helpPanel;
        [SerializeField] private Button helpPanelBackButton;
        [SerializeField] private GameObject groupGamePanel;
        [SerializeField] private Button groupGamePanelBackButton;

        [Header("Trump Panel")]
        [SerializeField] private GameObject trumpPanel;
        [SerializeField] private Button[] trumpSuitButtons = new Button[4]; // Spades/Hearts/Diamonds/Clubs

        [Header("Misc")]
        [SerializeField] private UiAudio uiAudio;
        [SerializeField] private UiAnimation uiAnimation;

        private GameFlowController _flow;
        private Action<CardSuit> _trumpCallback;
        private Action<CardDefinition> _cardCallback;

        private readonly List<PlayerPanel> _playerPanels = new List<PlayerPanel>();
        private readonly Dictionary<int, int> _winSlotIndex = new Dictionary<int, int>();

        // ───────────────────────────────────────────── lifecycle
        private void Awake()
        {
            _flow = FindObjectOfType<GameFlowController>();
            if (!uiAudio) uiAudio = FindObjectOfType<UiAudio>();
            if (!uiAnimation) uiAnimation = FindObjectOfType<UiAnimation>();

            WireButtons();
            HideAllExtraPanels();
        }

        private void Start()
        {
            ShowStartPanel(true);
            UpdateContinueButton();
        }

        private void WireButtons()
        {
            if (newGameButton)          newGameButton.onClick.AddListener(() => { uiAudio?.PlayClick(); ShowStartPanel(false); ShowNewGamePanel(true); });
            if (continueButton)         continueButton.onClick.AddListener(() => { uiAudio?.PlayClick(); if (_flow && _flow.HasActiveGame) ShowStartPanel(false); });
            if (helpButton)             helpButton.onClick.AddListener(() => { uiAudio?.PlayClick(); if (helpPanel) helpPanel.SetActive(true); });
            if (helpPanelBackButton)    helpPanelBackButton.onClick.AddListener(() => { uiAudio?.PlayClick(); if (helpPanel) helpPanel.SetActive(false); });
            if (groupGameButton)        groupGameButton.onClick.AddListener(() => { uiAudio?.PlayClick(); if (groupGamePanel) groupGamePanel.SetActive(true); });
            if (groupGamePanelBackButton) groupGamePanelBackButton.onClick.AddListener(() => { uiAudio?.PlayClick(); if (groupGamePanel) groupGamePanel.SetActive(false); });
            if (startPanelBackButton)   startPanelBackButton.onClick.AddListener(() => { uiAudio?.PlayClick(); SceneManager.LoadScene(mainSceneName); });
            if (startButton)            startButton.onClick.AddListener(OnStartClicked);
            if (newGamePanelBackButton) newGamePanelBackButton.onClick.AddListener(() => { uiAudio?.PlayClick(); ShowNewGamePanel(false); ShowStartPanel(true); });
            if (sceneBackButton)        sceneBackButton.onClick.AddListener(() => { uiAudio?.PlayClick(); SceneManager.LoadScene(mainSceneName); });

            if (playerNumSlider)
            {
                playerNumSlider.minValue = 0; playerNumSlider.maxValue = 1;
                playerNumSlider.wholeNumbers = true;
                playerNumSlider.value = 1;
                playerNumSlider.onValueChanged.AddListener(_ => UpdatePlayerNumLabel());
            }
            if (hardnessSlider)
            {
                hardnessSlider.minValue = 0; hardnessSlider.maxValue = 3;
                hardnessSlider.wholeNumbers = true;
                hardnessSlider.onValueChanged.AddListener(_ => UpdateHardnessLabel());
            }

            for (int i = 0; i < trumpSuitButtons.Length; i++)
            {
                int idx = i;
                if (trumpSuitButtons[i]) trumpSuitButtons[i].onClick.AddListener(() => OnTrumpButtonClicked(idx));
            }

            UpdatePlayerNumLabel();
            UpdateHardnessLabel();
        }

        private void OnStartClicked()
        {
            uiAudio?.PlayClick();
            if (_flow == null) { Debug.LogError("GameFlowController not found."); return; }

            var mode = (playerNumSlider != null && Mathf.RoundToInt(playerNumSlider.value) == 0)
                ? GameMode.TwoPlayer : GameMode.FourPlayer;
            var diff = (AiDifficulty)Mathf.RoundToInt(hardnessSlider ? hardnessSlider.value : 0);
            float speed = speedSlider ? speedSlider.value : 1f;

            ShowNewGamePanel(false);
            _flow.StartNewGame(mode, diff, speed);
        }

        // ───────────────────────────────────────────── labels
        private void UpdatePlayerNumLabel()
        {
            if (!lblNumPlayer || !playerNumSlider) return;
            lblNumPlayer.text = Mathf.RoundToInt(playerNumSlider.value) == 0 ? "2" : "4";
        }

        private void UpdateHardnessLabel()
        {
            if (!lblHardness || !hardnessSlider) return;
            string[] names = { "رندوم", "آسان", "متوسط", "سخت" };
            lblHardness.text = names[Mathf.Clamp(Mathf.RoundToInt(hardnessSlider.value), 0, 3)];
        }

        // ───────────────────────────────────────────── panels
        public void ShowStartPanel(bool show) { if (startPanel) startPanel.SetActive(show); }
        public void ShowNewGamePanel(bool show) { if (newGamePanel) newGamePanel.SetActive(show); }
        public void ShowStartPanels(bool show)
        {
            if (show) ShowStartPanel(true);
            else { ShowStartPanel(false); ShowNewGamePanel(false); }
        }

        private void HideAllExtraPanels()
        {
            if (helpPanel) helpPanel.SetActive(false);
            if (groupGamePanel) groupGamePanel.SetActive(false);
            if (trumpPanel) trumpPanel.SetActive(false);
        }

        public void UpdateContinueButton()
        {
            if (continueButton) continueButton.interactable = _flow != null && _flow.HasActiveGame;
        }

        // ───────────────────────────────────────────── players
        public void BuildPlayers(GameData data)
        {
            foreach (var p in _playerPanels) if (p) Destroy(p.gameObject);
            _playerPanels.Clear();
            if (!playerPanelPrefab || !playerArea) return;

            foreach (var pl in data.Players)
            {
                var go = Instantiate(playerPanelPrefab, playerArea);
                var panel = go.GetComponent<PlayerPanel>();
                if (panel == null) panel = go.AddComponent<PlayerPanel>();  // اگر Prefab فاقد اسکریپت بود
                panel.Setup(pl);
                _playerPanels.Add(panel);
            }
        }

        // ───────────────────────────────────────────── bank
        public void RefreshHand(PlayerData human)
        {
            if (human == null) return;
            for (int i = 0; i < bankCards.Length; i++)
            {
                var w = bankCards[i];
                if (!w) continue;
                if (i < human.Hand.Count)
                {
                    w.gameObject.SetActive(true);
                    w.Bind(human.Hand[i], true);
                    w.OnClicked = OnBankCardClicked;
                    w.SetInteractable(_flow && _flow.State != null && _flow.State.IsWaitingForHumanInput);
                }
                else w.gameObject.SetActive(false);
            }
        }

        private void OnBankCardClicked(CardWidget widget)
        {
            if (_cardCallback == null) return;
            var cb = _cardCallback; _cardCallback = null;
            foreach (var w in bankCards) if (w) w.SetInteractable(false);
            cb.Invoke(widget.Card);
        }

        public void RequestCardChoice(GameEngine engine, PlayerData player, List<CardDefinition> trick, CardSuit trump, Action<CardDefinition> callback)
        {
            _cardCallback = callback;
            for (int i = 0; i < bankCards.Length; i++)
            {
                var w = bankCards[i];
                if (!w || !w.gameObject.activeSelf) continue;
                bool legal = engine.CanPlayCard(player, w.Card, trick);
                w.SetInteractable(legal);
            }
        }

        // ───────────────────────────────────────────── trump
        public void PromptTrumpChoice(Action<CardSuit> callback)
        {
            _trumpCallback = callback;
            if (trumpPanel) trumpPanel.SetActive(true);
        }

        private void OnTrumpButtonClicked(int idx)
        {
            uiAudio?.PlayClick();
            if (trumpPanel) trumpPanel.SetActive(false);
            var cb = _trumpCallback; _trumpCallback = null;
            cb?.Invoke((CardSuit)idx);
        }

        public void ShowTrump(CardSuit suit) => ShowNotification($"حکم: {SuitName(suit)}");

        private static string SuitName(CardSuit s) => s switch
        {
            CardSuit.Spades   => "پیک",
            CardSuit.Hearts   => "دل",
            CardSuit.Diamonds => "خشت",
            CardSuit.Clubs    => "گشنیز",
            _ => "?"
        };

        // ───────────────────────────────────────────── board & win cards
        public void ShowNotification(string msg) { if (notificationText) notificationText.text = msg; }
        public void PlayDeal() => uiAudio?.PlayDeal();

        public IEnumerator AnimateCardToBoard(CardDefinition card, int slot)
        {
            if (boardSlots == null || slot < 0 || slot >= boardSlots.Length) yield break;
            var s = boardSlots[slot];
            if (!s) yield break;
            s.sprite = card.Image;
            s.enabled = true;
            if (uiAnimation) yield return uiAnimation.ScalePop(s.rectTransform, 0.2f);
            else yield return null;
        }

        public void HighlightTrickWinner(int playerIndex) { /* اختیاری: رنگ یا افکت */ }

        public void ClearBoard()
        {
            foreach (var s in boardSlots) if (s) s.enabled = false;
        }

        public void ClearAllCards()
        {
            ClearBoard();
            _winSlotIndex.Clear();
            if (winCardsAreas != null)
                foreach (var area in winCardsAreas)
                    if (area)
                        for (int i = 0; i < area.childCount; i++)
                        {
                            var img = area.GetChild(i).GetComponent<Image>();
                            if (img) img.enabled = false;
                        }
        }

        public void AddToWinCards(int teamId, CardDefinition winningCard)
        {
            if (winCardsAreas == null || teamId < 0 || teamId >= winCardsAreas.Length) return;
            var area = winCardsAreas[teamId];
            if (!area) return;

            if (!_winSlotIndex.ContainsKey(teamId)) _winSlotIndex[teamId] = 0;
            int slot = _winSlotIndex[teamId];
            if (slot >= area.childCount) return;

            var img = area.GetChild(slot).GetComponent<Image>();
            if (img && winningCard) { img.sprite = winningCard.Image; img.enabled = true; }
            _winSlotIndex[teamId] = slot + 1;
        }

        public void ShowWinner(int teamId)
        {
            ShowNotification($"🎉 تیم {teamId + 1} برنده بازی شد!");
            uiAudio?.PlayWin();
        }

        // ─── مدیریت نشانگر نوبت / حاکم / تعداد کارت بازیکنان ───

        public void SetCurrentTurn(int playerIndex)
        {
            for (int i = 0; i < _playerPanels.Count; i++)
                if (_playerPanels[i]) _playerPanels[i].SetTurn(i == playerIndex);
        }

        public void ClearTurnIndicators()
        {
            foreach (var p in _playerPanels) if (p) p.SetTurn(false);
        }

        public void SetHakem(int playerIndex)
        {
            for (int i = 0; i < _playerPanels.Count; i++)
                if (_playerPanels[i]) _playerPanels[i].SetHakem(i == playerIndex);
        }

        public void UpdatePlayerCardCount(int playerIndex, int count)
        {
            if (playerIndex < 0 || playerIndex >= _playerPanels.Count) return;
            if (_playerPanels[playerIndex]) _playerPanels[playerIndex].UpdateCardCount(count);
        }

        public void UpdateAllCardCounts(GameData data)
        {
            if (data == null) return;
            for (int i = 0; i < _playerPanels.Count && i < data.Players.Count; i++)
                if (_playerPanels[i]) _playerPanels[i].UpdateCardCount(data.Players[i].Hand.Count);
        }
    }
}