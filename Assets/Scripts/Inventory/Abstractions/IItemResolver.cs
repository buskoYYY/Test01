namespace Test01.Inventory.Abstractions
{
    public interface IItemResolver
    {
        bool TryGet(ItemId itemId, out ItemData definition);
    }
}
