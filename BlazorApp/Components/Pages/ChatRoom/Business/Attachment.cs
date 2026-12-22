namespace BlazorApp.Components.Pages.ChatRoom;

public class Attachment
{
	public long Id { get; set; }
	public string Filename { get; set; }
	public long Size { get; set; }

	public int UploadedPercentage;
	public CancellationToken token = default;
}

//public record Attachment(long Id, string Filename, long Size);
