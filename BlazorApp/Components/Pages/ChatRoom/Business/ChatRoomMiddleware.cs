using Microsoft.Extensions.FileProviders;

namespace BlazorApp.Components.Pages.ChatRoom;

public static class ChatRoomMiddleware
{
	public static void AddChatRoomServices(this IServiceCollection services)
	{
		services.AddScoped<ChatClient>();
		services.AddScoped<AttachmentsDataService>();

		services.AddSignalR()
			.AddHubOptions<ChatHub>(options =>
			{
				options.ClientTimeoutInterval = TimeSpan.FromSeconds(30);
				options.KeepAliveInterval = TimeSpan.FromSeconds(15);
			});
	}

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
			ServeUnknownFileTypes = true,
		});
	}

	public static void MapChatRoomHubs(this IEndpointRouteBuilder endpoints)
	{
		endpoints.MapHub<ChatHub>(ChatHub.Path);
	}
}
