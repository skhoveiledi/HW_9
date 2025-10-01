using System;
using System.Collections.Generic;
using System.IO;

public class MessageRepository
{
	private readonly string messagesFile = "messages.txt";

	public MessageRepository()
	{
		if (!File.Exists(messagesFile))
			File.Create(messagesFile).Close();
	}

	public void SaveMessage(string sender, string receiver, string dayHour, string text)
	{
		var line = $"{sender}|{receiver}|{dayHour}|{text}";
		File.AppendAllText(messagesFile, line + Environment.NewLine);
	}

	public List<string> GetAllRawMessages()
	{
		var lines = new List<string>();
		if (!File.Exists(messagesFile)) return lines;
		var fileLines = File.ReadAllLines(messagesFile);
		foreach (var line in fileLines)
		{
			lines.Add(line);
		}
		return lines;
	}
}

