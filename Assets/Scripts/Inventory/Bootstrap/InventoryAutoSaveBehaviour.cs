using Test01.Inventory.Abstractions;
using UnityEngine;
using Zenject;

namespace Test01.Inventory.Bootstrap
{
    public sealed class InventoryAutoSaveBehaviour : MonoBehaviour
    {
        private IInventorySaveService _saveService;

        [Inject]
        public void Construct(IInventorySaveService saveService)
        {
            _saveService = saveService;
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
                _saveService?.Save();
        }

        private void OnApplicationQuit()
        {
            _saveService?.Save();
        }
    }
}
