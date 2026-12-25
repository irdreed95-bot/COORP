using UnityEngine;

namespace CorruptState.Inventory
{
    [CreateAssetMenu(menuName = "CORRUPT STATE/Inventory Item", fileName = "Item_")]
    public sealed class InventoryItemDefinition : ScriptableObject
    {
        [SerializeField] private string itemId;
        [SerializeField] private string displayName;
        [SerializeField, Min(0)] private int maxStack = 20;
        [SerializeField, Min(0)] private float weight;
        [SerializeField, Min(0)] private float foodRestore;
        [SerializeField, Min(0)] private float waterRestore;

        public string ItemId => itemId;
        public string DisplayName => displayName;
        public int MaxStack => Mathf.Max(1, maxStack);
        public float Weight => weight;
        public float FoodRestore => foodRestore;
        public float WaterRestore => waterRestore;
    }
}