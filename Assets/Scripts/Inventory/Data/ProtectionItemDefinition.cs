using UnityEngine;

namespace Test01.Inventory.Data
{
    /// <summary>
    /// Описание одного предмета защиты. В проекте создаётся из строк <see cref="ProtectionItemsCatalog"/> (рантайм-прокси), отдельный .asset на каждый шлем не нужен.
    /// </summary>
    public class ProtectionItemDefinition : ItemDefinition
    {
        [SerializeField] private int protection;
        [SerializeField] private int cap = 1;

        public int Protection => protection;
        public int Cap => cap;

        /// <summary>Заполняет поля из строки каталога (ТЗ: Id, Type, Protection, Weight, MaxStack).</summary>
        public void ApplyFromEntry(ProtectionItemEntry entry)
        {
            id = entry.Id.Trim();
            itemType = entry.SlotType == ProtectionSlotType.Head ? ItemType.Head : ItemType.Torso;
            protection = Mathf.Max(0, entry.Protection);
            weight = Mathf.Max(0f, entry.Weight);
            maxStack = Mathf.Max(1, entry.MaxStack);
            cap = maxStack;

            displayName = string.IsNullOrWhiteSpace(name) ? id : name.Trim();
            icon = entry.Icon;
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            if (cap < 1)
                cap = 1;
        }
#endif
    }
}
