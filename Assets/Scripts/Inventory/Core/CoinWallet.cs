using System;
using Test01.Inventory.Abstractions;

namespace Test01.Inventory
{
    public sealed class CoinWallet : ICoinWallet
    {
        public int Balance { get; private set; }

        public event Action BalanceChanged;

        public void SetBalance(int value)
        {
            Balance = Math.Max(0, value);
            BalanceChanged?.Invoke();
        }

        public bool TrySpend(int amount)
        {
            if (amount <= 0)
                return true;

            if (Balance < amount)
                return false;

            Balance -= amount;
            BalanceChanged?.Invoke();
            return true;
        }

        public void Add(int amount)
        {
            if (amount <= 0)
                return;

            Balance += amount;
            BalanceChanged?.Invoke();
        }
    }
}
