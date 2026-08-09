using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace CodeBase.Runtime.Gameplay.Chat
{
  public class ChatView : MonoBehaviour
  {
    [SerializeField] private MessageElement _messageElementPrefab;
    [SerializeField] private RectTransform _chatHistory;
    [SerializeField] private TMP_InputField _inputMessage;
    [SerializeField] private Button _sendButton;

    private IChatService _chatService;

    [Inject]
    private void Construct(IChatService chatService) =>
      _chatService = chatService;

    private void OnEnable()
    {
      _sendButton.onClick.AddListener(OnSendClicked);
      _chatService.MessageReceived += OnMessageReceived;
    }

    private void OnDisable()
    {
      _sendButton.onClick.RemoveListener(OnSendClicked);
      _chatService.MessageReceived -= OnMessageReceived;
    }

    private void OnSendClicked()
    {
      if (string.IsNullOrWhiteSpace(_inputMessage.text))
        return;

      _chatService.SendMessage(_inputMessage.text);
      _inputMessage.text = string.Empty;
    }

    private void OnMessageReceived(ChatMessageData messageData)
    {
      MessageElement messageElement = Instantiate(_messageElementPrefab, _chatHistory);
      messageElement.SetMessage($"{messageData.Username}: {messageData.Message}");
    }
  }
}