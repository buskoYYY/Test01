using Zenject;
using Test01.Inventory;
using Test01.Inventory.Abstractions;
using Test01.Inventory.Data;
using Test01.Inventory.Persistence;
using UnityEngine;

namespace Test01.Inventory.Bootstrap
{
    public sealed class InventoryInstaller : MonoInstaller
    {
        [SerializeField] private ItemDatabase itemDatabase;
        [SerializeField] private InventorySlotUnlockConfig slotUnlockConfig;
        [SerializeField] private string saveFileName = "inventory_save.json";

        public override void InstallBindings()
        {
            Container.Bind<ItemDatabase>().FromInstance(itemDatabase).AsSingle();
            Container.Bind<InventorySlotUnlockConfig>().FromInstance(slotUnlockConfig).AsSingle();

            Container.Bind<IInventoryPersistence>()
                .To<JsonFileInventoryPersistence>()
                .AsSingle()
                .WithArguments(saveFileName);

            Container.Bind<InventoryModel>()
                .FromMethod(ctx => InventoryModelFactory.Create(ctx.Container.Resolve<IInventoryPersistence>()))
                .AsSingle();
            Container.Bind<IInventoryReadModel>()
                .FromResolveGetter<InventoryModel>(model => model);

            Container.Bind<IItemRepository>()
                .To<RuntimeItemRepository>()
                .AsSingle();

            Container.Bind<IItemResolver>()
                .To<ItemResolver>()
                .AsSingle();

            Container.Bind<InventoryService>().AsSingle();
            Container.Bind<IInventoryService>()
                .FromResolveGetter<InventoryService>(service => service);
            Container.Bind<IInventorySaveService>().To<InventorySaveService>().AsSingle();
        }
    }
}