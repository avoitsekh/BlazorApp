using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace BlazorApp.Components.Pages.GuidGenerator;

public partial class GuidGenerator
{
	[CascadingParameter(Name = "*IsDarkMode*")]
	bool IsDarkMode { get; set; }

	const int MaxGuids = 500;

	readonly GuidFormat format;
	readonly GuidFactory factory;
	
	public LinkedList<string>? GeneratedGuidList { get; private set; }

	public bool GuidsGenerated => GeneratedGuidList?.Count > 0;

	protected override void OnAfterRender(bool firstRender)
	{
		if (firstRender)
		{
			AppBar.Title = "GUID Generator";
		}
	}

	public GuidGenerator()
	{
		format = new GuidFormat();
		factory = new GuidFactory(format);
	}

	void GenerateButtonClick()
	{
		GeneratedGuidList = factory.Generate();
	}

	async Task CopyToClipboardButtonClick()
	{
		if (GuidsGenerated)
		{
			await JS.CopyToClipboardAsync(string.Join(Environment.NewLine, GeneratedGuidList));
			Snackbar?.Add("Copied all GUIDs to clipboard", Severity.Info);
		}
	}

	async Task CopyGuidToClipboardAndRemoveFromListButtonClick(string guid)
	{
		await JS.CopyToClipboardAsync(guid);
		Snackbar?.Add("Copied GUID to clipboard and removed from list", Severity.Info);
		GeneratedGuidList?.Remove(guid);
		StateHasChanged();
	}
}
