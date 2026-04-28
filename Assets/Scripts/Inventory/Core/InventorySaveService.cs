using Test01.Inventory.Abstractions;
using Test01.Inventory.Persistence;

namespace Test01.Inventory
{
    public sealed class InventorySaveService : IInventorySaveService
    {
        private readonly IInventoryPersistence _persistence;
        private readonly InventoryModel _model;

        public InventorySaveService(IInventoryPersistence persistence, InventoryModel model)
        {
            _persistence = persistence;
            _model = model;
        }

        public void Save()
        {
            if (_persistence == null || _model == null)
                return;

            _persistence.Save(_model.ToSaveData());
        }
    }
}
