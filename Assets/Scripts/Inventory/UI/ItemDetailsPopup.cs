using Test01.Inventory.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Test01.Inventory.UI
{
    public sealed class ItemDetailsPopup : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private TextMeshProUGUI body;
        [SerializeField] private Button closeButton;

        private void Awake()
        {
            if (closeButton != null)
                closeButton.onClick.AddListener(Hide);
            Hide();
        }

        private void OnDestroy()
        {
            if (closeButton != null)
                closeButton.onClick.RemoveListener(Hide);
        }

        public void Show(ItemDefinition def, int countInSlot)
        {
            var text = ItemDescriptionFormatter.Build(def, countInSlot);
            if (body != null)
                body.text = text;

            if (panelRoot != null)
                panelRoot.SetActive(true);
        }

        public void Hide()
        {
            if (panelRoot != null)
                panelRoot.SetActive(false);
        }
    }
}
