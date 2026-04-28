using System;
using System.Collections.Generic;
namespace Test01.Inventory.Abstractions
{
    public interface IItemRepository : IDisposable
    {
        IReadOnlyList<WeaponItemData> Weapons { get; }
        IReadOnlyList<AmmoItemData> AmmoItems { get; }
        IReadOnlyList<ProtectionItemData> HeadItems { get; }
        IReadOnlyList<ProtectionItemData> TorsoItems { get; }
        bool TryGet(ItemId itemId, out ItemData definition);
    }
}
