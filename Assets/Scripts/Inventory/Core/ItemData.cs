using Test01.Inventory.Data;
using UnityEngine;

namespace Test01.Inventory
{
    public abstract class ItemData
    {
        protected ItemData(ItemId id, string displayName, Sprite icon, ItemType itemType, float weight, int maxStack)
        {
            Id = id;
            DisplayName = displayName;
            Icon = icon;
            ItemType = itemType;
            Weight = weight;
            MaxStack = maxStack;
        }

        public ItemId Id { get; }
        public string DisplayName { get; }
        public Sprite Icon { get; }
        public ItemType ItemType { get; }
        public float Weight { get; }
        public int MaxStack { get; }
    }

    public sealed class WeaponItemData : ItemData
    {
        public WeaponItemData(ItemId id, string displayName, Sprite icon, float weight, int maxStack, WeaponEntryType catalogEntryType, int damage, ItemId ammoId)
            : base(id, displayName, icon, ItemType.Weapon, weight, maxStack)
        {
            CatalogEntryType = catalogEntryType;
            Damage = damage;
            AmmoId = ammoId;
        }

        public WeaponEntryType CatalogEntryType { get; }
        public int Damage { get; }
        public ItemId AmmoId { get; }
    }

    public sealed class AmmoItemData : ItemData
    {
        public AmmoItemData(ItemId id, string displayName, Sprite icon, float weight, int maxStack, AmmoEntryType catalogEntryType)
            : base(id, displayName, icon, ItemType.Ammo, weight, maxStack)
        {
            CatalogEntryType = catalogEntryType;
        }

        public AmmoEntryType CatalogEntryType { get; }
    }

    public sealed class ProtectionItemData : ItemData
    {
        public ProtectionItemData(ItemId id, string displayName, Sprite icon, ItemType itemType, float weight, int maxStack, int protection, int cap)
            : base(id, displayName, icon, itemType, weight, maxStack)
        {
            Protection = protection;
            Cap = cap;
        }

        public int Protection { get; }
        public int Cap { get; }
    }
}
