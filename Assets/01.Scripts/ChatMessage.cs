using System;


public enum ChatType
{
    Mine,
    Other,
    System,
}

public class ChatMessage
{
    public readonly string Sender;
    public readonly ChatType Type;
    public readonly string Message;
    public readonly DateTime Time;

    private ChatMessage(ChatType type, string message, string sender = null)
    {
        Sender = sender;
        Type = type;
        Message = message;
        Time = DateTime.Now;
    }

    // 팩토리 메서드 패턴 적용
    // 생성자 대신 정적 메서드를 통해 객체를 생성하도록 함으로써, 객체 생성 로직을 캡슐화하고 명확하게 구분할 수 있도록 함.
    public static ChatMessage CreateMine(string sender, string message)
    {
        return new ChatMessage(ChatType.Mine, message, sender);
    }
    public static ChatMessage CreateOther(string sender, string message)
    {
        return new ChatMessage(ChatType.Other, message, sender);
    }
    public static ChatMessage CreateSystem(string sender, string message)
    {
        return new ChatMessage(ChatType.System, message);
    }
}