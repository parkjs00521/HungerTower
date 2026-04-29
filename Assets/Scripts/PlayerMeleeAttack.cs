using System.Collections;
using UnityEngine;

public class PlayerMeleeAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    public float attackDelay = 0.3f;
    public int damage = 1;
    public float hitboxActiveTime = 0.1f;

    [Header("Hitbox Settings")]
    public Vector2 hitboxSize = Vector2.one;
    public float hitboxOffset = 0.5f;

    [Header("References")]
    [SerializeField] private LayerMask enemyLayer;
    [Header("AudioSource")]
    [SerializeField] private AudioClip attackSound;

    private PlayerController playerController;
    private Player player;

    private float nextAttackTime;
    private Vector2 lastDir = Vector2.right;
    private bool isAttacking;
    public bool canAttack = true;

    void Awake() {
        playerController = GetComponent<PlayerController>();
        player = GetComponent<Player>();
    }

    void Update()
    {
        if (!canAttack) return;
        if (Input.GetButtonDown("Fire1") && Time.time >= nextAttackTime && !isAttacking)
        {
            StartCoroutine(PerformAttack());
        }
    }
    IEnumerator PerformAttack()
    {
        isAttacking = true;
        nextAttackTime = Time.time + attackDelay;
        playerController.SetCanMove(false);

        GetComponent<Animator>().SetTrigger("Attack");
        player.PlaySound(attackSound);

        Vector2 attackDir = playerController.lastDir;

        // 히트박스 위치 및 각도 계산
        Vector2 pos = (Vector2)transform.position + attackDir * hitboxOffset;
        float angle = Mathf.Atan2(attackDir.y, attackDir.x) * Mathf.Rad2Deg;

        // 타격 판정 (OverlapBox 사용)
        Collider2D[] hitEnemies = Physics2D.OverlapBoxAll(pos, hitboxSize, angle, enemyLayer);
        foreach (var enemy in hitEnemies)
        {
           IDamageable damageable = enemy.GetComponent<IDamageable>();

            if (damageable != null)
            {
                damageable.TakeDamage(damage);
                Debug.Log($"{enemy.name}에게 {damage} 데미지를 입혔습니다.");
            }
        }

        yield return new WaitForSeconds(hitboxActiveTime);

        isAttacking = false;
        playerController.SetCanMove(true);
    }

    private void OnDrawGizmos()
    {
        Vector2 gizmoDir = Vector2.right;
        
        if (Application.isPlaying && playerController != null) {
            gizmoDir = playerController.lastDir;
        }

        Gizmos.color = isAttacking ? Color.red : Color.gray;
        
        Vector2 pos = (Vector2)transform.position + gizmoDir * hitboxOffset;
        float angle = Mathf.Atan2(gizmoDir.y, gizmoDir.x) * Mathf.Rad2Deg;

        DrawRotatedBox(pos, hitboxSize, angle);
    }

    private void DrawRotatedBox(Vector2 center, Vector2 size, float angle)
    {
        Matrix4x4 oldMatrix = Gizmos.matrix;
        Gizmos.matrix = Matrix4x4.TRS(center, Quaternion.Euler(0, 0, angle), Vector3.one);
        Gizmos.DrawWireCube(Vector3.zero, size);
        Gizmos.matrix = oldMatrix;
    }
}