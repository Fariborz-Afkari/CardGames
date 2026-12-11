
using Bazaar.Data;
using Bazaar.Poolakey;
using Bazaar.Poolakey.Data;
using System;
using System.Threading.Tasks;
using UnityEngine;
using RTLTMPro;
using Managers;

public class BazaarConnection : MonoBehaviour
{
    [Header("Bazaar Settings")]
    [TextArea(3, 8)]
    [SerializeField] private string rsaPublicKey;

    public RTLTextMeshPro txt;

    private Payment payment;

    public bool IsConnected { get; private set; }
    private bool isConnecting;
    private bool isPurchasing;

    private async void Start()
    {
        await ConnectToBazaar();
    }

    private void SetMessage(string message)
    {
        if (txt != null)
            txt.text = message;

        Debug.Log(message);
    }

    public async Task ConnectToBazaar()
    {
        if (IsConnected || isConnecting)
            return;

        if (string.IsNullOrWhiteSpace(rsaPublicKey))
        {
            SetMessage("Bazaar RSA Public Key is empty!");
            return;
        }

        isConnecting = true;
        IsConnected = false;

        try
        {
            SecurityCheck securityCheck =
                SecurityCheck.Enable(rsaPublicKey);

            PaymentConfiguration configuration =
                new PaymentConfiguration(securityCheck);

            payment = new Payment(configuration);

            SetMessage("Connecting to Bazaar...");

            var result = await payment.Connect();

            IsConnected =
                result.status == Status.Success && result.data;

            if (IsConnected)
                SetMessage("Bazaar connection successful!");
            else
                SetMessage("Bazaar connection failed: " + result.message);
        }
        catch (Exception e)
        {
            IsConnected = false;
            SetMessage("Bazaar Error: " + e.Message);
        }
        finally
        {
            isConnecting = false;
        }
    }

    public async Task<bool> BuyProduct(string productId, int coinAmount)
    {
        if (!IsConnected || payment == null)
        {
            SetMessage("Bazaar is not connected!");
            return false;
        }

        if (isPurchasing)
        {
            SetMessage("Another purchase is in progress.");
            return false;
        }

        isPurchasing = true;

        try
        {
            SetMessage("Starting purchase...");

            var purchaseResult =
                await payment.Purchase(productId);

            if (purchaseResult.status != Status.Success)
            {
                SetMessage(
                    "Purchase failed: " + purchaseResult.message
                );
                return false;
            }

            PurchaseInfo purchaseInfo = purchaseResult.data;

            if (purchaseInfo == null ||
                string.IsNullOrEmpty(purchaseInfo.purchaseToken) ||
                purchaseInfo.productId != productId)
            {
                SetMessage("Invalid purchase information!");
                return false;
            }

            SetMessage("Purchase successful. Processing...");

            var consumeResult =
                await payment.Consume(purchaseInfo.purchaseToken);

            if (consumeResult.status != Status.Success ||
                !consumeResult.data)
            {
                SetMessage(
                    "Purchase succeeded but consume failed: " +
                    consumeResult.message
                );
                return false;
            }

            PlayerData.AddCoins(coinAmount);

            SetMessage(
                coinAmount + " coins added successfully!"
            );

            return true;
        }
        catch (Exception e)
        {
            SetMessage("Purchase Error: " + e.Message);
            return false;
        }
        finally
        {
            isPurchasing = false;
        }
    }
}
