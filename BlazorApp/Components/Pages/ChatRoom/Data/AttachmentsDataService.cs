using Microsoft.AspNetCore.Components;

namespace BlazorApp.Components.Pages.ChatRoom;

public class AttachmentsDataService(NavigationManager navManager)
{
	const int UploadBufferSize = 64 * 1024;

	public async Task Add(BrowserAttachment attachment)
	{
		var token = attachment.CancellationToken;
		var uploadFilename = Guid.NewGuid().ToString() + Path.GetExtension(attachment.Filename);
		var uploadFilePath = Path.Combine(ChatRoomExtensions.WorkingDirectory, uploadFilename);
		attachment.Url = navManager.ToAbsoluteUri("/chatroom/" + uploadFilename).AbsoluteUri;

		using (var sourceStream = attachment.OpenReadStream())
		using (var destinationStream = File.Create(uploadFilePath))
		{
			int bufferRead = 0;
			long totalRead = 0;
			byte[] buffer = new byte[UploadBufferSize];

			while ((bufferRead = await sourceStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
			{
				if (token.IsCancellationRequested)
				{
					break;
				}

				await destinationStream.WriteAsync(buffer, 0, bufferRead);
				totalRead += bufferRead;
				attachment.UploadedPercentage = (int)((double)totalRead / (double)attachment.Size * 100D);
			}
		}

		if (token.IsCancellationRequested)
		{
			DeleteFromDisk(uploadFilePath);
			token.ThrowIfCancellationRequested();
		}
	}

	public async Task Delete(Attachment attachment)
	{
		string filename = Path.GetFileName(attachment.Url);
		var path = Path.Combine(ChatRoomExtensions.WorkingDirectory, filename);
		DeleteFromDisk(path);
	}

	void DeleteFromDisk(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch (IOException)
		{
		}
	}

}
