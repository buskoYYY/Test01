using System.Globalization;
using Test01.Inventory.Abstractions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Test01.Inventory.UI
{
    public sealed class InventoryWeightView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI tmpLabel;

        private IInventoryReadModel _model;
        private IInventoryService _service;

        [Inject]
        public void Construct(IInventoryReadModel model, IInventoryService service)
        {
            _model = model;
            _service = service;
        }

        private void Start()
        {
            if (_model == null || _service == null)
            {
                Debug.LogError("InventoryWeightView: model or service is not ready.", this);
                return;
            }

            if (tmpLabel == null)
                Debug.LogError("InventoryWeightView: assign TextMeshProUGUI or legacy Text.", this);

            _model.StateChanged += OnInventoryChanged;
            Refresh();
        }

        private void OnDestroy()
        {
            if (_model != null)
                _model.StateChanged -= OnInventoryChanged;
        }

        private void OnInventoryChanged()
        {
            Refresh();
        }

        private void Refresh()
        {
            if (_service == null)
                return;

            var w = _service.GetTotalWeight();
            var formatted = w.ToString("0.##", CultureInfo.InvariantCulture);
            var text = $"Вес: ({formatted})";

            if (tmpLabel != null)
                tmpLabel.text = text;
        }
    }
}
