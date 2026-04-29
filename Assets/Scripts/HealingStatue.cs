using UnityEngine;

public class HealingStatue : MonoBehaviour, IInteraction
{
    [Header("Teleport Settings")]
    [SerializeField] private int healAmount;
    public void Interact()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            Player player = playerObj.GetComponent<Player>();

            if (player != null)
            {
                Debug.Log($"플레이어 체력을 {healAmount}만큼 회복합니다.");
                player.Heal(healAmount);
            }
        }
    }

    public string GetInteractText()
    {
        return $"체력 회복 (E)";
    }
}