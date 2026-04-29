using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    public static GameOverUI Instance;

    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button exitButton;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(transform.root.gameObject); 
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        if (gameOverPanel != null) gameOverPanel.SetActive(false); // 시작 시 비활성화

        // 버튼 리스너 연결
        retryButton.onClick.AddListener(Retry);
        exitButton.onClick.AddListener(ExitGame);
    }

    public void ShowGameOver()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(true);

        // 플레이어 조작 차단 및 UI 접근 막기
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player != null)
        {
            player.canControl = false;
            // 공격도 막기
            PlayerMeleeAttack playerAttack = player.GetComponent<PlayerMeleeAttack>();
            if (playerAttack != null) playerAttack.canAttack = false;
        }

        // 마우스 커서 활성화
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        // 다른 모든 UI 닫기 (인벤토리, 제작창 등)
        if (InventoryUI.Instance != null && InventoryUI.Instance.IsOpen)
            InventoryUI.Instance.ToggleInventory();
            
        if (CraftingUI.Instance != null && CraftingUI.Instance.IsActive)
            CraftingUI.Instance.CloseUI();
    }

    public void Retry()
    {
        // 1. 플레이어 데이터 초기화
        Player player = FindFirstObjectByType<Player>();
        if (player != null) {
            player.ResetStatus();
        }

        // 2. 게임오버 패널 끄기
        gameOverPanel.SetActive(false);

        // 3. 현재 씬 다시 로드
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        
    }

    public void ExitGame()
    {
        Debug.Log("Game Exit");
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}