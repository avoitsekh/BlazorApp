using BlazorApp.Components.Shared;
using Microsoft.AspNetCore.Components;

namespace BlazorApp.Components.Pages.ChatRoom;

public class AttachmentsDataService(NavigationManager navManager, IConfiguration config)
{
	const string HomeFolder = "ChatRoom";
	static int UploadBufferSize = (int)HelperMethods.KiloBytesToBytes(64);
	public static string WorkingDirectory => Path.Combine(Path.GetTempPath(), HomeFolder);  //builder.Environment.ContentRootPath;

	public async Task Add(BrowserAttachment attachment)
	{
		ThrowIfFileSizeExceedsMaximum(attachment.Size);
		ThrowIfStorageQuotaLimitReached(attachment.Size);

		var token = attachment.CancellationToken;
		var uploadFilename = Guid.NewGuid().ToString() + Path.GetExtension(attachment.Filename);
		var uploadLocalPath = Path.Combine(WorkingDirectory, uploadFilename);
		attachment.Url = navManager.ToAbsoluteUri("/chatroom/" + uploadFilename).AbsoluteUri;

		using (var sourceStream = attachment.OpenReadStream())
		using (var destinationStream = File.Create(uploadLocalPath))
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
			DeleteFromDisk(uploadLocalPath);
			token.ThrowIfCancellationRequested();
		}
	}

	public async Task Delete(Attachment attachment)
	{
		string filename = Path.GetFileName(attachment.Url);
		var path = Path.Combine(WorkingDirectory, filename);
		DeleteFromDisk(path);
	}

	public async Task DeleteAll()
	{
		foreach (var file in new DirectoryInfo(WorkingDirectory).GetFiles())
		{
			DeleteFromDisk(file.FullName);
		}
	}

	void ThrowIfFileSizeExceedsMaximum(long sizeInBytes)
	{
		var maxFileSize = HelperMethods.MegaBytesToBytes(config.GetValue<long>("ChatRoom:Attachments:MaxFileSize"));

		if (sizeInBytes > maxFileSize)
		{
			throw new Exception($"File exceeds maximum allowed size of {HelperMethods.FormatBytes(maxFileSize, showZeroDecimals: false)}.");
		}
	}

	void ThrowIfStorageQuotaLimitReached(long sizeInBytes)
	{
		var storageQuota = HelperMethods.MegaBytesToBytes(config.GetValue<long>("ChatRoom:Attachments:StorageQuota"));
		var freeSpace = storageQuota - GetSize(new DirectoryInfo(WorkingDirectory));
		
		if (sizeInBytes > freeSpace)
		{
			throw new Exception($"Storage quota for storing attachments has reached its maximum. Free space: {HelperMethods.FormatBytes(freeSpace, showZeroDecimals: false)}.");
		}
	}

	long GetSize(DirectoryInfo directory)
	{
		if (directory == null || !directory.Exists)
		{
			throw new DirectoryNotFoundException($"Directory '{directory?.FullName}' does not exist.");
		}

		long size = 0;
		size += directory.GetFiles().Sum(file => file.Length);
		size += directory.GetDirectories().Sum(GetSize);

		return size;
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
