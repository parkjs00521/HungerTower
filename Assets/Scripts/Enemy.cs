using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour, IDamageable
{
    public enum State { Idle, Chase, Attack }

    [Header("Stats")]
    [SerializeField] private int maxHealth = 50;
    [SerializeField] private int currentHealth;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private int damage = 10;
    [SerializeField] private float attackDelay = 1.5f;

    [Header("Detection Settings")]
    [SerializeField] private float detectionRange = 5f; // 추적 시작 거리
    [SerializeField] private float attackRange = 1.2f;    // 공격 가능 거리

    [Header("Respawn Settings")]
    [SerializeField] private float respawnTime = 5f; // 리스폰 대기 시간
    private Vector2 startPosition; // 처음 생성된 위치 저장

    [Header("Drop Settings")]
    [SerializeField] private GameObject itemPrefab;
    [SerializeField] private ItemData dropItemData;
    [Range(0, 100)]
    [SerializeField] private float dropChance = 50f;


    private State currentState = State.Idle;
    private Transform target; // 플레이어의 위치
    private Rigidbody2D rb;
    private Animator animator;
    private float nextAttackTime;
    private bool isDead = false;
    private bool isMoving = false;
    private bool isKnockback = false;

    private SpriteRenderer[] childRenderers;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        childRenderers = GetComponentsInChildren<SpriteRenderer>();
        currentHealth = maxHealth;
        
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        startPosition = transform.position;

        ResetEnemy(); // 초기화
    }

    void Start()
    {
        // 씬에서 플레이어를 찾아 타겟으로 설정
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) target = player.transform;
    }

    void Update()
    {
        if (isDead || target == null || isKnockback) return;

        float distance = Vector2.Distance(transform.position, target.position);

        // 거리 기반 상태 전환 로직
        if (distance <= attackRange)
        {
            currentState = State.Attack;
        }
        else if (distance <= detectionRange)
        {
            currentState = State.Chase;
        }
        else
        {
            currentState = State.Idle;
        }

        HandleState();
    }

    private void ResetEnemy()
    {
        currentHealth = maxHealth;
        isDead = false;
        currentState = State.Idle;
        
        GetComponent<Collider2D>().enabled = true;
        
        if (rb != null) rb.linearVelocity = Vector2.zero;
    }

    private void HandleState()
    {
        if (isKnockback) return;
        switch (currentState)
        {
            case State.Idle:
                rb.linearVelocity = Vector2.zero;
                animator.SetBool("IsMoving", false);
                break;

            case State.Chase:
                MoveTowardsTarget();
                break;

            case State.Attack:
                rb.linearVelocity = Vector2.zero; // 공격 시 멈춤
                TryAttack();
                break;
        }
    }

    private void MoveTowardsTarget()
    {
        Vector2 direction = (target.position - transform.position).normalized;
        rb.linearVelocity = direction * moveSpeed;

        // 스프라이트 방향 전환 (왼쪽/오른쪽)
        if (direction.x != 0)
            transform.localScale = new Vector3(direction.x > 0 ? 1 : -1, 1, 1);
        animator.SetBool("IsMoving", true);
    }

    private void TryAttack()
    {
        if (Time.time >= nextAttackTime)
        {
            animator.SetTrigger("Attack");
            animator.SetBool("IsMoving", false);
            
            // 플레이어에게 데미지 입히기
            IDamageable playerDamageable = target.GetComponent<IDamageable>();
            if (playerDamageable != null)
            {
                playerDamageable.TakeDamage(damage);
            }

            nextAttackTime = Time.time + attackDelay;
        }
    }

    // IDamageable 인터페이스 구현
    public void TakeDamage(int damage)
    {
        if (isDead) return;
        currentHealth -= damage;
        animator.SetTrigger("Hit"); // 피격 애니메이션 트리거
        
        Debug.Log($"{gameObject.name} 피격! 남은 체력: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }
    private void Die()
    {
        if (isDead) return;

        isDead = true;
        rb.linearVelocity = Vector2.zero;
        animator.SetTrigger("Die");
        
        GetComponent<Collider2D>().enabled = false;
        
        Debug.Log($"{gameObject.name} 사망");

        DropItem();

        StartCoroutine(RespawnRoutine());
    }

    private void DropItem()
    {
        if (itemPrefab == null || dropItemData == null) return;

        float random = Random.Range(0f,100f);
        if( random <= dropChance)
        {
            // 아이템 생성
            GameObject droppedObj = Instantiate(itemPrefab, transform.position, Quaternion.identity);

            DroppedItem itemScript = droppedObj.GetComponent<DroppedItem>();
            if (itemScript != null)
            {
                itemScript.itemData = dropItemData;

                Rigidbody2D itemRb = droppedObj.GetComponent<Rigidbody2D>();
                if(itemRb != null)
                {
                    Vector2 bounceDir = new Vector2(Random.Range(-1f, 1f),Random.Range(-1f,1f)).normalized;
                    itemRb.AddForce(bounceDir * 2f, ForceMode2D.Impulse);
                }
            }
        }
    }

    private IEnumerator RespawnRoutine()
    {
        yield return new WaitForSeconds(1.2f);

        ToggleEnemyVisuals(false);

        Debug.Log("리스폰대기");
        yield return new WaitForSeconds(respawnTime);
        Debug.Log("리스폰시작");

        transform.position = startPosition;
        ResetEnemy();

        ToggleEnemyVisuals(true);
    }

    private void ToggleEnemyVisuals(bool state)
    {
        foreach (SpriteRenderer sr in childRenderers)
        {
            if(sr != null) sr.enabled = state;
        }
        if(GetComponent<Collider2D>() != null)
        {
            GetComponent<Collider2D>().enabled = state;
        }

        if (rb != null)
        {
            rb.simulated = state;
        }
    }
    public void ApplyKnockback(Vector2 force)
    {
        if (isDead) return;

        StopCoroutine("KnockbackRoutine");
        StartCoroutine(KnockbackRoutine(force));
    }

    private IEnumerator KnockbackRoutine(Vector2 force)
    {
        isKnockback = true;
        
        // 1. 즉각적인 힘 가하기
        rb.linearVelocity = Vector2.zero; // 기존 속도 초기화
        rb.AddForce(force, ForceMode2D.Impulse);

        // 2. 넉백 지속 시간 (0.2~0.3초 정도가 적당합니다)
        yield return new WaitForSeconds(0.2f);

        // 3. 서서히 멈추게 하고 싶다면 (선택 사항)
        // rb.linearVelocity *= 0.5f; 

        isKnockback = false;
    }

    // 에디터에서 범위를 확인하기 위한 시각화
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}