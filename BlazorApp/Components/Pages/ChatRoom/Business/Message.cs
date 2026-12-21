namespace BlazorApp.Components.Pages.ChatRoom;

public sealed class Message
{
	public string? Owner { get; set; }
	public string? Body { get; set; }
	public List<AttachmentInfo>? Attachments { get; set; }
	public DateTime? ReceiveTime { get; set; }
	public bool IsMine { get; set; }
	public bool IsNotification { get; set; }

	public bool IsEmpty => !HasBody && !HasAttachments;
	public bool HasBody => !string.IsNullOrWhiteSpace(Body);
	public bool HasAttachments => Attachments != null && Attachments.Count > 0;


	public void Clear()
	{
		Body = null;
		Attachments = null;
	}
}
