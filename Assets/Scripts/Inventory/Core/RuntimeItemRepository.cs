using System.Collections.Generic;
using Test01.Inventory.Abstractions;
using Test01.Inventory.Data;
using UnityEngine;

namespace Test01.Inventory
{
    public sealed class RuntimeItemRepository : IItemRepository
    {
        private readonly Dictionary<ItemId, ItemData> _byId = new Dictionary<ItemId, ItemData>();
        private readonly List<WeaponItemData> _weapons = new List<WeaponItemData>();
        private readonly List<AmmoItemData> _ammoItems = new List<AmmoItemData>();
        private readonly List<ProtectionItemData> _headItems = new List<ProtectionItemData>();
        private readonly List<ProtectionItemData> _torsoItems = new List<ProtectionItemData>();

        public RuntimeItemRepository(ItemDatabase database)
        {
            if (database == null)
            {
                Debug.LogError("RuntimeItemRepository: ItemDatabase is null.");
                return;
            }

            Build(database);
        }

        public IReadOnlyList<WeaponItemData> Weapons => _weapons;
        public IReadOnlyList<AmmoItemData> AmmoItems => _ammoItems;
        public IReadOnlyList<ProtectionItemData> HeadItems => _headItems;
        public IReadOnlyList<ProtectionItemData> TorsoItems => _torsoItems;

        public bool TryGet(ItemId itemId, out ItemData definition)
        {
            if (!itemId.IsValid)
            {
                definition = null;
                return false;
            }

            return _byId.TryGetValue(itemId, out definition);
        }

        public void Dispose()
        {
            _byId.Clear();
            _weapons.Clear();
            _ammoItems.Clear();
            _headItems.Clear();
            _torsoItems.Clear();
        }

        private void Build(ItemDatabase database)
        {
            if (database.AmmoCatalog != null && database.AmmoCatalog.Items != null)
            {
                foreach (var entry in database.AmmoCatalog.Items)
                {
                    if (!entry.IsValid)
                        continue;

                    var id = ItemId.ParseOrEmpty(entry.Id);
                    if (!id.IsValid)
                        continue;
                    var def = new AmmoItemData(
                        id,
                        id.Value,
                        entry.Icon,
                        Mathf.Max(0f, entry.Weight),
                        Mathf.Max(1, entry.MaxStack),
                        entry.Type);

                    if (!TryRegister(def, database.name))
                        continue;

                    _ammoItems.Add(def);
                }
            }

            if (database.WeaponsCatalog != null && database.WeaponsCatalog.Items != null)
            {
                foreach (var entry in database.WeaponsCatalog.Items)
                {
                    if (!entry.IsValid)
                        continue;

                    var id = ItemId.ParseOrEmpty(entry.Id);
                    if (!id.IsValid)
                        continue;
                    var ammoId = ItemId.ParseOrEmpty(entry.AmmoId);
                    var def = new WeaponItemData(
                        id,
                        id.Value,
                        entry.Icon,
                        Mathf.Max(0f, entry.Weight),
                        Mathf.Max(1, entry.MaxStack),
                        entry.Type,
                        Mathf.Max(0, entry.Damage),
                        ammoId);

                    if (!TryRegister(def, database.name))
                        continue;

                    _weapons.Add(def);
                }
            }

            if (database.ProtectionCatalog != null && database.ProtectionCatalog.Items != null)
            {
                foreach (var entry in database.ProtectionCatalog.Items)
                {
                    if (!entry.IsValid)
                        continue;

                    var id = ItemId.ParseOrEmpty(entry.Id);
                    if (!id.IsValid)
                        continue;
                    var itemType = entry.SlotType == ProtectionSlotType.Head ? ItemType.Head : ItemType.Torso;
                    var maxStack = Mathf.Max(1, entry.MaxStack);
                    var def = new ProtectionItemData(
                        id,
                        id.Value,
                        entry.Icon,
                        itemType,
                        Mathf.Max(0f, entry.Weight),
                        maxStack,
                        Mathf.Max(0, entry.Protection),
                        maxStack);

                    if (!TryRegister(def, database.name))
                        continue;

                    if (def.ItemType == ItemType.Head)
                        _headItems.Add(def);
                    else if (def.ItemType == ItemType.Torso)
                        _torsoItems.Add(def);
                }
            }
        }

        private bool TryRegister(ItemData def, string databaseName)
        {
            if (!def.Id.IsValid)
                return false;

            if (_byId.ContainsKey(def.Id))
            {
                Debug.LogWarning($"Duplicate item id '{def.Id}' in {databaseName}.");
                return false;
            }

            _byId[def.Id] = def;
            return true;
        }
    }
}
