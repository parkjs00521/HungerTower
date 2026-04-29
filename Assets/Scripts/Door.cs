using UnityEngine;

public class Door : MonoBehaviour, IInteraction
{
    [SerializeField] private bool isOpen = false;
    [SerializeField] private string openTriggerName = "Open";
    [SerializeField] private string closeTriggerName = "Close";

    private Animator animator;
    private Collider2D doorCollider;

    void Awake()
    {
        animator = GetComponent<Animator>();
        doorCollider = GetComponent<Collider2D>();
        
        UpdateDoorState();
    }

    public void Interact()
    {
        isOpen = !isOpen; // 상태 반전
        UpdateDoorState();
    }

    private void UpdateDoorState()
    {
        if (isOpen)
        {
            animator.SetTrigger(openTriggerName);
            // 문이 열리면 통과할 수 있게 콜라이더를 끄거나 IsTrigger로 변경
            if (doorCollider != null) doorCollider.isTrigger = true; 
        }
        else
        {
            animator.SetTrigger(closeTriggerName);
            // 문이 닫히면 다시 벽이 됨
            if (doorCollider != null) doorCollider.isTrigger = false;
        }
    }

    public string GetInteractText()
    {
        return isOpen ? "문 닫기 (E)" : "문 열기 (E)";
    }
}