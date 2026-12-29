using Microsoft.AspNetCore.SignalR.Client;

namespace BlazorApp.Components.Pages.ChatRoom;

public sealed class ChatClient : ChatClientState, IAsyncDisposable
{
	public event EventHandler? Joining;
	public event EventHandler? Joined;
	public event EventHandler? Exited;
	public event EventHandler? Reconnecting;
	public event EventHandler<Message>? MessageReceived;
	public event EventHandler<List<string>>? MembersChanged;
	public event EventHandler<string>? Error;

	HubConnection? hubConnection;
	TimeZoneInfo? timeZone;

	#region Actions

	public async Task Join(string username, string hubUrl, TimeZoneInfo? timeZone = default)
	{
		this.timeZone = timeZone;
		string? errorMessage = null;

		try
		{
			Username = username?.Trim();
			if ((errorMessage = ValidateUsername(Username!)) != null)
			{
				return;
			}

			OnJoining();

			await Task.Delay(60);

			hubConnection = new HubConnectionBuilder()
				.WithUrl(hubUrl)
				//.WithKeepAliveInterval(TimeSpan.FromSeconds(1000))
				.WithAutomaticReconnect([TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(10)])
				.Build();

			hubConnection.On<Message>(nameof(ChatHub.Broadcast), OnReceiveMessage);
			hubConnection.On<List<string>>(nameof(ChatHub.OnUserCountChanged), OnMembersChanged);

			hubConnection.Reconnecting += OnReconnecting;
			hubConnection.Reconnected += OnReconnected;

			await hubConnection.StartAsync();

			if (!await RegisterNewMember())
			{
				errorMessage = $"{Username} has already joined this chat room. Please use another name.";
				return;
			}

			OnJoined();
		}
		catch (Exception e)
		{
			errorMessage = $"Unable to join the chat. Error: {e.Message}";
		}
		finally
		{
			if (errorMessage != null)
			{
				OnError(errorMessage);
				await Exit();
			}
		}
	}

	public async Task Exit()
	{
		OnExit();

		if (hubConnection != null)
		{
			await hubConnection.DisposeAsync();
			hubConnection = null;
		}
	}

	public async Task SendMessage(Message message)
	{
		if (hubConnection?.State == HubConnectionState.Connected && !message.IsEmpty)
		{
			message.Owner = Username;
			await hubConnection.SendAsync(nameof(ChatHub.Broadcast), message);
		}
	}

	async Task<bool> RegisterNewMember(bool isReconnect = false)
	{
		return await hubConnection!.InvokeAsync<bool>(nameof(ChatHub.Register), Username, isReconnect);
	}

	#endregion

	#region Events

	protected override async Task OnReconnected(string? connectionId)
	{
		await base.OnReconnected(connectionId);
		await RegisterNewMember(isReconnect: true);
	}

	protected override async Task OnReconnecting(Exception? e)
	{
		await base.OnReconnecting(e);
		Reconnecting?.Invoke(this, EventArgs.Empty);
	}

	protected override void OnReceiveMessage(Message message)
	{
		message.IsMine = message.Owner?.Equals(Username, StringComparison.OrdinalIgnoreCase) ?? false;
		message.ReceiveTime = ConvertToLocalDateTime(DateTime.UtcNow);
		base.OnReceiveMessage(message);

		MessageReceived?.Invoke(this, message);
	}

	protected override void OnMembersChanged(List<string> list)
	{
		base.OnMembersChanged(list);
		MembersChanged?.Invoke(this, list);
	}

	protected override void OnJoining()
	{
		base.OnJoining();
		Joining?.Invoke(this, EventArgs.Empty);
	}

	protected override void OnJoined()
	{
		base.OnJoined();
		Joined?.Invoke(this, EventArgs.Empty);
	}

	protected override void OnExit()
	{
		base.OnExit();
		Exited?.Invoke(this, EventArgs.Empty);
	}

	void OnError(string errorMessage)
	{
		Error?.Invoke(this, errorMessage);
	}

	#endregion

	DateTime ConvertToLocalDateTime(DateTime utcDate)
	{
		return timeZone != null ? TimeZoneInfo.ConvertTimeFromUtc(utcDate, timeZone) : utcDate;
	}

	string? ValidateUsername(string username)
	{
		string? errorMessage = null;

		if (string.IsNullOrWhiteSpace(username))
		{
			errorMessage = "Username cannot be empty.";
		}
		else if (username.Length < 2)
		{
			errorMessage = "Username is too short. Consider having username with at least 2 characters.";
		}
		else if (username.Length > 50)
		{
			errorMessage = "Username is too long. Consider having username with 50 characters or less.";
		}
		else if (username.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length > 3)
		{
			errorMessage = "Invalid username. Consider having username with only 'Firstname', 'Firstname Lastname', or 'Firstname Middlename Lastname'.";
		}

		return errorMessage;
	}

	async ValueTask IAsyncDisposable.DisposeAsync()
	{
		await Exit();
	}
}
