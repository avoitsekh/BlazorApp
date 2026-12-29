namespace BlazorApp.Components.Pages.ChatRoom;

public abstract class ChatClientState
{
	public string? Username { get; protected set; }
	public bool IsJoined { get; protected set; }
	public bool IsJoining { get; protected set; }
	public bool IsReconnecting { get; protected set; }

	public readonly Message NewMessage = new Message();

	public IReadOnlyList<string> Members => members;
	protected List<string> members = new List<string>(10);

	public IReadOnlyList<Message> Messages => messages;
	protected List<Message> messages = new List<Message>(40);

	protected virtual async Task OnReconnected(string? connectionId)
	{
		IsReconnecting = false;
	}

	protected virtual async Task OnReconnecting(Exception? e)
	{
		IsReconnecting = true;
	}

	protected virtual void OnReceiveMessage(Message message)
	{
		messages.Add(message);
	}

	protected virtual void OnMembersChanged(List<string> list)
	{
		members.Clear();
		members.AddRange(list);
	}

	protected virtual void OnJoining()
	{
		members.Clear();
		messages.Clear();

		IsReconnecting = false;
		IsJoining = true;
		IsJoined = false;
	}

	protected virtual void OnJoined()
	{
		IsReconnecting = false;
		IsJoining = false;
		IsJoined = true;
	}

	protected virtual void OnExit()
	{
		IsReconnecting = false;
		IsJoining = false;
		IsJoined = false;
		Username = null;
		messages.Clear();
		NewMessage.Clear();
	}

}
