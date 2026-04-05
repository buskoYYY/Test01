using System.Collections.Generic;
using UnityEngine;

namespace Test01.Inventory.Data
{
    /// <summary>Head / Torso из таблицы «Предметы защиты» в ТЗ.</summary>
    public enum ProtectionSlotType
    {
        Head = 0,
        Torso = 1
    }

    [System.Serializable]
    public struct ProtectionItemEntry
    {
        [SerializeField] private string id;
        [SerializeField] private ProtectionSlotType slotType;
        [SerializeField] private int protection;
        [SerializeField] private float weight;
        [SerializeField] private int maxStack;
        [SerializeField] private Sprite icon;

        public string Id => id;
        public ProtectionSlotType SlotType => slotType;
        public int Protection => protection;
        public float Weight => weight;
        public int MaxStack => maxStack;
        public Sprite Icon => icon;

        public bool IsValid => !string.IsNullOrWhiteSpace(id);
    }

    [CreateAssetMenu(fileName = "ProtectionItemsCatalog", menuName = "Test01/Inventory/Protection Items Catalog")]
    public class ProtectionItemsCatalog : ScriptableObject
    {
        [SerializeField] private List<ProtectionItemEntry> items = new List<ProtectionItemEntry>();

        public IReadOnlyList<ProtectionItemEntry> Items => items;

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (items == null)
                return;

            var seen = new HashSet<string>();
            for (var i = 0; i < items.Count; i++)
            {
                var e = items[i];
                if (!e.IsValid)
                    continue;

                var key = e.Id.Trim();
                if (seen.Add(key))
                    continue;

                Debug.LogWarning($"Duplicate protection item id '{key}' in {name} (index {i}).", this);
            }

            for (var i = 0; i < items.Count; i++)
            {
                if (items[i].MaxStack < 1)
                {
                    var e = items[i];
                    Debug.LogWarning($"MaxStack must be >= 1 for '{e.Id}'.", this);
                }

                if (items[i].Weight < 0f)
                    Debug.LogWarning($"Weight must be >= 0 for '{items[i].Id}'.", this);
            }
        }
#endif
    }
}
