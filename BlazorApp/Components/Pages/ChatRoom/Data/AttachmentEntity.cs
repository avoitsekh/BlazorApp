using System.ComponentModel.DataAnnotations;

namespace BlazorApp.Components.Pages.ChatRoom;

public class AttachmentEntity
{
	[Key]
	public long? Id { get; set; }
	public string? Filename { get; set; }
	public long? Size { get; set; }
	public byte[]? Data { get; set; }
	public DateTime? CreateDateTime { get; set; }
}
