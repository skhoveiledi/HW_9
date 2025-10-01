using System;

namespace HW_9.Model
{
	public class Message
	{
		public string SenderUsername { get; set; }
		public string ReceiverUsername { get; set; }
		public DateTime SentAtUtc { get; set; }
		public string Text { get; set; }

		public Message() { }

		public Message(string senderUsername, string receiverUsername, DateTime sentAtUtc, string text)
		{
			SenderUsername = senderUsername;
			ReceiverUsername = receiverUsername;
			SentAtUtc = sentAtUtc;
			Text = text;
		}
	}
}

