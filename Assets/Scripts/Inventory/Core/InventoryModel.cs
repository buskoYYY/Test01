using System;
using Test01.Inventory.Abstractions;
using Test01.Inventory.Persistence;

namespace Test01.Inventory
{
    public sealed class InventoryModel : IInventoryReadModel
    {
        private readonly InventorySlotSaveData[] _slots;

        public InventoryModel(InventorySaveData data)
        {
            Wallet = new CoinWallet();
            _slots = new InventorySlotSaveData[InventoryConstants.TotalSlots];
            Apply(data ?? InventorySaveData.CreateNew());
        }

        public ICoinWallet Wallet { get; }

        public int UnlockedSlotCount { get; private set; }

        public event Action StateChanged;

        public void Apply(InventorySaveData data)
        {
            Wallet.SetBalance(data.coins);
            UnlockedSlotCount = ClampUnlocked(data.unlockedSlotCount);

            for (var i = 0; i < _slots.Length; i++)
            {
                _slots[i] ??= new InventorySlotSaveData();
                if (data.slots != null && i < data.slots.Length)
                {
                    _slots[i].itemId = data.slots[i].itemId ?? string.Empty;
                    _slots[i].count = data.slots[i].count;
                }
                else
                {
                    _slots[i].itemId = string.Empty;
                    _slots[i].count = 0;
                }
            }

            SanitizeSlots();
            StateChanged?.Invoke();
        }

        public InventorySlotSaveData GetSlot(int index)
        {
            return _slots[index];
        }

        public void SetUnlockedSlotCount(int count)
        {
            UnlockedSlotCount = ClampUnlocked(count);
            StateChanged?.Invoke();
        }

        public InventorySaveData ToSaveData()
        {
            var data = new InventorySaveData
            {
                coins = Wallet.Balance,
                unlockedSlotCount = UnlockedSlotCount,
                slots = new InventorySlotSaveData[InventoryConstants.TotalSlots]
            };

            for (var i = 0; i < data.slots.Length; i++)
            {
                if (i >= UnlockedSlotCount)
                {
                    data.slots[i] = new InventorySlotSaveData();
                    continue;
                }

                data.slots[i] = new InventorySlotSaveData
                {
                    itemId = _slots[i].itemId ?? string.Empty,
                    count = _slots[i].count
                };
            }

            return data;
        }

        public void NotifyChanged()
        {
            StateChanged?.Invoke();
        }

        private void SanitizeSlots()
        {
            for (var i = 0; i < _slots.Length; i++)
            {
                if (i >= UnlockedSlotCount)
                {
                    _slots[i].itemId = string.Empty;
                    _slots[i].count = 0;
                    continue;
                }

                if (_slots[i].count < 0)
                    _slots[i].count = 0;

                if (string.IsNullOrEmpty(_slots[i].itemId) || _slots[i].count <= 0)
                {
                    _slots[i].itemId = string.Empty;
                    _slots[i].count = 0;
                }
            }
        }

        private static int ClampUnlocked(int count)
        {
            if (count < InventoryConstants.InitialUnlockedSlots)
                return InventoryConstants.InitialUnlockedSlots;
            if (count > InventoryConstants.TotalSlots)
                return InventoryConstants.TotalSlots;
            return count;
        }
    }
}
