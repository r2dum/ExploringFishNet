using System;

namespace CodeBase.Runtime.Gameplay.Chat
{
  public interface IChatService
  {
    event Action<ChatMessageData> MessageReceived;
    void SendMessage(string message);
  }
}