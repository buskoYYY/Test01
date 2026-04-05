using UnityEngine;

namespace Test01.Inventory.Data
{
    /// <summary>Патроны задаются строками <see cref="AmmoItemsCatalog"/> (рантайм-прокси).</summary>
    public class AmmoItemDefinition : ItemDefinition
    {
        [SerializeField] private AmmoEntryType catalogEntryType;

        public AmmoEntryType CatalogEntryType => catalogEntryType;

        public void ApplyFromEntry(AmmoItemEntry entry)
        {
            id = entry.Id.Trim();
            itemType = ItemType.Ammo;
            catalogEntryType = entry.Type;
            weight = Mathf.Max(0f, entry.Weight);
            maxStack = Mathf.Max(1, entry.MaxStack);
            displayName = id;
            icon = entry.Icon;
        }
    }
}
