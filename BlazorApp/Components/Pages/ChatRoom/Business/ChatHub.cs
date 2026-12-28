using Microsoft.AspNetCore.Http.Connections.Features;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.SignalR;

namespace BlazorApp.Components.Pages.ChatRoom;

class ChatHub(AttachmentsDataService dataService) : Hub
{
	public const string Path = "/chathub";

	static readonly Members members = new();

	public async Task Broadcast(Message message)
	{
		if (!message.IsEmpty && (members.HasMember(message.Owner) || message.IsNotification))
		{
			await Clients.All.SendAsync(nameof(Broadcast), message);
		}
	}

	public async Task<bool> Register(string username, bool isReconnect)
	{
		var result = isReconnect ? members.Replace(Context.ConnectionId, username) : members.Add(Context.ConnectionId, username);
		if (result)
		{
			await Broadcast(new()
			{
				Body = $"{username} joined chat room" + (isReconnect ? " (reconnected)" : string.Empty),
				IsNotification = true
			});
		}
		await OnUserCountChanged(members.ToList());
		return result;
	}

	async Task UnRegister(string connectionId, Exception? e = default)
	{
		var username = members.GetMember(connectionId);
		if (username != null)
		{
			var result = members.Remove(Context.ConnectionId);
			if (result)
			{
				await Broadcast(new()
				{
					Body = $"{username} left chat room" + (e != null ? " (disconnected)" : string.Empty),
					IsNotification = true
				});
			}
		}
		await OnUserCountChanged(members.ToList());
	}

	public async Task OnUserCountChanged(List<string> members)
	{
		await Clients.All.SendAsync(nameof(OnUserCountChanged), members.Order());
		
		if (members.Count == 0)
		{
			await dataService.DeleteAll();
		}
	}

	public override async Task OnConnectedAsync()
	{
		var transportType = Context.Features.Get<IHttpTransportFeature>()?.TransportType.ToString() ?? "(unknown)";
		var ipAddress = Context.Features.Get<IHttpConnectionFeature>()?.RemoteIpAddress?.MapToIPv4().ToString() ?? "(unknown)";
		Console.WriteLine($"Connected: {Context.ConnectionId}, {transportType}, {ipAddress}");

		await base.OnConnectedAsync();
	}

	public override async Task OnDisconnectedAsync(Exception? e)
	{
		await UnRegister(Context.ConnectionId, e);
		Console.WriteLine($"Disconnected: {Context.ConnectionId} {e?.Message}");

		await base.OnDisconnectedAsync(e);
	}
}
