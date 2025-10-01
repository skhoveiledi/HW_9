using System;
using System.Collections.Generic;
using HW_9.Model;

public class MessageService
{
    private readonly MessageRepository repository;

    public MessageService(MessageRepository repo)
    {
        repository = repo;
    }

    public void SendMessage(string sender, string receiver, string text)
    {
        var now = DateTime.Now;
        var dayHour = $"{now.Day}/{now.Hour}";
        repository.SaveMessage(sender, receiver, dayHour, text);
    }

    public List<Message> GetInbox(string receiver)
    {
        var messages = new List<Message>();
        var raw = repository.GetAllRawMessages();
        foreach (var line in raw)
        {
            var parts = line.Split('|');
            if (parts.Length < 4) continue;
            var sender = parts[0];
            var to = parts[1];
            var dayHour = parts[2];
            var text = parts[3];
            if (to != receiver) continue;
            messages.Add(new Message(sender, to, DateTime.Now, text));
        }
        return messages;
    }
}

