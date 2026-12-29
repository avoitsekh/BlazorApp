using Microsoft.JSInterop;
using System.Text;

namespace BlazorApp.Components.Layout.Business;

public static class IJSRuntimeExtensions
{
	const string defaultContentType = "application/octet-stream";

	public static async Task DownloadFileAsync(this IJSRuntime js, string filename, byte[] bytes, string contentType = defaultContentType)
	{
		await js.InvokeVoidAsync("downloadFileFromBytes", filename, bytes, contentType);
	}

	public static async Task DownloadFileAsync(this IJSRuntime js, string filename, DotNetStreamReference stream, string contentType = defaultContentType)
	{
		await js.InvokeVoidAsync("downloadFileFromStream", filename, stream, contentType);
	}

	public static async Task DownloadFileAsync(this IJSRuntime js, string filename, string url)
	{
		await js.InvokeVoidAsync("downloadFileFromUrl", filename, url);
	}

	public static async Task CopyToClipboardAsync(this IJSRuntime js, string text)
	{
		await CopyToClipboardAsync(js, Encoding.UTF8.GetBytes(text), "text/plain");
	}

	public static async Task CopyToClipboardAsync(this IJSRuntime js, byte[] bytes, string contentType = defaultContentType)
	{
		await js.InvokeVoidAsync("copyToClipboard", bytes, contentType);
	}

	public static async Task<TimeZoneInfo?> GetBrowserTimeZoneAsync(this IJSRuntime js)
	{
		var timeZoneId = await js.InvokeAsync<string>("getBrowserTimeZone");

		if (TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneId, out var timeZoneInfo))
		{
			return timeZoneInfo;
		}

		return null;
	}
}
