using Test01.Inventory;
using Test01.Inventory.Bootstrap;
using UnityEngine;

namespace Test01.Inventory.UI
{
    /// <summary>Создаёт 50 слотов под родителем с GridLayoutGroup (5 колонок) и синхронизирует с моделью.</summary>
    public sealed class InventoryGridView : MonoBehaviour
    {
        [SerializeField] private InventoryBootstrap bootstrap;
        [SerializeField] private InventorySlotView slotPrefab;
        [SerializeField] private Transform slotsContainer;

        private InventorySlotView[] _slots;
        private InventoryModel _model;

        private void Start()
        {
            if (bootstrap == null || slotPrefab == null || slotsContainer == null)
            {
                Debug.LogError("InventoryGridView: assign Bootstrap, Slot Prefab and Slots Container.", this);
                return;
            }

            var service = bootstrap.Service;
            if (service == null)
            {
                Debug.LogError("InventoryGridView: InventoryBootstrap has no service yet.", this);
                return;
            }

            _model = bootstrap.Model;
            if (_model == null)
            {
                Debug.LogError("InventoryGridView: InventoryBootstrap has no model.", this);
                return;
            }

            BuildSlots(service);
            _model.StateChanged += OnInventoryChanged;
            _model.Wallet.BalanceChanged += OnInventoryChanged;
            RefreshAll();
        }

        private void OnDestroy()
        {
            if (_model != null)
            {
                _model.StateChanged -= OnInventoryChanged;
                _model.Wallet.BalanceChanged -= OnInventoryChanged;
            }
        }

        private void BuildSlots(InventoryService service)
        {
            _slots = new InventorySlotView[InventoryConstants.TotalSlots];
            var unlockConfig = bootstrap.SlotUnlockConfig;

            for (var i = 0; i < InventoryConstants.TotalSlots; i++)
            {
                var instance = Instantiate(slotPrefab, slotsContainer);
                instance.gameObject.name = $"Slot_{i + 1:D2}";
                instance.Initialize(i, service, bootstrap, unlockConfig);
                _slots[i] = instance;
            }
        }

        private void OnInventoryChanged()
        {
            RefreshAll();
        }

        private void RefreshAll()
        {
            if (_slots == null)
                return;

            for (var i = 0; i < _slots.Length; i++)
            {
                if (_slots[i] != null)
                    _slots[i].Refresh();
            }
        }
    }
}
