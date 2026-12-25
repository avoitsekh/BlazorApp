namespace BlazorApp.Components.Pages.ChatRoom;

public sealed class Message
{
	const int MaxAttachments = 5;

	public string? Owner { get; set; }
	public string? Body { get; set; }
	public DateTime? ReceiveTime { get; set; }
	public bool IsMine { get; set; }
	public bool IsNotification { get; set; }
	public List<Attachment>? Attachments { get; set; }

	public bool IsEmpty => !HasBody && !HasAttachments;
	public bool HasBody => !string.IsNullOrWhiteSpace(Body);
	public bool HasAttachments => Attachments != null && Attachments.Count > 0;


	public void Clear()
	{
		Body = null;
		Attachments = null;
	}
}
