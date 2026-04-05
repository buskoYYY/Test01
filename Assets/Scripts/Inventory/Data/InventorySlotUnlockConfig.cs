using UnityEngine;

namespace Test01.Inventory.Data
{
    [CreateAssetMenu(fileName = "SlotUnlockConfig", menuName = "Test01/Inventory/Slot Unlock Config")]
    public class InventorySlotUnlockConfig : ScriptableObject
    {
        public const int FirstPaidSlotIndex = 15;
        public const int PaidSlotCount = 35;

        [Tooltip("Prices for slots 16–50 in order (35 values). Index 0 = slot 16 (0-based index 15).")]
        [SerializeField] private int[] unlockPrices = new int[PaidSlotCount];

        public int GetPriceForSlotIndex(int slotIndex)
        {
            if (slotIndex < FirstPaidSlotIndex || slotIndex >= Test01.Inventory.InventoryConstants.TotalSlots)
                return 0;

            var i = slotIndex - FirstPaidSlotIndex;
            if (unlockPrices == null || i < 0 || i >= unlockPrices.Length)
                return 0;

            return unlockPrices[i];
        }

        public int[] UnlockPrices => unlockPrices;

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (unlockPrices == null || unlockPrices.Length != PaidSlotCount)
                System.Array.Resize(ref unlockPrices, PaidSlotCount);

            for (var i = 0; i < unlockPrices.Length; i++)
            {
                if (unlockPrices[i] < 0)
                    unlockPrices[i] = 0;
            }
        }
#endif
    }
}
