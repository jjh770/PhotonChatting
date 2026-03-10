using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChatInput : MonoBehaviour
{
    [SerializeField] private TMP_InputField _messageInputField;
    [SerializeField] private Button _sendButton;


    private void Start()
    {
        _sendButton.onClick.AddListener(SendMessage);
        _messageInputField.onSubmit.AddListener(delegate { _sendButton.onClick.Invoke(); });
    }

    public void SendMessage()
    {
        // 명세 패턴 적용하는 것이 좋음
        string message = _messageInputField.text;
        if (string.IsNullOrEmpty(message)) return;

        ChatManager.Instance.SendChatMessage(message);

        _messageInputField.text = string.Empty; // 입력 필드 초기화
        _messageInputField.ActivateInputField();
    }

}
