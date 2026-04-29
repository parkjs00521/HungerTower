using UnityEngine;
using TMPro;
using System.Collections;

public class ItemNotification : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI itemText;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float displayTime = 2f;
    [SerializeField] private float fadeDuration = 0.5f;

    public void SetText(string itemName)
    {
        itemText.text = $"{itemName} 획득!";
        StartCoroutine(NotificationRoutine());
    }

    private IEnumerator NotificationRoutine()
    {
        // 2초 대기
        yield return new WaitForSeconds(displayTime);

        // Fade Out
        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1, 0, timer / fadeDuration);
            yield return null;
        }

        // 파괴
        Destroy(gameObject);
    }
}