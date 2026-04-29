using UnityEngine;
using System;
using System.Collections;

public class Player : MonoBehaviour, IDamageable
{
    [Header("Player Stats")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int currentHealth;
    [SerializeField] private int attackDamage = 10;
    
    [Header("Satiety Settings")]
    [SerializeField] private float maxSatiety = 100f;
    [SerializeField] private float currentSatiety;
    [SerializeField] private float satietyTickInterval = 10f; // 배고픔 체크 간격 (초)
    [Range(0f, 1f)]
    [SerializeField] private float decreaseProbability = 0.5f; // 감소 확률 (70%)
    [SerializeField] private float decreaseAmount = 5f;       // 감소량

    [Header("Audio Settings")]
    [SerializeField] private AudioSource audioSource; // 플레이어에 붙은 AudioSource

    public event Action<int, int> OnHealthChanged;
    public event Action<float, float> OnSatietyChanged;
    public event Action<int> OnAttackDamageChanged;
    public event Action OnPlayerDeath;
    private bool isDead = false;

    void Awake()
    {
        currentHealth = maxHealth;
        currentSatiety = maxSatiety;
        var objs = GameObject.FindGameObjectsWithTag("Player");
        if (objs.Length > 1)
        {
            Destroy(this.gameObject);
            return;
        }

        DontDestroyOnLoad(this.gameObject);
    }

    void Start()
    {
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        OnSatietyChanged?.Invoke(currentSatiety, maxSatiety);
        OnAttackDamageChanged?.Invoke(attackDamage);

        StartCoroutine(SatietyRoutine());
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        
        Debug.Log($"플레이어 피격! 남은 체력: {currentHealth}");
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }
    // Player.cs 내부
    public void ResetStatus()
    {
        isDead = false;

        currentHealth = maxHealth;
        currentSatiety = maxSatiety;

        // 물리 및 조작 복구
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.simulated = true;

        PlayerController pc = GetComponent<PlayerController>();
        if (pc != null) pc.canControl = true;

        // 공격 가능 여부도 복구 (PlayerMeleeAttack이 있다면)
        PlayerMeleeAttack pa = GetComponent<PlayerMeleeAttack>();
        if (pa != null) pa.canAttack = true;

        // UI 이벤트 갱신
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        OnSatietyChanged?.Invoke(currentSatiety, maxSatiety);
        Debug.Log("리셋");
    }
    private void Die()
    {
        if (isDead) return;
        isDead = true;

        OnPlayerDeath?.Invoke();

        if (GameOverUI.Instance != null)
        {
            GameOverUI.Instance.ShowGameOver();
        }
        
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false; 
        }
        GetComponent<Animator>().SetTrigger("Die");
    }

    private IEnumerator SatietyRoutine()
    {
        while (currentHealth > 0)
        {
            yield return new WaitForSeconds(satietyTickInterval);

            if (UnityEngine.Random.value <= decreaseProbability)
            {
                ConsumeSatiety(decreaseAmount);
            }
        }
    }

    public void ConsumeSatiety(float amount)
    {
        currentSatiety -= amount;
        currentSatiety = Mathf.Clamp(currentSatiety, 0, maxSatiety);
        
        OnSatietyChanged?.Invoke(currentSatiety, maxSatiety);

        if (currentSatiety <= 0)
        {
            // 배고픔이 0일 때 체력 감소 등의 추가 로직을 넣을 수 있습니다.
            Debug.Log("배고픔 수치가 0입니다!");
        }
    }

    // 소리를 재생하는 공용 함수
    public void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            // PlayOneShot은 이전 소리가 끝나지 않아도 겹쳐서 재생해줍니다.
            audioSource.PlayOneShot(clip);
        }
    }
    public void Heal(int amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void Eat(float amount)
    {
        currentSatiety += amount;
        currentSatiety = Mathf.Clamp(currentSatiety, 0, maxSatiety);
        OnSatietyChanged?.Invoke(currentSatiety, maxSatiety);
    }
}