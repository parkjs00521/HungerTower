using UnityEngine;

public class ExitGame : MonoBehaviour, IInteraction
{
    [SerializeField] private string interactMessage = "게임을 종료하시겠습니까? (E)";

    public void Interact()
    {
        Debug.Log("게임 종료 시도 중...");

        // 1. 실제 빌드된 게임 종료
        #if UNITY_EDITOR
            // 유니티 에디터에서 플레이 모드를 중지
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            // 실제 빌드된 프로그램 종료
            Application.Quit();
        #endif
    }

    public string GetInteractText()
    {
        return interactMessage;
    }
}