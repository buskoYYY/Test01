using System.Collections.Generic;
using UnityEngine;

namespace Test01.Inventory.Data
{
    [CreateAssetMenu(fileName = "ItemDatabase", menuName = "Test01/Inventory/Item Database")]
    public class ItemDatabase : ScriptableObject
    {
        [SerializeField] private WeaponsCatalog weaponsCatalog;
        [SerializeField] private AmmoItemsCatalog ammoItemsCatalog;
        [SerializeField] private ProtectionItemsCatalog protectionItemsCatalog;

        private Dictionary<string, ItemDefinition> _byId;
        private readonly List<WeaponItemDefinition> _weaponsCache = new List<WeaponItemDefinition>();
        private readonly List<AmmoItemDefinition> _ammoCache = new List<AmmoItemDefinition>();
        private readonly List<ProtectionItemDefinition> _headItemsCache = new List<ProtectionItemDefinition>();
        private readonly List<ProtectionItemDefinition> _torsoItemsCache = new List<ProtectionItemDefinition>();
        private readonly List<Object> _runtimeProxies = new List<Object>();

        public IReadOnlyList<WeaponItemDefinition> Weapons
        {
            get
            {
                EnsureLookup();
                return _weaponsCache;
            }
        }

        public IReadOnlyList<AmmoItemDefinition> AmmoItems
        {
            get
            {
                EnsureLookup();
                return _ammoCache;
            }
        }

        public IReadOnlyList<ProtectionItemDefinition> HeadItems
        {
            get
            {
                EnsureLookup();
                return _headItemsCache;
            }
        }

        public IReadOnlyList<ProtectionItemDefinition> TorsoItems
        {
            get
            {
                EnsureLookup();
                return _torsoItemsCache;
            }
        }

        private void OnEnable()
        {
            BuildLookup();
        }

        private void EnsureLookup()
        {
            if (_byId == null)
                BuildLookup();
        }

        public void BuildLookup()
        {
            DestroyRuntimeProxies();

            _byId = new Dictionary<string, ItemDefinition>();

            if (ammoItemsCatalog != null && ammoItemsCatalog.Items != null)
            {
                foreach (var entry in ammoItemsCatalog.Items)
                {
                    if (!entry.IsValid)
                        continue;

                    var def = ScriptableObject.CreateInstance<AmmoItemDefinition>();
                    def.hideFlags = HideFlags.HideAndDontSave;
                    def.name = $"[Runtime] {entry.Id}";
                    def.ApplyFromEntry(entry);

                    if (!TryRegister(def))
                    {
                        DestroyProxy(def);
                        continue;
                    }

                    _runtimeProxies.Add(def);
                    _ammoCache.Add(def);
                }
            }

            if (weaponsCatalog != null && weaponsCatalog.Items != null)
            {
                foreach (var entry in weaponsCatalog.Items)
                {
                    if (!entry.IsValid)
                        continue;

                    var def = ScriptableObject.CreateInstance<WeaponItemDefinition>();
                    def.hideFlags = HideFlags.HideAndDontSave;
                    def.name = $"[Runtime] {entry.Id}";
                    def.ApplyFromEntry(entry);

                    if (!TryRegister(def))
                    {
                        DestroyProxy(def);
                        continue;
                    }

                    _runtimeProxies.Add(def);
                    _weaponsCache.Add(def);
                }
            }

            if (protectionItemsCatalog != null && protectionItemsCatalog.Items != null)
            {
                foreach (var entry in protectionItemsCatalog.Items)
                {
                    if (!entry.IsValid)
                        continue;

                    var def = ScriptableObject.CreateInstance<ProtectionItemDefinition>();
                    def.hideFlags = HideFlags.HideAndDontSave;
                    def.name = $"[Runtime] {entry.Id}";
                    def.ApplyFromEntry(entry);

                    if (!TryRegister(def))
                    {
                        DestroyProxy(def);
                        continue;
                    }

                    _runtimeProxies.Add(def);

                    if (def.ItemType == ItemType.Head)
                        _headItemsCache.Add(def);
                    else if (def.ItemType == ItemType.Torso)
                        _torsoItemsCache.Add(def);
                }
            }
        }

        private bool TryRegister(ItemDefinition def)
        {
            if (string.IsNullOrEmpty(def.Id))
                return false;

            if (_byId.ContainsKey(def.Id))
            {
                Debug.LogWarning($"Duplicate item id '{def.Id}' in {name}.", this);
                return false;
            }

            _byId[def.Id] = def;
            return true;
        }

        public bool TryGet(string itemId, out ItemDefinition definition)
        {
            EnsureLookup();

            if (string.IsNullOrEmpty(itemId))
            {
                definition = null;
                return false;
            }

            return _byId.TryGetValue(itemId, out definition);
        }

        private void DestroyRuntimeProxies()
        {
            for (var i = 0; i < _runtimeProxies.Count; i++)
                DestroyProxy(_runtimeProxies[i]);

            _runtimeProxies.Clear();
            _weaponsCache.Clear();
            _ammoCache.Clear();
            _headItemsCache.Clear();
            _torsoItemsCache.Clear();
        }

        private static void DestroyProxy(Object obj)
        {
            if (obj == null)
                return;

            if (Application.isPlaying)
                Object.Destroy(obj);
            else
                Object.DestroyImmediate(obj);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            _byId = null;
        }
#endif
    }
}
