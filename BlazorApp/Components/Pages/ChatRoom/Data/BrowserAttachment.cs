using Microsoft.AspNetCore.Components.Forms;

namespace BlazorApp.Components.Pages.ChatRoom;

public class BrowserAttachment : Attachment
{
	public readonly CancellationToken CancellationToken;
	readonly CancellationTokenSource tokenSource;
	readonly AttachmentsDataService? dataService;
	readonly IBrowserFile browserFile;

	public event EventHandler<int>? UploadedPercentageChanged;

	public bool IsUploading { get; set; }
	public bool IsUploaded => UploadedPercentage == 100;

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

	public BrowserAttachment(IBrowserFile browserFile, AttachmentsDataService dataService)
	{
		Filename = browserFile.Name;
		Size = browserFile.Size;
		ContentType = browserFile.ContentType;

		this.browserFile = browserFile;
		this.dataService = dataService;

		tokenSource = new CancellationTokenSource();
		CancellationToken = tokenSource.Token;
	}

	public Stream OpenReadStream()
	{
		return browserFile.OpenReadStream(Size);
	}

	public async Task Upload()
	{
		if (dataService != null && !IsUploading && !IsUploaded)
		{
			IsUploading = true;
			await dataService.Add(this);
			IsUploading = false;
		}
	}

	public async Task Delete()
	{
		if (dataService != null)
		{
			await dataService.Delete(this);
		}
	}

	public async Task CancelUpload()
	{
		await tokenSource.CancelAsync();
	}

	void OnUploadedPercentageChanged()
	{
		UploadedPercentageChanged?.Invoke(this, UploadedPercentage);
	}
}
