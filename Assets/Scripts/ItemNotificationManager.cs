using UnityEngine;
using System.Collections.Generic;

public class ItemNotificationManager : MonoBehaviour
{
    public static ItemNotificationManager Instance;

    [SerializeField] private GameObject notificationPrefab; // 메시지 프리팹
    [SerializeField] private Transform container;           // Vertical Layout Group이 있는 오브젝트

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // 최상위 부모(Canvas)를 씬 이동 시에도 파괴되지 않게 설정
            DontDestroyOnLoad(transform.root.gameObject); 
        }
        else
        {
            // 씬 이동 후 새로운 씬에 또 매니저가 있다면 중복이므로 파괴
            Destroy(gameObject);
            return;
        }
    }

    public void ShowNotification(string itemName)
    {
        // 메시지 생성
        GameObject obj = Instantiate(notificationPrefab, container);
        
        // FIFO 정렬: 하이어라키의 맨 아래로 보냄 (Vertical Layout Group이 아래에서부터 채워줌)
        obj.transform.SetAsLastSibling();

        // 텍스트 설정 및 시작
        ItemNotification notify = obj.GetComponent<ItemNotification>();
        if (notify != null)
        {
            notify.SetText(itemName);
        }
    }
}