using Gpm.Ui;
using UnityEngine;

// GPM의 아이템은 반드시 InfiniteScrollItem을 상속받아야 합니다.
public class ChatScrollItem : InfiniteScrollItem
{
    [Header("3가지 타입의 UI 오브젝트")]
    public GameObject myChatObj;       // 내 메시지 UI 전체
    public GameObject otherChatObj;    // 남이 보낸 메시지 UI 전체
    public GameObject systemChatObj;   // 시스템 메시지 UI 전체

    [Header("텍스트를 바꿀 MessageBox 스크립트")]
    public MessageBox myMessageBox;
    public MessageBox otherMessageBox;
    public MessageBox systemMessageBox;

    // GPM이 스크롤을 움직일 때 알아서 실행해 주는 함수입니다.
    public override void UpdateData(InfiniteScrollData scrollData)
    {
        base.UpdateData(scrollData);

        // 1. 전달받은 데이터를 다시 ChatData로 바꿉니다.
        ChatData chatData = (ChatData)scrollData;
        ChatMessage originMsg = chatData.OriginMessage;

        // MessagePanel에서 지웠던 시간 포맷팅을 여기서 해줍니다.
        string timeString = originMsg.Time.ToString("tt hh:mm");

        // 2. 일단 모든 UI를 끕니다. (재사용할 때 이전 글씨가 겹쳐 보이지 않게 하기 위함)
        myChatObj.SetActive(false);
        otherChatObj.SetActive(false);
        systemChatObj.SetActive(false);

        // 3. MessagePanel에서 지웠던 그 조건문이 여기로 왔습니다!
        if (originMsg.Type == ChatType.Mine)
        {
            myChatObj.SetActive(true); // 내 UI만 켭니다.
            myMessageBox.SetMessage(originMsg.Message, originMsg.Sender, timeString);
        }
        else if (originMsg.Type == ChatType.System)
        {
            systemChatObj.SetActive(true); // 시스템 UI만 켭니다.
            systemMessageBox.SetMessage(originMsg.Message, originMsg.Sender, timeString);
        }
        else
        {
            otherChatObj.SetActive(true); // 남의 UI만 켭니다.
            otherMessageBox.SetMessage(originMsg.Message, originMsg.Sender, timeString);
        }

        // 4. 글씨 길이에 따라 높이가 변했으니, GPM에게 크기를 다시 계산하라고 알려줍니다.
        OnUpdateItemSize();
    }
}