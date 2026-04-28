using Test01.Inventory.Abstractions;
using TMPro;
using UnityEngine;
using Zenject;

namespace Test01.Inventory.UI
{
    public sealed class CoinsBalanceView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI tmpLabel;

        private ICoinWallet _wallet;

        [Inject]
        public void Construct(IInventoryReadModel model)
        {
            _wallet = model?.Wallet;
        }

        private void Start()
        {
            if (_wallet == null)
            {
                Debug.LogError("CoinsBalanceView: wallet is not ready.", this);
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
