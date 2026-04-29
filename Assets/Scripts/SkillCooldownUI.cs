using UnityEngine;
using UnityEngine.UI;
using TMPro; // 텍스트도 표시하고 싶다면 추가

public class SkillCooldownUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image cooldownFillImage; // CooldownImage 드래그 앤 드롭
    [SerializeField] private TextMeshProUGUI cooldownText; // (선택) 숫자를 표시할 텍스트
    [SerializeField] private UltimateSkill ultimateSkill; // 플레이어의 UltimateSkill 스크립트

    void Update()
    {
        if (ultimateSkill == null)
        {
            // 플레이어를 태그로 찾아 스크립트 참조 (씬 이동 대비)
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) ultimateSkill = player.GetComponent<UltimateSkill>();
            return;
        }

        // 1. 이미지 Fill Amount 조절 (1에서 0으로)
        float progress = ultimateSkill.GetCooldownPercentage();
        cooldownFillImage.fillAmount = progress;

        // 2. 숫자 텍스트 표시 (선택 사항)
        if (cooldownText != null)
        {
            if (progress > 0)
            {
                // 실시간 남은 초 계산 (예: 9.5, 8.4...)
                // 만약 currentCooldown을 직접 가져오기 어렵다면 
                // UltimateSkill에 남은 시간을 반환하는 함수를 하나 더 만드셔도 됩니다.
                cooldownText.gameObject.SetActive(true);
                cooldownText.text = Mathf.Ceil(progress * 10f).ToString(); // 예시: 비율로 대략적 표시
            }
            else
            {
                cooldownText.gameObject.SetActive(false);
            }
        }
    }
}