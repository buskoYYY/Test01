using System;

namespace Test01.Inventory.Abstractions
{
    public interface ICoinWallet
    {
        int Balance { get; }
        event Action BalanceChanged;
        bool TrySpend(int amount);
        void Add(int amount);
        void SetBalance(int value);
    }
}
