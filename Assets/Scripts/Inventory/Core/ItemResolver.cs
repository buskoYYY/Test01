using Test01.Inventory.Data;

namespace Test01.Inventory
{
    public sealed class ItemResolver
    {
        private readonly ItemDatabase _database;

        public ItemResolver(ItemDatabase database)
        {
            _database = database;
        }

        public bool TryGet(string itemId, out ItemDefinition definition)
        {
            if (_database == null)
            {
                definition = null;
                return false;
            }

            return _database.TryGet(itemId, out definition);
        }
    }
}
