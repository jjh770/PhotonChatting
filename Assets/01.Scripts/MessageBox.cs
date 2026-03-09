using TMPro; // TextMeshPro 사용 시
using UnityEngine;

public class MessageBox : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI messageText; // 실제 채팅 내용
    public TextMeshProUGUI senderText;  // 보낸 사람 이름
    public TextMeshProUGUI timeText;    // 보낸 시간

    // 외부에서 텍스트를 한 번에 세팅해주는 함수
    public void SetMessage(string message, string sender = null, string time = null)
    {
        if (messageText != null) messageText.text = message;
        if (senderText != null) senderText.text = sender;
        if (timeText != null) timeText.text = time;
    }
}