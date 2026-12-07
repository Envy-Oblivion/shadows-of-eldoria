using UnityEngine;

public enum ItemRarity { Common, Uncommon, Rare, Epic, Legendary, Mythic }
public enum ItemCategory { Material, Consumable, Weapon, Armor, Quest }

[CreateAssetMenu(fileName = "NewItem", menuName = "Eldoria/Item Definition")]
public class ItemDefinition : ScriptableObject
{
    public string itemId = "new_item";
    public string displayName = "New Item";
    [TextArea] public string description;
    public Sprite icon;
    public ItemCategory category;
    public ItemRarity rarity;
    [Min(1)] public int maxStack = 99;
    public int attackBonus;
    public int defenseBonus;
    public int healthBonus;
    public int sellValue;
}