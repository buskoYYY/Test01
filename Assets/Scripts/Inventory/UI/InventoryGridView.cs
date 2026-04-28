using Test01.Inventory;
using Test01.Inventory.Abstractions;
using Test01.Inventory.Data;
using UnityEngine;
using Zenject;

namespace Test01.Inventory.UI
{
    public sealed class InventoryGridView : MonoBehaviour
    {
        [SerializeField] private InventorySlotView slotPrefab;
        [SerializeField] private Transform slotsContainer;
        [SerializeField] private ItemDetailsPopup itemDetailsPopup;

        private InventorySlotView[] _slots;
        private IInventoryReadModel _model;
        private IInventoryService _service;
        private InventorySlotUnlockConfig _unlockConfig;
        private IInventorySaveService _saveService;

        [Inject]
        public void Construct(
            IInventoryService service,
            IInventoryReadModel model,
            InventorySlotUnlockConfig unlockConfig,
            IInventorySaveService saveService)
        {
            _service = service;
            _model = model;
            _unlockConfig = unlockConfig;
            _saveService = saveService;
        }

        private void Start()
        {
            if (_service == null || _model == null || _unlockConfig == null || slotPrefab == null || slotsContainer == null)
            {
                Debug.LogError("InventoryGridView: dependencies are not ready.", this);
                return;
            }

            BuildSlots();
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

        private void BuildSlots()
        {
            _slots = new InventorySlotView[InventoryConstants.TotalSlots];

            for (var i = 0; i < InventoryConstants.TotalSlots; i++)
            {
                var instance = Instantiate(slotPrefab, slotsContainer);
                instance.gameObject.name = $"Slot_{i + 1:D2}";
                instance.Initialize(i, _service, _saveService.Save, _unlockConfig, itemDetailsPopup);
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
