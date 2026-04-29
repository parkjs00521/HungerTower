using UnityEngine;

[CreateAssetMenu(fileName = "ItemData", menuName = "Scriptable Objects/ItemData")]
public class ItemData : ScriptableObject
{
    public ItemType itemType;
    public float value;
    public ItemRank itemRank;
    public string itemName;
    public Sprite icon;
    public int maxStack = 99;
    [TextArea] public string description;
}

public enum ItemType
{
    Materials, Food
}
public enum ItemRank
{
    Common, UnCommon, Rare, Epic, Legendary
}