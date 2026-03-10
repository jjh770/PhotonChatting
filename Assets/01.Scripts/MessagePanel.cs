using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MessagePanel : MonoBehaviour
{
    [Header("Chat Prefabs")]
    [SerializeField] private GameObject myChatPrefab;      // 내가 보낸 메시지 프리팹 (우측 정렬 등)
    [SerializeField] private GameObject otherChatPrefab;   // 남이 보낸 메시지 프리팹 (좌측 정렬 등)
    [SerializeField] private GameObject systemChatPrefab;  // 시스템 메시지 프리팹 (중앙 정렬 등)

    [Header("UI References")]
    [SerializeField] private Transform chatContent;        // Scroll View 안의 Content (프리팹이 생성될 부모)
    [SerializeField] private ScrollRect scrollRect;        // 스크롤 바를 맨 아래로 내리기 위한 참조

    private Coroutine _scrollCoroutine;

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
        GameObject prefabToSpawn = null;

        // 메시지 타입에 따라 생성할 프리팹 결정 (ChatMessage 구조체 형태에 따라 조건문은 수정 필요)
        if (chatMessage.Type == ChatType.Mine)
        {
            prefabToSpawn = myChatPrefab;
        }
        else if (chatMessage.Type == ChatType.System)
        {
            prefabToSpawn = systemChatPrefab;
        }
        else
        {
            prefabToSpawn = otherChatPrefab;
        }

        // 1. 프리팹 생성
        GameObject newChatBubble = Instantiate(prefabToSpawn, chatContent);

        // 2. 프리팹에 붙어있는 ChatMessageUI 컴포넌트 가져오기
        MessageBox messageBox = newChatBubble.GetComponent<MessageBox>();

        if (messageBox != null)
        {
            // 현재 시간 포맷팅 (예: "오후 04:08")
            string timeString = System.DateTime.Now.ToString("tt hh:mm");

            // 3. 각각의 텍스트 필드에 정확하게 값 전달
            messageBox.SetMessage(chatMessage.Message, chatMessage.Sender, timeString);
        }

        if (_scrollCoroutine != null)
        {
            StopCoroutine(_scrollCoroutine);
        }
        _scrollCoroutine = StartCoroutine(UpdateLayoutAndScroll());
    }
    //LayoutRebuilder.ForceRebuildLayoutImmediate(newChatBubble.GetComponent<RectTransform>());

    private IEnumerator UpdateLayoutAndScroll()
    {
        yield return new WaitForEndOfFrame(); // UI가 완전히 갱신될 때까지 기다림

        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(chatContent.GetComponent<RectTransform>());

        if (scrollRect != null)
        {
            scrollRect.verticalNormalizedPosition = 0f; // 스크롤을 맨 아래로 내림
        }
    }

}