using Test01.Inventory;
using Test01.Inventory.Data;
using Test01.Inventory.Bootstrap;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Test01.Inventory.Gameplay
{
    public sealed class GameplayCommandHandler : MonoBehaviour
    {
        [SerializeField] private InventoryBootstrap bootstrap;
        [SerializeField] private GameplayUIConfig uiConfig;

        private InventoryService _service;
        private ItemDatabase _database;

        private void Awake()
        {
            if (bootstrap == null)
            {
                Debug.LogError("GameplayCommandHandler: InventoryBootstrap is not assigned.", this);
                enabled = false;
                return;
            }

            _service = bootstrap.Service;
            _database = bootstrap.ItemDatabase;
        }

        public void AddRandomCoins()
        {
            EnsureReady();
            var min = uiConfig != null ? uiConfig.AddCoinsMin : 9;
            var max = uiConfig != null ? uiConfig.AddCoinsMax : 99;
            var amount = Random.Range(min, max + 1);
            _service.Model.Wallet.Add(amount);
            Debug.Log($"Добавлено ({amount}) монет");
            bootstrap.Save();
        }

        public void AddRandomItem()
        {
            EnsureReady();
            var item = PickRandomEquipment();
            if (item == null)
            {
                Debug.LogWarning("Нет предметов в базе данных.");
                return;
            }

            if (_service.IsInventoryFullFor(item, 1) || !_service.TryAddItem(item, 1))
                Debug.Log("Инвентарь полон");
            else
                bootstrap.Save();
        }

        public void AddRandomAmmo()
        {
            EnsureReady();
            var min = uiConfig != null ? uiConfig.AddAmmoMin : 10;
            var max = uiConfig != null ? uiConfig.AddAmmoMax : 30;
            var amount = Random.Range(min, max + 1);

            var ammo = PickRandomAmmo();
            if (ammo == null)
            {
                Debug.LogWarning("Нет патронов в базе данных.");
                return;
            }

            if (_service.IsInventoryFullFor(ammo, amount) || !_service.TryAddItem(ammo, amount))
                Debug.Log("Инвентарь полон");
            else
                bootstrap.Save();
        }

        public void ShootRandom()
        {
            EnsureReady();
            var weapon = _service.PickRandomWeaponInInventory();
            if (weapon == null)
            {
                Debug.Log("Нет оружия");
                return;
            }

            if (!_service.TryConsumeOneAmmoForWeapon(weapon))
                Debug.Log($"Нет патронов для {weapon.DisplayName}");
            else
                bootstrap.Save();
        }

        public void RemoveRandomItem()
        {
            EnsureReady();
            if (!_service.TryRemoveRandomItem(out _, out _))
                Debug.Log("Инвентарь пуст");
            else
                bootstrap.Save();
        }

        private void EnsureReady()
        {
            if (_service == null)
                _service = bootstrap.Service;
        }

        private ItemDefinition PickRandomEquipment()
        {
            if (_database == null)
                return null;

            var roll = Random.Range(0, 3);
            if (roll == 0 && _database.Weapons != null && _database.Weapons.Count > 0)
                return _database.Weapons[Random.Range(0, _database.Weapons.Count)];
            if (roll == 1 && _database.HeadItems != null && _database.HeadItems.Count > 0)
                return _database.HeadItems[Random.Range(0, _database.HeadItems.Count)];
            if (_database.TorsoItems != null && _database.TorsoItems.Count > 0)
                return _database.TorsoItems[Random.Range(0, _database.TorsoItems.Count)];

            if (_database.Weapons != null && _database.Weapons.Count > 0)
                return _database.Weapons[Random.Range(0, _database.Weapons.Count)];
            if (_database.HeadItems != null && _database.HeadItems.Count > 0)
                return _database.HeadItems[Random.Range(0, _database.HeadItems.Count)];
            return null;
        }

        private AmmoItemDefinition PickRandomAmmo()
        {
            if (_database?.AmmoItems == null || _database.AmmoItems.Count == 0)
                return null;

            return _database.AmmoItems[Random.Range(0, _database.AmmoItems.Count)];
        }

    }
}
