using System;
using Test01.Inventory.Data;
using Test01.Inventory.Persistence;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Test01.Inventory
{
    public sealed class InventoryService
    {
        private readonly InventoryModel _model;
        private readonly ItemResolver _resolver;
        private readonly InventorySlotUnlockConfig _unlockConfig;

        public InventoryService(
            InventoryModel model,
            ItemResolver resolver,
            InventorySlotUnlockConfig unlockConfig)
        {
            _model = model;
            _resolver = resolver;
            _unlockConfig = unlockConfig;
        }

        public InventoryModel Model => _model;

        public ItemResolver ItemResolver => _resolver;

        public static int GetEffectiveMaxStack(ItemDefinition definition)
        {
            if (definition is ProtectionItemDefinition protection)
                return Mathf.Min(definition.MaxStack, Mathf.Max(1, protection.Cap));

            return Mathf.Max(1, definition.MaxStack);
        }

        public float GetTotalWeight()
        {
            var total = 0f;
            for (var i = 0; i < _model.UnlockedSlotCount; i++)
            {
                var slot = _model.GetSlot(i);
                if (slot.count <= 0 || string.IsNullOrEmpty(slot.itemId))
                    continue;

                if (!_resolver.TryGet(slot.itemId, out var def))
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

            if (from.count <= 0 || string.IsNullOrEmpty(from.itemId))
                return false;

            if (!_resolver.TryGet(from.itemId, out var fromDef))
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

            if (string.Equals(to.itemId, from.itemId, StringComparison.Ordinal))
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

        public bool TryAddItem(ItemDefinition item, int count)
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
                    if (slot.itemId != item.Id || slot.count <= 0)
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
                slot.itemId = item.Id;
                slot.count = add;
                remaining -= add;
            }

            _model.NotifyChanged();
            return true;
        }

        public bool IsInventoryFullFor(ItemDefinition item, int count)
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
                    if (slot.itemId != item.Id || slot.count <= 0)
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

        public bool TryConsumeOneAmmoForWeapon(WeaponItemDefinition weapon)
        {
            if (weapon == null || string.IsNullOrEmpty(weapon.AmmoId))
                return false;

            for (var i = 0; i < _model.UnlockedSlotCount; i++)
            {
                var slot = _model.GetSlot(i);
                if (slot.count <= 0 || slot.itemId != weapon.AmmoId)
                    continue;

                if (!_resolver.TryGet(slot.itemId, out var def) || def.ItemType != ItemType.Ammo)
                    continue;

                slot.count--;
                if (slot.count <= 0)
                    slot.itemId = string.Empty;

                _model.NotifyChanged();
                return true;
            }

            return false;
        }

        public bool TryRemoveRandomItem(out ItemDefinition removed, out int slotIndex)
        {
            var candidates = new System.Collections.Generic.List<int>();
            for (var i = 0; i < _model.UnlockedSlotCount; i++)
            {
                var slot = _model.GetSlot(i);
                if (slot.count > 0 && !string.IsNullOrEmpty(slot.itemId))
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
            _resolver.TryGet(s.itemId, out removed);
            s.itemId = string.Empty;
            s.count = 0;
            _model.NotifyChanged();
            return true;
        }

        public WeaponItemDefinition PickRandomWeaponInInventory()
        {
            var weapons = new System.Collections.Generic.List<WeaponItemDefinition>();
            for (var i = 0; i < _model.UnlockedSlotCount; i++)
            {
                var slot = _model.GetSlot(i);
                if (slot.count <= 0 || string.IsNullOrEmpty(slot.itemId))
                    continue;

                if (_resolver.TryGet(slot.itemId, out var def) && def is WeaponItemDefinition w)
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
