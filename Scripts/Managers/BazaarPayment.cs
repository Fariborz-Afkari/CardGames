
using Bazaar.Data;
using Bazaar.Poolakey;
using System.Threading.Tasks;
using UnityEngine;

public class BazaarPayment : MonoBehaviour
{
    private Payment payment;

    private const string PRODUCT_ID = "coins_1000";

    private bool isConnected = false;
    private bool isPurchasing = false;

    async void Start()
    {
        // کلید RSA برنامه را از پنل بازار بگیر
        SecurityCheck securityCheck =
            SecurityCheck.Enable("YOUR_RSA_PUBLIC_KEY");

        PaymentConfiguration configuration =
            new PaymentConfiguration(securityCheck);

        payment = new Payment(configuration);

        await ConnectToBazaar();
    }

    async Task ConnectToBazaar()
    {
        var result = await payment.Connect();

        if (result.status == Status.Success)
        {
            isConnected = true;
            Debug.Log("Connected to Cafe Bazaar");
        }
        else
        {
            Debug.LogError("Connection failed: " + result.message);
        }
    }

    // این متد را به دکمه خرید متصل کن
    public async void BuyCoins()
    {
        if (!isConnected || isPurchasing)
        {
            Debug.LogWarning("Payment is not ready");
            return;
        }

        isPurchasing = true;

        try
        {
            var result = await payment.Purchase(PRODUCT_ID);

            if (result.status == Status.Success)
            {
                var purchase = result.data;

                Debug.Log("Purchase successful");

                // در این قسمت خرید را اعتبارسنجی کن
                // سپس سکه را به حساب بازیکن اضافه کن

                AddCoins(1000);

                // مصرف خرید برای امکان خرید مجدد
                var consumeResult =
                    await payment.Consume(purchase.purchaseToken);

                if (consumeResult.status == Status.Success)
                {
                    Debug.Log("Purchase consumed");
                }
                else
                {
                    Debug.LogError("Consume failed: " +
                                   consumeResult.message);
                }
            }
            else
            {
                Debug.LogWarning("Purchase failed: " +
                                 result.message);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("Payment error: " + e.Message);
        }
        finally
        {
            isPurchasing = false;
        }
    }

    void AddCoins(int amount)
    {
        // اینجا سیستم سکه بازی خودت را فراخوانی کن
        Debug.Log(amount + " coins added!");
    }

    void OnApplicationQuit()
    {
        if (payment != null)
        {
            payment.Disconnect();
        }
    }
}
