using TMPro;
using UnityEngine;

namespace CodeBase.Runtime.Gameplay.Chat
{
  public class MessageElement : MonoBehaviour
  {
    [SerializeField] private TextMeshProUGUI _message;

    public void SetMessage(string message) =>
      _message.text = message;
  }
}