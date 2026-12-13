using MessagesApi.Models;

namespace MessagesApi.Services;

public class MessageStore
{
    private readonly List<Message> _messages = new();
    private readonly object _lock = new();
    private int _nextId = 1;

    public List<Message> GetAll()
    {
        lock (_lock)
        {
            return _messages.ToList();
        }
    }

    public Message? GetById(int id)
    {
        lock (_lock)
        {
            return _messages.FirstOrDefault(m => m.Id == id);
        }
    }

    public List<Message> GetBySender(string address)
    {
        var email = SenderStore.Normalize(address);
        lock (_lock)
        {
            return _messages.Where(m => m.From == email).ToList();
        }
    }

    public Message Add(string from, string text)
    {
        lock (_lock)
        {
            var message = new Message
            {
                Id = _nextId++,
                From = from,
                Text = text,
                SentAt = DateTime.UtcNow
            };
            _messages.Add(message);
            return message;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var message = _messages.FirstOrDefault(m => m.Id == id);
            return message != null && _messages.Remove(message);
        }
    }
}
