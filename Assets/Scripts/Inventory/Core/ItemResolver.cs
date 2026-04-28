using Test01.Inventory.Abstractions;

namespace Test01.Inventory
{
    public sealed class ItemResolver : IItemResolver
    {
        private readonly IItemRepository _repository;

        public ItemResolver(IItemRepository repository)
        {
            _repository = repository;
        }

        public bool TryGet(ItemId itemId, out ItemData definition)
        {
            if (!itemId.IsValid || _repository == null)
            {
                definition = null;
                return false;
            }

            return _repository.TryGet(itemId, out definition);
        }
    }
}
