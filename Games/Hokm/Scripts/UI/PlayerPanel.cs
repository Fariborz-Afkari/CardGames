using RTLTMPro;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Hokm
{
    public class PlayerPanel : MonoBehaviour
    {
        [Header("Basic UI")]
        [SerializeField] private Image avatarImage;
        [SerializeField] private RTLTextMeshPro txtPlayerName;
        [SerializeField] private Image backgroundImage;   // همان Image که در سند آمده
        [SerializeField] private Text  cardCountText;     // اختیاری: تعداد کارت باقی‌مانده

        [Header("Turn Indicator — نشانگر نوبت")]
        [Tooltip("GameObject نشان‌دهنده نوبت (یک حلقه/Glow/Highlight که روی پنل ظاهر می‌شود)")]
        [SerializeField] private GameObject turnIndicator;
        [SerializeField] private float pulseSpeed = 4f;
        [SerializeField] private float pulseMin   = 0.90f;
        [SerializeField] private float pulseMax   = 1.15f;

        [Header("Hakem Indicator (اختیاری)")]
        [Tooltip("نشانگر حاکم — مثلاً یک تاج کوچک")]
        [SerializeField] private GameObject hakemIndicator;

        [Header("Colors")]
        [SerializeField] private Color humanColor = new Color(0.20f, 0.70f, 1.00f, 0.85f);
        [SerializeField] private Color aiColor    = new Color(0.90f, 0.40f, 0.40f, 0.85f);

        private int _playerId;
        private int _teamId;
        private bool _isHuman;
        private Coroutine _pulseRoutine;
        private Vector3 _turnBaseScale = Vector3.one;

        public int  PlayerId => _playerId;
        public int  TeamId   => _teamId;
        public bool IsHuman  => _isHuman;

        // ───────────────────────────────────────────── Setup
        public void Setup(PlayerData player)
        {
            if (player == null) return;

            _playerId = player.PlayerId;
            _teamId   = player.TeamId;
            _isHuman  = player.IsHuman;

            if (txtPlayerName)  txtPlayerName.text  = player.PlayerName;
            if (avatarImage)    avatarImage.color   = Color.HSVToRGB((player.AvatarIndex % 8) / 8f, 0.6f, 0.9f);
            if (backgroundImage) backgroundImage.color = _isHuman ? humanColor : aiColor;

            if (turnIndicator)
                _turnBaseScale = turnIndicator.transform.localScale;

            UpdateCardCount(player.Hand != null ? player.Hand.Count : 0);
            SetTurn(false);
            SetHakem(false);
        }

        // ───────────────────────────────────────────── Turn Indicator
        public void SetTurn(bool isActive)
        {
            if (turnIndicator) turnIndicator.SetActive(isActive);

            if (_pulseRoutine != null)
            {
                StopCoroutine(_pulseRoutine);
                _pulseRoutine = null;
            }

            if (turnIndicator)
                turnIndicator.transform.localScale = _turnBaseScale;

            if (isActive && turnIndicator)
                _pulseRoutine = StartCoroutine(PulseRoutine());
        }

        public void SetHakem(bool isActive)
        {
            if (hakemIndicator) hakemIndicator.SetActive(isActive);
        }

        public void UpdateCardCount(int count)
        {
            if (cardCountText) cardCountText.text = count.ToString();
        }

        private IEnumerator PulseRoutine()
        {
            var rt = turnIndicator.transform as RectTransform;
            if (rt == null) yield break;

            while (true)
            {
                float t = (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f;
                float s = Mathf.Lerp(pulseMin, pulseMax, t);
                rt.localScale = _turnBaseScale * s;
                yield return null;
            }
        }

        private void OnDisable()
        {
            if (_pulseRoutine != null)
            {
                StopCoroutine(_pulseRoutine);
                _pulseRoutine = null;
            }
            if (turnIndicator)
                turnIndicator.transform.localScale = _turnBaseScale;
        }
    }
}