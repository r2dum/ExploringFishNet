using System;
using FishNet;
using FishNet.Connection;
using FishNet.Transporting;
using VContainer.Unity;

namespace CodeBase.Runtime.Gameplay.Chat
{
  public class ChatService : IChatService, IInitializable, IDisposable
  {
    public event Action<ChatMessageData> MessageReceived;

    public void Initialize()
    {
      if (InstanceFinder.ServerManager != null)
        InstanceFinder.ServerManager.RegisterBroadcast<ChatMessageData>(OnServerReceiveChat);

      if (InstanceFinder.ClientManager != null)
        InstanceFinder.ClientManager.RegisterBroadcast<ChatMessageData>(OnClientReceiveChat);
    }

    public void Dispose()
    {
      if (InstanceFinder.ServerManager != null)
        InstanceFinder.ServerManager.UnregisterBroadcast<ChatMessageData>(OnServerReceiveChat);

      if (InstanceFinder.ClientManager != null)
        InstanceFinder.ClientManager.UnregisterBroadcast<ChatMessageData>(OnClientReceiveChat);
    }

    public void SendMessage(string message)
    {
      if (string.IsNullOrWhiteSpace(message))
        return;

      ChatMessageData messageData = new()
      {
        Message = message
      };
      InstanceFinder.ClientManager.Broadcast(messageData);
    }

    private void OnServerReceiveChat(NetworkConnection networkConnection, ChatMessageData messageData, Channel channel)
    {
      messageData.Username = $"Player {networkConnection.ClientId}";
      InstanceFinder.ServerManager.Broadcast(messageData);
    }

    private void OnClientReceiveChat(ChatMessageData messageData, Channel channel) =>
      MessageReceived?.Invoke(messageData);
  }
}