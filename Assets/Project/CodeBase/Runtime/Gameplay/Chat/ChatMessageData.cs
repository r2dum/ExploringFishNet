using FishNet.Broadcast;

namespace CodeBase.Runtime.Gameplay.Chat
{
  public struct ChatMessageData : IBroadcast
  {
    public string Username;
    public string Message;
  }
}