using System.Collections.Generic;
using UnityEngine;

namespace Test01.Inventory.Data
{
    /// <summary>Колонка Type в каталоге оружия. Сейчас одно значение; новые варианты добавлять сюда.</summary>
    public enum WeaponEntryType
    {
        Weapon = 0
    }

    [System.Serializable]
    public struct WeaponItemEntry
    {
        [SerializeField] private string id;
        [SerializeField] private WeaponEntryType type;
        [SerializeField] private int damage;
        [SerializeField] private string ammoId;
        [SerializeField] private float weight;
        [SerializeField] private int maxStack;
        [SerializeField] private Sprite icon;

        public string Id => id;
        public WeaponEntryType Type => type;
        public int Damage => damage;
        public string AmmoId => ammoId;
        public float Weight => weight;
        public int MaxStack => maxStack;
        public Sprite Icon => icon;

        public bool IsValid => !string.IsNullOrWhiteSpace(id);
    }

    [CreateAssetMenu(fileName = "WeaponsCatalog", menuName = "Test01/Inventory/Weapons Catalog")]
    public class WeaponsCatalog : ScriptableObject
    {
        [SerializeField] private List<WeaponItemEntry> items = new List<WeaponItemEntry>();

        public IReadOnlyList<WeaponItemEntry> Items => items;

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

                Debug.LogWarning($"Duplicate weapon id '{key}' in {name} (index {i}).", this);
            }
        }
#endif
    }
}
