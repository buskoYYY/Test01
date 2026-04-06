using System.Text;
using Test01.Inventory.Data;

namespace Test01.Inventory.UI
{
    public static class ItemDescriptionFormatter
    {
        public static string Build(ItemDefinition def, int countInSlot)
        {
            if (def == null)
                return string.Empty;

            var sb = new StringBuilder();
            sb.AppendLine($"Название: {def.DisplayName}");
            sb.AppendLine($"Тип: {FormatItemType(def.ItemType)}");
            sb.AppendLine($"Вес (за ед.): {def.Weight}");
            sb.AppendLine($"Макс. стак: {def.MaxStack}");
            sb.AppendLine($"В слоте: {countInSlot} шт.");

            switch (def)
            {
                case WeaponItemDefinition w:
                    sb.AppendLine($"Урон: {w.Damage}");
                    sb.AppendLine($"Патроны (Ammo Id): {w.AmmoId}");
                    sb.AppendLine($"Подтип оружия: {w.CatalogEntryType}");
                    break;
                case AmmoItemDefinition a:
                    sb.AppendLine($"Подтип патронов: {a.CatalogEntryType}");
                    break;
                case ProtectionItemDefinition p:
                    sb.AppendLine($"Защита: {p.Protection}");
                    sb.AppendLine($"Cap: {p.Cap}");
                    sb.AppendLine($"Слот экипировки: {(p.ItemType == ItemType.Head ? "Голова" : "Торс")}");
                    break;
            }

            return sb.ToString().TrimEnd();
        }

        private static string FormatItemType(ItemType t)
        {
            return t switch
            {
                ItemType.Weapon => "Оружие",
                ItemType.Head => "Голова",
                ItemType.Torso => "Торс",
                ItemType.Ammo => "Патроны",
                _ => t.ToString()
            };
        }
    }
}
