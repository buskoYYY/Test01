using Test01.Inventory;
using Test01.Inventory.Abstractions;
using Test01.Inventory.Data;
using UnityEngine;
using Zenject;
using Random = UnityEngine.Random;

namespace Test01.Inventory.Gameplay
{
    public sealed class GameplayCommandHandler : MonoBehaviour
    {
        [SerializeField] private GameplayUIConfig uiConfig;

        private IInventoryService _service;
        private IItemRepository _itemRepository;
        private IInventorySaveService _saveService;

        [Inject]
        public void Construct(
            IInventoryService service,
            IItemRepository itemRepository,
            IInventorySaveService saveService)
        {
            _service = service;
            _itemRepository = itemRepository;
            _saveService = saveService;
        }

        public void AddRandomCoins()
        {
            EnsureReady();
            var min = uiConfig != null ? uiConfig.AddCoinsMin : 9;
            var max = uiConfig != null ? uiConfig.AddCoinsMax : 99;
            var amount = Random.Range(min, max + 1);
            _service.Model.Wallet.Add(amount);
            Debug.Log($"Добавлено ({amount}) монет");
            _saveService?.Save();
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
                _saveService?.Save();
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
                _saveService?.Save();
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
                _saveService?.Save();
        }

        public void RemoveRandomItem()
        {
            EnsureReady();
            if (!_service.TryRemoveRandomItem(out _, out _))
                Debug.Log("Инвентарь пуст");
            else
                _saveService?.Save();
        }

        private void EnsureReady()
        {
            if (_service == null || _itemRepository == null)
                Debug.LogError("GameplayCommandHandler: dependencies are not injected.", this);
        }

        private ItemData PickRandomEquipment()
        {
            if (_itemRepository == null)
                return null;

            var roll = Random.Range(0, 3);
            if (roll == 0 && _itemRepository.Weapons != null && _itemRepository.Weapons.Count > 0)
                return _itemRepository.Weapons[Random.Range(0, _itemRepository.Weapons.Count)];
            if (roll == 1 && _itemRepository.HeadItems != null && _itemRepository.HeadItems.Count > 0)
                return _itemRepository.HeadItems[Random.Range(0, _itemRepository.HeadItems.Count)];
            if (_itemRepository.TorsoItems != null && _itemRepository.TorsoItems.Count > 0)
                return _itemRepository.TorsoItems[Random.Range(0, _itemRepository.TorsoItems.Count)];

            if (_itemRepository.Weapons != null && _itemRepository.Weapons.Count > 0)
                return _itemRepository.Weapons[Random.Range(0, _itemRepository.Weapons.Count)];
            if (_itemRepository.HeadItems != null && _itemRepository.HeadItems.Count > 0)
                return _itemRepository.HeadItems[Random.Range(0, _itemRepository.HeadItems.Count)];
            return null;
        }

        private AmmoItemData PickRandomAmmo()
        {
            if (_itemRepository?.AmmoItems == null || _itemRepository.AmmoItems.Count == 0)
                return null;

            return _itemRepository.AmmoItems[Random.Range(0, _itemRepository.AmmoItems.Count)];
        }
    }
}
