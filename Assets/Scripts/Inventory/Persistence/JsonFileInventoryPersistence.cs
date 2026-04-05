using System.IO;
using UnityEngine;

namespace Test01.Inventory.Persistence
{
    public sealed class JsonFileInventoryPersistence : IInventoryPersistence
    {
        private readonly string _fullPath;

        public JsonFileInventoryPersistence(string fileName = "inventory_save.json")
        {
            _fullPath = Path.Combine(Application.persistentDataPath, fileName);
        }

        public bool TryLoad(out InventorySaveData data)
        {
            data = null;

            if (!File.Exists(_fullPath))
                return false;

            try
            {
                var json = File.ReadAllText(_fullPath);
                data = JsonUtility.FromJson<InventorySaveData>(json);
                if (data?.slots == null || data.slots.Length != Test01.Inventory.InventoryConstants.TotalSlots)
                    return false;

                return true;
            }
            catch (IOException)
            {
                return false;
            }
        }

        public void Save(InventorySaveData data)
        {
            if (data == null)
                return;

            var json = JsonUtility.ToJson(data, true);
            var directory = Path.GetDirectoryName(_fullPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            File.WriteAllText(_fullPath, json);
        }
    }
}
