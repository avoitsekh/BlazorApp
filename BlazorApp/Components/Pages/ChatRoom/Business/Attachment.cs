using Microsoft.AspNetCore.Components.Forms;

namespace BlazorApp.Components.Pages.ChatRoom;

public class Attachment
{
	public long? Id { get; private set; }

	public string Filename => browserFile.Name;

	public long Size => browserFile.Size;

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

	public CancellationToken CancellationToken { get; private set; }

	public bool IsUploaded => Id.HasValue && UploadedPercentage == 100;

	readonly CancellationTokenSource tokenSource;
	readonly IBrowserFile browserFile;

	public event EventHandler<int> UploadedPercentageChanged;


	public Attachment(IBrowserFile browserFile)
	{
		this.browserFile = browserFile;

		tokenSource = new CancellationTokenSource();
		CancellationToken = tokenSource.Token;
	}

	public Stream OpenReadStream()
	{
		return browserFile.OpenReadStream(Size, CancellationToken);
	}

	public async Task Upload(AttachmentsDataService dataService)
	{
		Id = await dataService.AddAsync(this);
	}

	public void CancelUpload()
	{
		tokenSource.Cancel();
	}

	void OnUploadedPercentageChanged()
	{
		UploadedPercentageChanged?.Invoke(this, UploadedPercentage);
	}
}
