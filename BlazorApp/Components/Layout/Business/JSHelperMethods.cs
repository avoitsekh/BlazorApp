using Microsoft.JSInterop;
using System.Text;

namespace BlazorApp.Components.Layout;

public sealed class JSHelperMethods(IJSRuntime JS)
{
	const string defaultContentType = "application/octet-stream";

	public async Task DownloadFileAsync(string filename, byte[] bytes, string contentType = defaultContentType)
	{
		await JS.InvokeVoidAsync("downloadFileFromBytes", filename, bytes, contentType);
	}

	public async Task DownloadFileAsync(string filename, DotNetStreamReference stream, string contentType = defaultContentType)
	{
		await JS.InvokeVoidAsync("downloadFileFromStream", filename, stream, contentType);
	}

	public async Task DownloadFileAsync(string filename, string url)
	{
		await JS.InvokeVoidAsync("downloadFileFromUrl", filename, url);
	}

	public async Task CopyToClipboardAsync(string text)
	{
		await CopyToClipboardAsync(Encoding.UTF8.GetBytes(text), "text/plain");
	}

	public async Task CopyToClipboardAsync(byte[] bytes, string contentType = defaultContentType)
	{
		await JS.InvokeVoidAsync("copyToClipboard", bytes, contentType);
	}

	public async Task<TimeZoneInfo?> GetBrowserTimeZoneAsync()
	{
		var timeZoneId = await JS.InvokeAsync<string>("getBrowserTimeZone");

		if (TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneId, out var timeZoneInfo))
		{
			return timeZoneInfo;
		}

		return null;
	}
}
