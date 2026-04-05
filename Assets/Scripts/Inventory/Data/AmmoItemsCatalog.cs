using System.Collections.Generic;
using UnityEngine;

namespace Test01.Inventory.Data
{
    /// <summary>Колонка Type в каталоге патронов. Сейчас одно значение; новые варианты добавлять сюда.</summary>
    public enum AmmoEntryType
    {
        Ammo = 0
    }

    [System.Serializable]
    public struct AmmoItemEntry
    {
        [SerializeField] private string id;
        [SerializeField] private AmmoEntryType type;
        [SerializeField] private float weight;
        [SerializeField] private int maxStack;
        [SerializeField] private Sprite icon;

        public string Id => id;
        public AmmoEntryType Type => type;
        public float Weight => weight;
        public int MaxStack => maxStack;
        public Sprite Icon => icon;

        public bool IsValid => !string.IsNullOrWhiteSpace(id);
    }

    [CreateAssetMenu(fileName = "AmmoItemsCatalog", menuName = "Test01/Inventory/Ammo Items Catalog")]
    public class AmmoItemsCatalog : ScriptableObject
    {
        [SerializeField] private List<AmmoItemEntry> items = new List<AmmoItemEntry>();

        public IReadOnlyList<AmmoItemEntry> Items => items;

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

                Debug.LogWarning($"Duplicate ammo id '{key}' in {name} (index {i}).", this);
            }
        }
#endif
    }
}
