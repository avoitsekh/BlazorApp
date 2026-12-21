namespace BlazorApp.Components.Pages.ChatRoom;

//public class AttachmentInfo
//{
//	public int Id { get; set; }
//	public string Filename { get; set; }
//	public long Size { get; set; }
//}

public record AttachmentInfo(int Id, string Filename, long Size);
