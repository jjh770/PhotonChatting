using ExitGames.Client.Photon;
using Photon.Chat;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChatManager : MonoBehaviour, IChatClientListener // 채팅 이벤트를 수신하는 옵저버 인터페이스
{
    public static ChatManager Instance { get; private set; }

    private const string CHANNEL_SKKU = "skku2";
    private const string CHANNEL_NOTICE = "notice";
    private const string NICKNAME = "HJ";
    // 채팅 클라이언트
    private ChatClient _chatClient;

    private List<ChatMessage> _messages;
    // 새로운 메시지가 도착(수신)하면 실행되는 이벤트
    public static event Action<ChatMessage> OnNewMessage;

    public static event Action<int> OnUserCountUpdated;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        Application.runInBackground = true;
    }

    private void Start()
    {
        ConnectToServer();
    }

    private void ConnectToServer()
    {
        if (_chatClient == null)
        {
            _chatClient = new ChatClient(this);
            _chatClient.DebugOut = DebugLevel.ALL;
            _chatClient.ChatRegion = "ASIA"; // 원하는 지역으로 설정
        }
        var auth = new AuthenticationValues(NICKNAME); // 사용자 ID 설정
        _chatClient.Connect("8952ee8f-6b2e-45c9-9cdb-b60a2f906585", "1.0", auth); // App ID, 버전, 사용자 ID
    }
    private void Update()
    {
        if (_chatClient != null)
        {
            // ChatClient는 MonoBehaviour가 아니므로,
            // Update 메서드에서 매 프레임마다 Service()를 호출해줘야 네트워크 이벤트를 처리할 수 있습니다.
            _chatClient.Service(); // 포톤 챗 클라이언트의 내부 업데이트 메서드 호출 (네트워크 이벤트 처리)
        }
    }

    // IChatClientListener는 11개의 콜백으로 채팅 이벤트를 처리 (포톤 챗 API에서 제공하는 인터페이스)
    // 크게 4가지로 분류할 수 있음. 
    // 1. 연결 상태 변화 콜백 (OnConnected, OnDisconnected, OnChatStateChange)
    public void OnConnected()
    {
        Debug.Log("서버에 연결되었습니다.");

        //_chatClient.Subscribe(CHANNEL_SKKU, 0, 0, new ChannelCreationOptions { PublishSubscribers = true });
        ChannelCreationOptions options = new ChannelCreationOptions { PublishSubscribers = true };
        int messageFromHistory = 20; // 과거 메시지 20개까지 불러오기
        _chatClient.Subscribe(CHANNEL_SKKU, 0, messageFromHistory, options);
    }
    public void OnChatStateChange(ChatState state)
    {
        // 채팅 클라이언트의 상태가 변경될 때 호출되는 콜백입니다.
        // 예를 들어, 연결이 끊어지거나 재연결 시도 중일 때 상태가 변경됩니다.
        Debug.Log($"[Photon Chat] 연결 상태 변경 -> {state}");
    }
    public void OnDisconnected()
    {
        Debug.Log("서버와의 연결이 끊어졌습니다.");
        StartCoroutine(Reconnect());
    }

    private IEnumerator Reconnect()
    {
        yield return new WaitForSeconds(5f);
        ConnectToServer();
    }

    // 2. 메시지 수신 콜백 (OnGetMessages, OnPrivateMessage)
    public void OnGetMessages(string channelName, string[] senders, object[] messages)
    {
        // 포톤챗이 네트워크 최적화를 위해 같은 프레임에 여러 개의 메시지를 받으면
        // 매 번 함수를 호출하는 게 아니라, 배열을 묶어서 한번에 전달하기도 한다.
        for (int i = 0; i < messages.Length; i++)
        {
            Debug.Log($"[{channelName}] {senders[i]}: {messages[i]}");
            if (senders[i] == NICKNAME)
            {
                OnNewMessage?.Invoke(ChatMessage.CreateMine(senders[i], messages[i].ToString()));
            }
            else
            {
                OnNewMessage?.Invoke(ChatMessage.CreateOther(senders[i], messages[i].ToString()));
            }
        }
    }

    public void OnPrivateMessage(string sender, object message, string channelName)
    {
        // 실습 과제 - 개인 메시지 수신 처리
    }

    // 3. 채널 입/퇴장 콜백 (OnSubscribed, OnUnsubscribed)
    public void OnSubscribed(string[] channels, bool[] results)
    {
        for (int i = 0; i < results.Length; i++)
        {
            if (results[i])
            {
                Debug.Log($"채널 '{channels[i]}'에 성공적으로 구독되었습니다.");
            }
            else
            {
                Debug.LogWarning($"채널 '{channels[i]}' 구독에 실패했습니다.");
            }
        }

        foreach (var channel in _chatClient.PublicChannels)
        {
            Debug.Log($"현재 구독 중인 채널: {channel.Key}, {channel.Value.Subscribers.Count}");
        }

        UpdateUserCount(CHANNEL_SKKU);
    }

    public void OnUnsubscribed(string[] channels)
    {
        foreach (var channel in channels)
        {
            Debug.Log($"채널 '{channel}'의 구독이 취소되었습니다.");
        }
    }

    // 4. 사용자 상태 변화 콜백 (OnStatusUpdate, OnUserSubscribed, OnUserUnsubscribed)
    public void OnUserSubscribed(string channel, string user)
    {
        OnNewMessage?.Invoke(ChatMessage.CreateSystem(channel, $"'{user}'님이 채널에 입장하였습니다."));
        UpdateUserCount(channel);
    }

    public void OnUserUnsubscribed(string channel, string user)
    {
        OnNewMessage?.Invoke(ChatMessage.CreateSystem(channel, $"'{user}'님이 채널에 퇴장하였습니다."));
        UpdateUserCount(channel);
    }

    public void OnStatusUpdate(string user, int status, bool gotMessage, object message)
    {
        // 포톤 챗에서는 친구 목록에 있는 사용자의 상태가 변경될 때마다 이 콜백이 호출됩니다.
        // 예를 들어, 친구가 온라인에서 오프라인으로 변경되거나, 상태 메시지를 업데이트할 때 호출됩니다.
        Debug.Log($"[Status Update] {user}의 상태가 변경되었습니다. Status: {status}, GotMessage: {gotMessage}, Message: {message}");

    }
    // 포톤 챗 내부에서 디버그 로그가 발생할 때 호출된다.
    // level에서 지정한 심각도 이상만 들어오며, 개발 단계에서 로그 확인용도로 사용됨.
    public void DebugReturn(DebugLevel level, string message)
    {
        switch (level)
        {
            case DebugLevel.ERROR:
                Debug.LogError($"[Photon Error] + {message}");
                break;
            case DebugLevel.WARNING:
                Debug.LogError($"[Photon Warning] + {message}");
                break;
            default:
                Debug.LogError($"[Photon Info] + {message}");
                break;
        }
    }

    public void SendChatMessage(string message)
    {
        if (_chatClient == null) return;
        if (_chatClient.CanChat == false) return;

        _chatClient.PublishMessage(CHANNEL_SKKU, message);
    }
    private void UpdateUserCount(string channelName)
    {
        if (_chatClient.PublicChannels.TryGetValue(channelName, out ChatChannel channel))
        {
            int userCount = channel.Subscribers.Count;
            OnUserCountUpdated?.Invoke(userCount);
        }
    }
}
