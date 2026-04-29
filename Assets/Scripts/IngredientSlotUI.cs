using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class IngredientSlotUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI countText;

    public void SetIngredient(ItemData item, int requiredAmount, int ownedAmount)
    {
        iconImage.sprite = item.icon;
        
        // 보유량이 부족하면 빨간색, 충분하면 흰색
        string colorTag = (ownedAmount >= requiredAmount) ? "<color=white>" : "<color=red>";
        countText.text = $"{colorTag}{ownedAmount}</color> / {requiredAmount}";
    }
}