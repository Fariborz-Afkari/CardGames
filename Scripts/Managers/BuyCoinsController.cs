
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace Managers
{
    public class BuyCoinsController : MonoBehaviour
    {
        [Header("Buttons")]
        [SerializeField] private Button button100;
        [SerializeField] private Button button200;
        [SerializeField] private Button button1000;
        [SerializeField] private Button buttonBack;

        [Header("Bazaar")]
        [SerializeField] private BazaarConnection bazaarConnection;

        [Header("Scene")]
        [SerializeField] private string mainSceneName = "CartGamesFirst";

        private void Awake()
        {
            FindButtons();
            SetupButtons();
        }

        private void FindButtons()
        {
            if (button100 == null)
            {
                GameObject obj = GameObject.Find("Button_100");
                if (obj != null)
                    button100 = obj.GetComponent<Button>();
            }

            if (button200 == null)
            {
                GameObject obj = GameObject.Find("Button_200");
                if (obj != null)
                    button200 = obj.GetComponent<Button>();
            }

            if (button1000 == null)
            {
                GameObject obj = GameObject.Find("Button_1000");
                if (obj != null)
                    button1000 = obj.GetComponent<Button>();
            }

            if (buttonBack == null)
            {
                GameObject obj = GameObject.Find("Button_Back");
                if (obj != null)
                    buttonBack = obj.GetComponent<Button>();
            }
        }

        private void SetupButtons()
        {
            if (button100 != null)
                button100.onClick.AddListener(Buy100);

            if (button200 != null)
                button200.onClick.AddListener(Buy200);

            if (button1000 != null)
                button1000.onClick.AddListener(Buy1000);

            if (buttonBack != null)
                buttonBack.onClick.AddListener(BackToMainScene);
        }

        private void Buy100()
        {
            StartPurchase("coins_100", 100);
        }

        private void Buy200()
        {
            StartPurchase("coins_200", 200);
        }

        private void Buy1000()
        {
            StartPurchase("coins_1000", 1000);
        }

        private async void StartPurchase(string productId, int amount)
        {
            if (bazaarConnection == null)
            {
                Debug.LogError("BazaarConnection is not assigned!");
                return;
            }

            await bazaarConnection.BuyProduct(productId, amount);
        }

        private void BackToMainScene()
        {
            if (!string.IsNullOrEmpty(mainSceneName))
                SceneManager.LoadScene(mainSceneName);
        }
    }
}
