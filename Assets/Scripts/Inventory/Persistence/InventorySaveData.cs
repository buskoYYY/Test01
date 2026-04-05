using System;
using Test01.Inventory;

namespace Test01.Inventory.Persistence
{
    [Serializable]
    public class InventorySlotSaveData
    {
        public string itemId = string.Empty;
        public int count;
    }

    [Serializable]
    public class InventorySaveData
    {
        public int coins;
        public int unlockedSlotCount = InventoryConstants.InitialUnlockedSlots;
        public InventorySlotSaveData[] slots;

        public static InventorySaveData CreateNew()
        {
            var data = new InventorySaveData
            {
                coins = 0,
                unlockedSlotCount = InventoryConstants.InitialUnlockedSlots,
                slots = new InventorySlotSaveData[InventoryConstants.TotalSlots]
            };

            for (var i = 0; i < data.slots.Length; i++)
                data.slots[i] = new InventorySlotSaveData();

            return data;
        }
    }
}
