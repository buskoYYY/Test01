using Test01.Inventory.Persistence;

namespace Test01.Inventory
{
    public static class InventoryModelFactory
    {
        public static InventoryModel Create(IInventoryPersistence persistence)
        {
            if (persistence == null || !persistence.TryLoad(out var saveData))
                saveData = InventorySaveData.CreateNew();

            return new InventoryModel(saveData);
        }
    }
}
