using UnityEngine;

namespace Test01.Inventory.Data
{
    /// <summary>Оружие задаётся строками <see cref="WeaponsCatalog"/> (рантайм-прокси).</summary>
    public class WeaponItemDefinition : ItemDefinition
    {
        [SerializeField] private WeaponEntryType catalogEntryType;
        [SerializeField] private int damage;
        [SerializeField] private string ammoId;

        public WeaponEntryType CatalogEntryType => catalogEntryType;
        public int Damage => damage;
        public string AmmoId => ammoId;

        public void ApplyFromEntry(WeaponItemEntry entry)
        {
            id = entry.Id.Trim();
            itemType = ItemType.Weapon;
            catalogEntryType = entry.Type;
            damage = Mathf.Max(0, entry.Damage);
            ammoId = string.IsNullOrWhiteSpace(entry.AmmoId) ? string.Empty : entry.AmmoId.Trim();
            weight = Mathf.Max(0f, entry.Weight);
            maxStack = Mathf.Max(1, entry.MaxStack);
            displayName = id;
            icon = entry.Icon;
        }
    }
}
