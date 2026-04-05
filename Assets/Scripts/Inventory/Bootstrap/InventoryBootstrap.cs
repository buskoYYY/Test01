using Test01.Inventory.Data;
using Test01.Inventory.Persistence;
using UnityEngine;

namespace Test01.Inventory.Bootstrap
{
    [DefaultExecutionOrder(-100)]
    public sealed class InventoryBootstrap : MonoBehaviour
    {
        [SerializeField] private ItemDatabase itemDatabase;
        [SerializeField] private InventorySlotUnlockConfig slotUnlockConfig;
        [SerializeField] private string saveFileName = "inventory_save.json";

        private JsonFileInventoryPersistence _persistence;
        private InventoryModel _model;
        private ItemResolver _resolver;
        private InventoryService _service;

        public InventoryService Service => _service;

        public InventoryModel Model => _model;

        public ItemDatabase ItemDatabase => itemDatabase;

        public InventorySlotUnlockConfig SlotUnlockConfig => slotUnlockConfig;

        private void Awake()
        {
            _persistence = new JsonFileInventoryPersistence(saveFileName);

            InventorySaveData saveData;
            if (!_persistence.TryLoad(out saveData))
                saveData = InventorySaveData.CreateNew();

            _model = new InventoryModel(saveData);
            _resolver = new ItemResolver(itemDatabase);
            _service = new InventoryService(_model, _resolver, slotUnlockConfig);
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
                Save();
        }

        private void OnApplicationQuit()
        {
            Save();
        }

        public void Save()
        {
            if (_persistence == null || _model == null)
                return;

            _persistence.Save(_model.ToSaveData());
        }
    }
}
