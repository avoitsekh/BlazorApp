using Microsoft.Extensions.FileProviders;

namespace BlazorApp.Components.Pages.ChatRoom;

public static class ChatRoomExtensions
{
	public const string HomeFolder = "ChatRoom";

	public static string WorkingDirectory => Path.Combine(Path.GetTempPath(), HomeFolder);  //builder.Environment.ContentRootPath;
	
	public static void UseChatRoomStaticFiles(this IApplicationBuilder app)
	{
		var workingDir = WorkingDirectory;
		if (Directory.Exists(workingDir))
		{
			Directory.Delete(workingDir, true);
		}
		Directory.CreateDirectory(workingDir);

		app.UseStaticFiles(new StaticFileOptions
		{
			FileProvider = new PhysicalFileProvider(workingDir),
			RequestPath = "/chatroom",
		});
		
	}
}
