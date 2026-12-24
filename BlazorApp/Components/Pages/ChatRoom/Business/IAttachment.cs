namespace BlazorApp.Components.Pages.ChatRoom;

public interface IAttachment
{
	long? Id { get; }
	string Filename { get; }
	long? Size { get; }
}
