using Test01.Inventory.Data;

namespace Test01.Inventory.Abstractions
{
    public interface IInventoryService
    {
        IInventoryReadModel Model { get; }
        IItemResolver ItemResolver { get; }
        float GetTotalWeight();
        bool TryTransferSlots(int fromIndex, int toIndex);
        bool TryAddItem(ItemData item, int count);
        bool IsInventoryFullFor(ItemData item, int count);
        bool TryUnlockSlot(int slotIndex);
        int GetNextUnlockSlotIndex();
        int GetNextUnlockPrice();
        bool TryConsumeOneAmmoForWeapon(WeaponItemData weapon);
        bool TryRemoveRandomItem(out ItemData removed, out int slotIndex);
        WeaponItemData PickRandomWeaponInInventory();
    }
}
