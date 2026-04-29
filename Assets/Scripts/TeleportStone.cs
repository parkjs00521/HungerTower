using UnityEngine;
using UnityEngine.SceneManagement; // 씬 전환을 위해 필수

public class TeleportStone : MonoBehaviour, IInteraction
{
    [Header("Teleport Settings")]
    [SerializeField] private string targetSceneName; // 이동할 씬 이름 (정확히 일치해야 함)

    public void Interact()
    {
        if (!string.IsNullOrEmpty(targetSceneName))
        {
            Debug.Log($"{targetSceneName} 씬으로 이동합니다...");
            SceneManager.LoadScene(targetSceneName);
        }
        else
        {
            Debug.LogWarning("이동할 씬 이름이 설정되지 않았습니다!");
        }
    }

    public string GetInteractText()
    {
        return $"{targetSceneName}(으)로 이동 (E)";
    }
}