using Gpm.Ui;
using UnityEngine;

public class MessagePanel : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private InfiniteScroll chatScroll; // 오직 GPM 스크롤뷰 컴포넌트 하나만 받습니다.

    //[Header("Chat Prefabs")]
    //[SerializeField] private GameObject myChatPrefab;      // 내가 보낸 메시지 프리팹 (우측 정렬 등)
    //[SerializeField] private GameObject otherChatPrefab;   // 남이 보낸 메시지 프리팹 (좌측 정렬 등)
    //[SerializeField] private GameObject systemChatPrefab;  // 시스템 메시지 프리팹 (중앙 정렬 등)

    //[Header("UI References")]
    //[SerializeField] private Transform chatContent;        // Scroll View 안의 Content (프리팹이 생성될 부모)
    //[SerializeField] private ScrollRect scrollRect;        // 스크롤 바를 맨 아래로 내리기 위한 참조

    //private Coroutine _scrollCoroutine;

    private void OnEnable()
    {
        ChatManager.OnNewMessage += HandleNewMessage;
    }

    private void OnDisable()
    {
        ChatManager.OnNewMessage -= HandleNewMessage;
    }

    // 새로운 메시지가 도착했을 때 실행되는 함수
    private void HandleNewMessage(ChatMessage chatMessage)
    {
        ChatData chatData = new ChatData
        {
            OriginMessage = chatMessage,
        };

        chatScroll.InsertData(chatData);
        chatScroll.MoveToLastData();
    }
}