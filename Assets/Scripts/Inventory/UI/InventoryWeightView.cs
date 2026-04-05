using System.Globalization;
using Test01.Inventory;
using Test01.Inventory.Bootstrap;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Test01.Inventory.UI
{
    /// <summary>Показывает суммарный вес инвентаря и обновляется при изменении слотов.</summary>
    public sealed class InventoryWeightView : MonoBehaviour
    {
        [SerializeField] private InventoryBootstrap bootstrap;
        [SerializeField] private TextMeshProUGUI tmpLabel;
        [SerializeField] private Text legacyLabel;

        private InventoryModel _model;
        private InventoryService _service;

        private void Start()
        {
            if (bootstrap == null)
            {
                Debug.LogError("InventoryWeightView: InventoryBootstrap is not assigned.", this);
                return;
            }

            _model = bootstrap.Model;
            _service = bootstrap.Service;
            if (_model == null || _service == null)
            {
                Debug.LogError("InventoryWeightView: model or service is not ready.", this);
                return;
            }

            if (tmpLabel == null && legacyLabel == null)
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
            else if (legacyLabel != null)
                legacyLabel.text = text;
        }
    }
}
