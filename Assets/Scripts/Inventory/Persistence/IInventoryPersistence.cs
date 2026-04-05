namespace Test01.Inventory.Persistence
{
    public interface IInventoryPersistence
    {
        bool TryLoad(out InventorySaveData data);
        void Save(InventorySaveData data);
    }
}
