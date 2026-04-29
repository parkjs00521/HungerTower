using UnityEngine;
using System.Collections;

public class UltimateSkill : MonoBehaviour
{
    [Header("Skill Settings")]
    [SerializeField] private float skillRadius = 5f;      // 원형 히트박스 반지름
    [SerializeField] private int damage = 50;             // 궁극기 데미지
    [SerializeField] private float knockbackForce = 15f;  // 넉백 힘
    [SerializeField] private float cooldown = 10f;        // 쿨타임
    [SerializeField] private LayerMask enemyLayer;        // 적 레이어

    [Header("Visual Effects")]
    [SerializeField] private GameObject vfxPrefab;        // 궁극기 이펙트 프리팹

    [Header("Audio Settings")]
    [SerializeField] private AudioClip ultimateSound;

    private Player player;

    private float currentCooldown = 0f;
    private bool isReady = true;

    void Awake() => player = GetComponent<Player>();
    void Update()
    {
        // 쿨타임 계산
        if (!isReady)
        {
            currentCooldown -= Time.deltaTime;
            if (currentCooldown <= 0)
            {
                isReady = true;
                Debug.Log("궁극기 준비 완료!");
            }
        }

        // Q 키 입력 및 조작 가능 상태 확인
        PlayerController pc = GetComponent<PlayerController>();
        if (Input.GetKeyDown(KeyCode.Q) && isReady && (pc == null || pc.canControl))
        {
            UseUltimate();
        }
    }

    private void UseUltimate()
    {
        isReady = false;
        currentCooldown = cooldown;
        player.PlaySound(ultimateSound);
        Debug.Log("궁극기 사용!");

        // 1. 이펙트 생성
        if (vfxPrefab != null)
        {
            Instantiate(vfxPrefab, transform.position, Quaternion.identity);
        }

        // 2. 원형 범위 내의 모든 적 탐색
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(transform.position, skillRadius, enemyLayer);

        foreach (Collider2D enemyCollider in hitEnemies)
        {
            // 1. 데미지 (인터페이스 방식)
            IDamageable damageable = enemyCollider.GetComponent<IDamageable>();
            if (damageable != null) damageable.TakeDamage(damage);

            // 2. 넉백 (클래스 직접 참조 방식)
            Enemy enemyScript = enemyCollider.GetComponent<Enemy>();
            if (enemyScript != null)
            {
                Vector2 dir = (enemyCollider.transform.position - transform.position).normalized;
                enemyScript.ApplyKnockback(dir * knockbackForce); 
            }
        }
    }

    // 에디터에서 범위를 시각적으로 확인하기 위함
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, skillRadius);
    }
    public float GetCooldownPercentage()
    {
        if (isReady) return 0f; // 준비되면 0 (어두운 이미지가 안 보임)
        return currentCooldown / cooldown; // 남은 비율 반환 (1 -> 0으로 줄어듦)
    }
}