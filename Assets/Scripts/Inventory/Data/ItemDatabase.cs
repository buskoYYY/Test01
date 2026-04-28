using UnityEngine;

namespace Test01.Inventory.Data
{
    [CreateAssetMenu(fileName = "ItemDatabase", menuName = "Test01/Inventory/Item Database")]
    public class ItemDatabase : ScriptableObject
    {
        [SerializeField] private WeaponsCatalog weaponsCatalog;
        [SerializeField] private AmmoItemsCatalog ammoItemsCatalog;
        [SerializeField] private ProtectionItemsCatalog protectionItemsCatalog;

        public WeaponsCatalog WeaponsCatalog => weaponsCatalog;
        public AmmoItemsCatalog AmmoCatalog => ammoItemsCatalog;
        public ProtectionItemsCatalog ProtectionCatalog => protectionItemsCatalog;

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (weaponsCatalog == null || ammoItemsCatalog == null || protectionItemsCatalog == null)
                Debug.LogWarning($"{name}: assign all catalogs in ItemDatabase.", this);
        }
#endif
    }
}
