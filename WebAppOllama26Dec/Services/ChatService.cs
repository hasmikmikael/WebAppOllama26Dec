using Microsoft.Extensions.AI;

namespace WebAppOllama26Dec.Services
{
    public class ChatService
    {
        private readonly List<ChatMessage> _history = [];

        public void AddUserMessage(string message)
        {
            _history.Add(new ChatMessage (ChatRole.User, message));
        }

        public void AddAssistantMessage(string message)
        {
            _history.Add(new ChatMessage(ChatRole.Assistant, message));
        }

        public IReadOnlyList<ChatMessage> GetHistory()
        {
            return _history;
        }
    }
}
