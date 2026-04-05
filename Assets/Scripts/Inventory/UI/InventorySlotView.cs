using Test01.Inventory.Bootstrap;
using Test01.Inventory.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Test01.Inventory.UI
{
    /// <summary>Один слот: пустой / предмет+стак / замок+цена.</summary>
    public sealed class InventorySlotView : MonoBehaviour
    {
        [SerializeField] private Image itemIcon;
        [SerializeField] private GameObject stackBadge;
        [SerializeField] private TextMeshProUGUI stackLabel;
        [SerializeField] private Text stackLabelLegacy;
        [SerializeField] private GameObject lockedOverlay;
        [SerializeField] private TextMeshProUGUI unlockPriceLabel;
        [SerializeField] private Text unlockPriceLegacy;
        [SerializeField] private Button slotButton;
        [Tooltip("Фон/рамка слота. Если пусто — берётся Image с Target Graphic у Slot Button (часто совпадают). Цвет синхронизируется и с Color Block кнопки, иначе Color Tint затирает tint.")]
        [SerializeField] private Image slotFrameImage;
        [SerializeField] private Color unlockedSlotColor = Color.white;
        [SerializeField] private Color lockedSlotColor = new Color(0.45f, 0.45f, 0.45f, 1f);

        private int _slotIndex;
        private InventoryService _service;
        private InventoryBootstrap _bootstrap;
        private InventorySlotUnlockConfig _unlockConfig;

        private void OnDestroy()
        {
            if (slotButton != null)
                slotButton.onClick.RemoveListener(OnSlotClicked);
        }

        public void Initialize(
            int slotIndex,
            InventoryService service,
            InventoryBootstrap bootstrap,
            InventorySlotUnlockConfig unlockConfig)
        {
            _slotIndex = slotIndex;
            _service = service;
            _bootstrap = bootstrap;
            _unlockConfig = unlockConfig;

            if (slotButton != null)
            {
                slotButton.onClick.RemoveListener(OnSlotClicked);
                slotButton.onClick.AddListener(OnSlotClicked);
            }
        }

        public void Refresh()
        {
            if (_service == null)
                return;

            var model = _service.Model;
            var unlocked = _slotIndex < model.UnlockedSlotCount;

            if (!unlocked)
            {
                if (lockedOverlay != null)
                    lockedOverlay.SetActive(true);

                ApplySlotFrameColor(lockedSlotColor);
                SetUnlockPriceWidgetsActive(true);
                ClearItemIcon();
                SetStackVisible(false);

                var price = _unlockConfig != null
                    ? _unlockConfig.GetPriceForSlotIndex(_slotIndex)
                    : 0;

                SetUnlockPrice(price.ToString());
                return;
            }

            if (lockedOverlay != null)
                lockedOverlay.SetActive(false);

            ApplySlotFrameColor(unlockedSlotColor);
            SetUnlockPriceWidgetsActive(false);
            SetUnlockPrice(string.Empty);

            var slot = model.GetSlot(_slotIndex);
            var hasItem = slot.count > 0 && !string.IsNullOrEmpty(slot.itemId);

            if (!hasItem)
            {
                ClearItemIcon();
                SetStackVisible(false);
                return;
            }

            if (!_service.ItemResolver.TryGet(slot.itemId, out var def))
            {
                ClearItemIcon();
                SetStackVisible(false);
                return;
            }

            ApplyItemIcon(def);

            var showStack = slot.count > 1;
            SetStackVisible(showStack);
            if (showStack)
                SetStackText(slot.count.ToString());
        }

        private void OnSlotClicked()
        {
            if (_service == null || _bootstrap == null)
                return;

            if (_slotIndex < _service.Model.UnlockedSlotCount)
                return;

            if (_service.TryUnlockSlot(_slotIndex))
                _bootstrap.Save();
        }

        private void ClearItemIcon()
        {
            if (itemIcon == null)
                return;

            itemIcon.sprite = null;
            itemIcon.enabled = false;
            itemIcon.gameObject.SetActive(false);
        }

        private void ApplyItemIcon(ItemDefinition def)
        {
            if (itemIcon == null)
                return;

            var sprite = def != null ? def.Icon : null;
            if (sprite == null)
            {
                ClearItemIcon();
                return;
            }

            itemIcon.gameObject.SetActive(true);
            itemIcon.sprite = sprite;
            itemIcon.enabled = true;
        }

        private void SetStackVisible(bool visible)
        {
            if (stackBadge != null)
                stackBadge.SetActive(visible);
        }

        private void SetStackText(string text)
        {
            if (stackLabel != null)
                stackLabel.text = text;
            if (stackLabelLegacy != null)
                stackLabelLegacy.text = text;
        }

        private void SetUnlockPrice(string text)
        {
            if (unlockPriceLabel != null)
                unlockPriceLabel.text = text;
            if (unlockPriceLegacy != null)
                unlockPriceLegacy.text = text;
        }

        /// <summary>Скрывает подписи цены на открытых слотах (в т.ч. если TMP не внутри overlay и оставался «0» из сцены).</summary>
        private void SetUnlockPriceWidgetsActive(bool active)
        {
            if (unlockPriceLabel != null)
                unlockPriceLabel.gameObject.SetActive(active);
            if (unlockPriceLegacy != null)
                unlockPriceLegacy.gameObject.SetActive(active);
        }

        private void ApplySlotFrameColor(Color color)
        {
            var graphic = ResolveSlotFrameGraphic();
            if (graphic == null)
                return;

            graphic.color = color;

            if (slotButton != null && slotButton.targetGraphic == graphic)
            {
                var cb = slotButton.colors;
                cb.fadeDuration = 0f;
                cb.colorMultiplier = 1f;
                cb.normalColor = color;
                cb.highlightedColor = LerpTowardsWhite(color, 0.12f);
                cb.pressedColor = LerpTowardsBlack(color, 0.15f);
                cb.selectedColor = color;
                cb.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);
                slotButton.colors = cb;
            }
        }

        private Graphic ResolveSlotFrameGraphic()
        {
            if (slotFrameImage != null)
                return slotFrameImage;

            return slotButton != null ? slotButton.targetGraphic : null;
        }

        private static Color LerpTowardsWhite(Color c, float t)
        {
            return Color.Lerp(c, Color.white, t);
        }

        private static Color LerpTowardsBlack(Color c, float t)
        {
            return Color.Lerp(c, Color.black, t);
        }
    }
}
