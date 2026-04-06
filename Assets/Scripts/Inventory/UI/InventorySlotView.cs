using System.Collections.Generic;
using Test01.Inventory.Bootstrap;
using Test01.Inventory.Data;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Test01.Inventory.UI
{
    public sealed class InventorySlotView : MonoBehaviour,
        IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
    {
        [SerializeField] private Image itemIcon;
        [SerializeField] private GameObject stackBadge;
        [SerializeField] private TextMeshProUGUI stackLabel;
        [SerializeField] private GameObject lockedOverlay;
        [SerializeField] private TextMeshProUGUI unlockPriceLabel;
        [SerializeField] private Button slotButton;
        [SerializeField] private Image slotFrameImage;
        [SerializeField] private Color unlockedSlotColor = Color.white;
        [SerializeField] private Color lockedSlotColor = new Color(0.45f, 0.45f, 0.45f, 1f);

        private int _slotIndex;
        private InventoryService _service;
        private InventoryBootstrap _bootstrap;
        private InventorySlotUnlockConfig _unlockConfig;
        private ItemDetailsPopup _detailsPopup;

        private GameObject _dragGhost;
        private RectTransform _dragGhostRect;
        private Canvas _rootCanvas;
        public int SlotIndex => _slotIndex;

        private void OnDestroy()
        {
            if (slotButton != null)
                slotButton.onClick.RemoveListener(OnSlotClicked);
            DestroyDragGhost();
        }

        public void Initialize(
            int slotIndex,
            InventoryService service,
            InventoryBootstrap bootstrap,
            InventorySlotUnlockConfig unlockConfig,
            ItemDetailsPopup detailsPopup)
        {
            _slotIndex = slotIndex;
            _service = service;
            _bootstrap = bootstrap;
            _unlockConfig = unlockConfig;
            _detailsPopup = detailsPopup;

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

            if (slotButton != null && slotButton.targetGraphic != null)
            {
                var locked = _slotIndex >= model.UnlockedSlotCount;
                slotButton.interactable = locked;
                slotButton.targetGraphic.raycastTarget = true;
            }

            if (slotFrameImage != null && slotFrameImage != slotButton?.targetGraphic)
                slotFrameImage.raycastTarget = unlocked;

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

        public void OnPointerClick(PointerEventData eventData)
        {
            if (_service == null || _detailsPopup == null)
                return;

            if (_slotIndex >= _service.Model.UnlockedSlotCount)
                return;

            var slot = _service.Model.GetSlot(_slotIndex);
            if (slot.count <= 0 || string.IsNullOrEmpty(slot.itemId))
                return;

            if (!_service.ItemResolver.TryGet(slot.itemId, out var def))
                return;

            _detailsPopup.Show(def, slot.count);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (_service == null || !IsUnlockedForInteraction())
                return;

            var slot = _service.Model.GetSlot(_slotIndex);
            if (slot.count <= 0 || string.IsNullOrEmpty(slot.itemId))
                return;

            if (!_service.ItemResolver.TryGet(slot.itemId, out var def) || def.Icon == null)
                return;

            _rootCanvas = GetComponentInParent<Canvas>()?.rootCanvas;
            if (_rootCanvas == null)
                return;

            DestroyDragGhost();
            _dragGhost = new GameObject("InventoryDragGhost");
            _dragGhostRect = _dragGhost.AddComponent<RectTransform>();
            _dragGhostRect.SetParent(_rootCanvas.transform, false);
            _dragGhostRect.SetAsLastSibling();

            var ghostImage = _dragGhost.AddComponent<Image>();
            ghostImage.sprite = def.Icon;
            ghostImage.raycastTarget = false;
            ghostImage.preserveAspect = true;

            var cg = _dragGhost.AddComponent<CanvasGroup>();
            cg.blocksRaycasts = false;
            cg.alpha = 0.9f;

            if (itemIcon != null)
            {
                var iconRt = (RectTransform)itemIcon.transform;
                _dragGhostRect.sizeDelta = iconRt.rect.size.sqrMagnitude > 1f
                    ? iconRt.rect.size
                    : new Vector2(72f, 72f);
            }
            else
                _dragGhostRect.sizeDelta = new Vector2(72f, 72f);

            UpdateGhostPosition(eventData);

            if (itemIcon != null)
                itemIcon.raycastTarget = false;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (_dragGhost == null)
                return;
            UpdateGhostPosition(eventData);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (_dragGhost == null)
            {
                DestroyDragGhost();
                return;
            }

            DestroyDragGhost();

            try
            {
                var target = FindDropTargetSlot(eventData, SlotIndex);
                if (target != null &&
                    _service.TryTransferSlots(SlotIndex, target.SlotIndex))
                    _bootstrap?.Save();
            }
            finally
            {
                Refresh();
            }
        }

        private bool IsUnlockedForInteraction()
        {
            return _service != null && _slotIndex < _service.Model.UnlockedSlotCount;
        }

       private static InventorySlotView FindDropTargetSlot(PointerEventData eventData, int dragSourceSlotIndex)
        {
            var es = EventSystem.current;
            if (es == null)
                return null;

            var results = new List<RaycastResult>();
            es.RaycastAll(eventData, results);
            foreach (var r in results)
            {
                var slot = r.gameObject.GetComponentInParent<InventorySlotView>();
                if (slot != null && slot.SlotIndex != dragSourceSlotIndex)
                    return slot;
            }

            return null;
        }

        private void UpdateGhostPosition(PointerEventData eventData)
        {
            if (_dragGhostRect == null || _rootCanvas == null)
                return;

            var canvasRect = _rootCanvas.transform as RectTransform;
            if (canvasRect == null)
                return;

            var cam = _rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : _rootCanvas.worldCamera;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    canvasRect,
                    eventData.position,
                    cam,
                    out var local))
                _dragGhostRect.localPosition = local;
        }

        private void DestroyDragGhost()
        {
            if (_dragGhost != null)
            {
                Destroy(_dragGhost);
                _dragGhost = null;
                _dragGhostRect = null;
            }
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
            itemIcon.raycastTarget = false;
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
            itemIcon.raycastTarget = true;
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
        }

        private void SetUnlockPrice(string text)
        {
            if (unlockPriceLabel != null)
                unlockPriceLabel.text = text;
        }

        private void SetUnlockPriceWidgetsActive(bool active)
        {
            if (unlockPriceLabel != null)
                unlockPriceLabel.gameObject.SetActive(active);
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
