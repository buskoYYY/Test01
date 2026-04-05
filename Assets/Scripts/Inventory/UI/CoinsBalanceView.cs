using Test01.Inventory;
using Test01.Inventory.Bootstrap;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Test01.Inventory.UI
{
    /// <summary>Показывает «Монеты: (N)» и обновляется при любом изменении баланса.</summary>
    public sealed class CoinsBalanceView : MonoBehaviour
    {
        [SerializeField] private InventoryBootstrap bootstrap;
        [SerializeField] private TextMeshProUGUI tmpLabel;

        private CoinWallet _wallet;

        private void Start()
        {
            if (bootstrap == null)
            {
                Debug.LogError("CoinsBalanceView: InventoryBootstrap is not assigned.", this);
                return;
            }

            _wallet = bootstrap.Model?.Wallet;
            if (_wallet == null)
            {
                Debug.LogError("CoinsBalanceView: wallet is not ready. Check InventoryBootstrap on the scene.", this);
                return;
            }

            _wallet.BalanceChanged += OnBalanceChanged;
            Refresh();
        }

        private void OnDestroy()
        {
            if (_wallet != null)
                _wallet.BalanceChanged -= OnBalanceChanged;
        }

        private void OnBalanceChanged()
        {
            Refresh();
        }

        private void Refresh()
        {
            if (_wallet == null)
                return;

            var text = $"Монеты: {_wallet.Balance}";

            if (tmpLabel != null)
                tmpLabel.text = text;
        }
    }
}
