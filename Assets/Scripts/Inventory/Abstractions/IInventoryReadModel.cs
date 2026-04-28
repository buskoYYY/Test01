using System;
using Test01.Inventory.Persistence;

namespace Test01.Inventory.Abstractions
{
    public interface IInventoryReadModel
    {
        int UnlockedSlotCount { get; }
        ICoinWallet Wallet { get; }
        event Action StateChanged;
        InventorySlotSaveData GetSlot(int index);
    }
}
