using Microsoft.AspNetCore.Components.Forms;

namespace BlazorApp.Components.Pages.ChatRoom;

public class BrowserAttachment : Attachment
{
	public int UploadedPercentage
	{
		get;
		set
		{
			if (field != value)
			{
				field = value;
				OnUploadedPercentageChanged();
			}
		}
	}

	public readonly CancellationToken CancellationToken;

	public bool IsUploaded => UploadedPercentage == 100;

	readonly CancellationTokenSource tokenSource;

	public event EventHandler<int>? UploadedPercentageChanged;

	public required IBrowserFile BrowserFile
	{
		get;
		init
		{
			if (value != null)
			{
				field = value;
				Filename = value.Name;
				Size = value.Size;
				ContentType = value.ContentType;
			}
		}
	}

	public required AttachmentsDataService? DataService { get; init; }

	public BrowserAttachment()
	{
		tokenSource = new CancellationTokenSource();
		CancellationToken = tokenSource.Token;
	}

	public Stream OpenReadStream()
	{
		return BrowserFile.OpenReadStream(Size) ?? Stream.Null;
	}

	public async Task Upload()
	{
		if (DataService != null)
		{
			await DataService.Add(this);
		}
	}

	public async Task CancelUpload()
	{
		await tokenSource.CancelAsync();
	}

	public async Task Delete()
	{
		if (DataService != null)
		{
			await DataService.Delete(this);
		}
	}

	void OnUploadedPercentageChanged()
	{
		UploadedPercentageChanged?.Invoke(this, UploadedPercentage);
	}
}
