using UnityEngine;

namespace Test01.Inventory.Data
{
    public abstract class ItemDefinition : ScriptableObject
    {
        [SerializeField] protected string id;
        [SerializeField] protected string displayName;
        [SerializeField] protected Sprite icon;
        [SerializeField] protected ItemType itemType;
        [SerializeField] protected float weight = 1f;
        [SerializeField] protected int maxStack = 1;

        public string Id => id;
        public string DisplayName => displayName;
        public Sprite Icon => icon;
        public ItemType ItemType => itemType;
        public float Weight => weight;
        public int MaxStack => maxStack;

#if UNITY_EDITOR
        protected virtual void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(id))
                Debug.LogWarning($"{name}: Item id is empty.", this);
            if (maxStack < 1)
                maxStack = 1;
            if (weight < 0f)
                weight = 0f;
        }
#endif
    }
}
