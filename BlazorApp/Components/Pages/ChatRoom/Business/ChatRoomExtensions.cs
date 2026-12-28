using Microsoft.Extensions.FileProviders;

namespace BlazorApp.Components.Pages.ChatRoom;

public static class ChatRoomExtensions
{
	public static void UseStaticFilesChatRoom(this IApplicationBuilder app)
	{
		if (!Directory.Exists(AttachmentsDataService.WorkingDirectory))
		{
			Directory.CreateDirectory(AttachmentsDataService.WorkingDirectory);
		}

		app.UseStaticFiles(new StaticFileOptions
		{
			FileProvider = new PhysicalFileProvider(AttachmentsDataService.WorkingDirectory),
			RequestPath = "/chatroom",
		});
		
	}
}
