using System;
using Test01.Inventory.Abstractions;
using Test01.Inventory.Data;
using Test01.Inventory.Persistence;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Test01.Inventory
{
    public sealed class InventoryService : IInventoryService
    {
        private readonly InventoryModel _model;
        private readonly IItemResolver _resolver;
        private readonly InventorySlotUnlockConfig _unlockConfig;

        public InventoryService(
            InventoryModel model,
            IItemResolver resolver,
            InventorySlotUnlockConfig unlockConfig)
        {
            _model = model;
            _resolver = resolver;
            _unlockConfig = unlockConfig;
        }

        public IInventoryReadModel Model => _model;

        public IItemResolver ItemResolver => _resolver;

        public static int GetEffectiveMaxStack(ItemData definition)
        {
            if (definition is ProtectionItemData protection)
                return Mathf.Min(definition.MaxStack, Mathf.Max(1, protection.Cap));

            return Mathf.Max(1, definition.MaxStack);
        }

        public float GetTotalWeight()
        {
            var total = 0f;
            for (var i = 0; i < _model.UnlockedSlotCount; i++)
            {
                var slot = _model.GetSlot(i);
                if (slot.count <= 0 || !ItemId.TryParse(slot.itemId, out var slotItemId))
                    continue;

                if (!_resolver.TryGet(slotItemId, out var def))
                    continue;

                total += def.Weight * slot.count;
            }

            return total;
        }

        public bool TryTransferSlots(int fromIndex, int toIndex)
        {
            if (fromIndex == toIndex)
                return false;

            if (fromIndex < 0 || toIndex < 0)
                return false;

            if (fromIndex >= InventoryConstants.TotalSlots || toIndex >= InventoryConstants.TotalSlots)
                return false;

            if (fromIndex >= _model.UnlockedSlotCount || toIndex >= _model.UnlockedSlotCount)
                return false;

            var from = _model.GetSlot(fromIndex);
            var to = _model.GetSlot(toIndex);

            if (from.count <= 0 || !ItemId.TryParse(from.itemId, out var fromItemId))
                return false;

            if (!_resolver.TryGet(fromItemId, out var fromDef))
                return false;

            var maxStack = GetEffectiveMaxStack(fromDef);

            if (to.count <= 0 || string.IsNullOrEmpty(to.itemId))
            {
                to.itemId = from.itemId;
                to.count = from.count;
                from.itemId = string.Empty;
                from.count = 0;
                _model.NotifyChanged();
                return true;
            }

            if (ItemId.TryParse(to.itemId, out var toItemId) && toItemId == fromItemId)
            {
                var space = maxStack - to.count;
                if (space <= 0)
                    SwapSlotContents(from, to);
                else
                {
                    var move = Mathf.Min(space, from.count);
                    to.count += move;
                    from.count -= move;
                    if (from.count <= 0)
                    {
                        from.itemId = string.Empty;
                        from.count = 0;
                    }
                }

                _model.NotifyChanged();
                return true;
            }

            SwapSlotContents(from, to);
            _model.NotifyChanged();
            return true;
        }

        private static void SwapSlotContents(InventorySlotSaveData a, InventorySlotSaveData b)
        {
            var id = a.itemId;
            var c = a.count;
            a.itemId = b.itemId;
            a.count = b.count;
            b.itemId = id;
            b.count = c;
        }

        public bool TryAddItem(ItemData item, int count)
        {
            if (item == null || count <= 0)
                return false;

            var remaining = count;
            var maxStack = GetEffectiveMaxStack(item);

            if (maxStack > 1)
            {
                for (var i = 0; i < _model.UnlockedSlotCount && remaining > 0; i++)
                {
                    var slot = _model.GetSlot(i);
                    if (!ItemId.TryParse(slot.itemId, out var slotItemId) || slotItemId != item.Id || slot.count <= 0)
                        continue;

                    var space = maxStack - slot.count;
                    if (space <= 0)
                        continue;

                    var add = Mathf.Min(space, remaining);
                    slot.count += add;
                    remaining -= add;
                }
            }

            while (remaining > 0)
            {
                var empty = FindFirstEmptyUnlockedSlot();
                if (empty < 0)
                    return false;

                var slot = _model.GetSlot(empty);
                var add = Mathf.Min(maxStack, remaining);
                slot.itemId = item.Id.Value;
                slot.count = add;
                remaining -= add;
            }

            _model.NotifyChanged();
            return true;
        }

        public bool IsInventoryFullFor(ItemData item, int count)
        {
            if (item == null || count <= 0)
                return true;

            var remaining = count;
            var maxStack = GetEffectiveMaxStack(item);

            if (maxStack > 1)
            {
                for (var i = 0; i < _model.UnlockedSlotCount && remaining > 0; i++)
                {
                    var slot = _model.GetSlot(i);
                    if (!ItemId.TryParse(slot.itemId, out var slotItemId) || slotItemId != item.Id || slot.count <= 0)
                        continue;

                    var space = maxStack - slot.count;
                    if (space <= 0)
                        continue;

                    remaining -= Mathf.Min(space, remaining);
                }
            }

            if (remaining <= 0)
                return false;

            var emptySlots = 0;
            for (var i = 0; i < _model.UnlockedSlotCount; i++)
            {
                var slot = _model.GetSlot(i);
                if (slot.count <= 0 || string.IsNullOrEmpty(slot.itemId))
                    emptySlots++;
            }

            while (remaining > 0 && emptySlots > 0)
            {
                remaining -= Mathf.Min(maxStack, remaining);
                emptySlots--;
            }

            return remaining > 0;
        }

        public bool TryUnlockSlot(int slotIndex)
        {
            if (_unlockConfig == null)
                return false;

            if (slotIndex != _model.UnlockedSlotCount || slotIndex >= InventoryConstants.TotalSlots)
                return false;

            var price = _unlockConfig.GetPriceForSlotIndex(slotIndex);
            if (!_model.Wallet.TrySpend(price))
                return false;

            _model.SetUnlockedSlotCount(_model.UnlockedSlotCount + 1);
            return true;
        }

        public int GetNextUnlockSlotIndex()
        {
            return _model.UnlockedSlotCount < InventoryConstants.TotalSlots
                ? _model.UnlockedSlotCount
                : -1;
        }

        public int GetNextUnlockPrice()
        {
            var next = GetNextUnlockSlotIndex();
            if (next < 0 || _unlockConfig == null)
                return 0;

            return _unlockConfig.GetPriceForSlotIndex(next);
        }

        public bool TryConsumeOneAmmoForWeapon(WeaponItemData weapon)
        {
            if (weapon == null || !weapon.AmmoId.IsValid)
                return false;

            for (var i = 0; i < _model.UnlockedSlotCount; i++)
            {
                var slot = _model.GetSlot(i);
                if (slot.count <= 0 || !ItemId.TryParse(slot.itemId, out var slotItemId) || slotItemId != weapon.AmmoId)
                    continue;

                if (!_resolver.TryGet(slotItemId, out var def) || def.ItemType != ItemType.Ammo)
                    continue;

                slot.count--;
                if (slot.count <= 0)
                    slot.itemId = string.Empty;

                _model.NotifyChanged();
                return true;
            }

            return false;
        }

        public bool TryRemoveRandomItem(out ItemData removed, out int slotIndex)
        {
            var candidates = new System.Collections.Generic.List<int>();
            for (var i = 0; i < _model.UnlockedSlotCount; i++)
            {
                var slot = _model.GetSlot(i);
                if (slot.count > 0 && ItemId.TryParse(slot.itemId, out _))
                    candidates.Add(i);
            }

            if (candidates.Count == 0)
            {
                removed = null;
                slotIndex = -1;
                return false;
            }

            slotIndex = candidates[Random.Range(0, candidates.Count)];
            var s = _model.GetSlot(slotIndex);
            if (ItemId.TryParse(s.itemId, out var removedId))
                _resolver.TryGet(removedId, out removed);
            else
                removed = null;
            s.itemId = string.Empty;
            s.count = 0;
            _model.NotifyChanged();
            return true;
        }

        public WeaponItemData PickRandomWeaponInInventory()
        {
            var weapons = new System.Collections.Generic.List<WeaponItemData>();
            for (var i = 0; i < _model.UnlockedSlotCount; i++)
            {
                var slot = _model.GetSlot(i);
                if (slot.count <= 0 || !ItemId.TryParse(slot.itemId, out var slotItemId))
                    continue;

                if (_resolver.TryGet(slotItemId, out var def) && def is WeaponItemData w)
                    weapons.Add(w);
            }

            if (weapons.Count == 0)
                return null;

            return weapons[Random.Range(0, weapons.Count)];
        }

        private int FindFirstEmptyUnlockedSlot()
        {
            for (var i = 0; i < _model.UnlockedSlotCount; i++)
            {
                var slot = _model.GetSlot(i);
                if (slot.count <= 0 || string.IsNullOrEmpty(slot.itemId))
                    return i;
            }

            return -1;
        }
    }
}
