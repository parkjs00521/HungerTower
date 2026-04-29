using UnityEngine;
using UnityEngine.UI;
using TMPro; // TextMeshPro 사용 시 필수

public class PlayerUIManager : MonoBehaviour
{
    public static PlayerUIManager Instance { get; private set; }

    [Header("Target Player")]
    [SerializeField] private Player player;

    [Header("UI Elements")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Slider satietySlider;
    [SerializeField] private TextMeshProUGUI attackText;
    [Header("Interaction UI")]
    [SerializeField] private GameObject interactGroup; // UI 패널 또는 부모 오브젝트
    [SerializeField] private TextMeshProUGUI interactText;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnEnable()
    {
        if (player != null)
        {
            player.OnHealthChanged += UpdateHealthUI;
            player.OnSatietyChanged += UpdateSatietyUI;
            player.OnAttackDamageChanged += UpdateAttackUI;
        }
    }

    void OnDisable()
    {
        // 메모리 누수 방지를 위해 구독을 해제합니다.
        if (player != null)
        {
            player.OnHealthChanged -= UpdateHealthUI;
            player.OnSatietyChanged -= UpdateSatietyUI;
            player.OnAttackDamageChanged -= UpdateAttackUI;
        }
    }
    public void ShowInteractUI(string message)
    {
        if (interactGroup == null) return;
        
        interactGroup.SetActive(true);
        interactText.text = message;
    }

    public void HideInteractUI()
    {
        if (interactGroup == null) return;
        
        interactGroup.SetActive(false);
    }
    // 체력 UI 갱신 (0~1 사이의 비율로 표현)
    private void UpdateHealthUI(int current, int max)
    {
        if (healthSlider != null)
            healthSlider.value = (float)current / max;
    }

    // 배고픔 UI 갱신
    private void UpdateSatietyUI(float current, float max)
    {
        if (satietySlider != null)
            satietySlider.value = current / max;
    }

    // 공격력 텍스트 갱신
    private void UpdateAttackUI(int attack)
    {
        if (attackText != null)
            attackText.text = attack.ToString();
    }
}