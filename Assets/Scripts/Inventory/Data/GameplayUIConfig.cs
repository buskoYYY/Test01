using UnityEngine;

namespace Test01.Inventory.Data
{
    [CreateAssetMenu(fileName = "GameplayUIConfig", menuName = "Test01/Inventory/Gameplay UI Config")]
    public class GameplayUIConfig : ScriptableObject
    {
        [SerializeField] private int addCoinsMin = 9;
        [SerializeField] private int addCoinsMax = 99;
        [SerializeField] private int addAmmoMin = 10;
        [SerializeField] private int addAmmoMax = 30;

        public int AddCoinsMin => addCoinsMin;
        public int AddCoinsMax => addCoinsMax;
        public int AddAmmoMin => addAmmoMin;
        public int AddAmmoMax => addAmmoMax;

#if UNITY_EDITOR
        private void OnValidate()
        {
            addCoinsMin = Mathf.Max(1, addCoinsMin);
            addCoinsMax = Mathf.Max(addCoinsMin, addCoinsMax);
            addAmmoMin = Mathf.Max(1, addAmmoMin);
            addAmmoMax = Mathf.Max(addAmmoMin, addAmmoMax);
        }
#endif
    }
}
