using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    [Header("Interaction Settings")]
    public float interactRange = 1.5f;
    public LayerMask interactLayer;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Animator animator;

    private bool canMove = true;
    public bool canControl = true;

    public Vector2 lastDir { get; private set; } = Vector2.down;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }
    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        GameObject spawnPoint = GameObject.FindGameObjectWithTag("SpawnPoint");

        if (spawnPoint != null)
        {
            rb.position = spawnPoint.transform.position;
            transform.position = spawnPoint.transform.position;
        }
    }

    void Update()
    {
        CheckInteraction();
        if (!canControl)
        {
            // 이동 애니메이션 등을 멈추기 위해 속도 초기화
            rb.linearVelocity = Vector2.zero;
            animator.SetBool("isMoving", false);
            return;
        }
        HandleInput();
        UpdateAnimation();
    }

    void FixedUpdate()
    {
        if (canMove) {
            HandleMove();
        } else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
    
    private void HandleMove()
    {
        if (moveInput.sqrMagnitude > 0.01f)
        {
            rb.linearVelocity = moveInput.normalized * moveSpeed;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
    private void HandleInput()
    {
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");
        if (Mathf.Abs(moveInput.x) >= Mathf.Abs(moveInput.y))
        {
            moveInput.y = 0f;
        }
        else
        {
            moveInput.x = 0f;
        }

        if (moveInput.sqrMagnitude > 0.01f)
        {
            lastDir = moveInput.normalized;
        }
    }
    private void UpdateAnimation()
    {
        animator.SetFloat("MoveX", lastDir.x);
        animator.SetFloat("MoveY", lastDir.y);
        animator.SetBool("isMoving", moveInput.sqrMagnitude > 0.01f);
    }

    private void CheckInteraction()
    {
        Collider2D hit = Physics2D.OverlapCircle(transform.position, interactRange, interactLayer);

        if (hit != null)
        {
            IInteraction interactable = hit.GetComponent<IInteraction>();
            if (interactable != null)
            {
                UpdateInteractionUI(interactable);

                if (Input.GetKeyDown(KeyCode.E))
                {
                    interactable.Interact();
                }
                return;
            }
        }
        UpdateInteractionUI(null);
    }
    private void UpdateInteractionUI(IInteraction interactable)
    {
        if(PlayerUIManager.Instance == null) return;
        if (interactable != null)
            PlayerUIManager.Instance.ShowInteractUI(interactable.GetInteractText());
        else
            PlayerUIManager.Instance.HideInteractUI();
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactRange);
    }

    public void SetCanMove(bool state)
    {
        canMove = state;
        if (!canMove)
        {
            rb.linearVelocity = Vector2.zero; // 멈춤
        }
    }
}