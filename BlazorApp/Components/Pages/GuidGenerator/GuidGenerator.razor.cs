using BlazorApp.Components.Layout.Business;
using BlazorApp.Components.Shared;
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

	string Background => IsDarkMode ? SvgBackgrounds.RadialGradientDark : SvgBackgrounds.RadialGradientLight;
	string BackgroundStyle => IsDarkMode ? SvgBackgrounds.RadialGradientDarkStyle : SvgBackgrounds.RadialGradientLightStyle;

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
			try
			{
				await JS.CopyToClipboardAsync(string.Join(Environment.NewLine, GeneratedGuidList));
				Snackbar?.Add("All GUIDs copied to clipboard", Severity.Info);
			}
			catch (Exception ex)
			{
				Snackbar?.Add($"Copy to clipboard failed. Error: {ex.GetBaseException().Message}", Severity.Error);
			}
		}
	}

	async Task CopyGuidToClipboardAndRemoveFromListButtonClick(string guid)
	{
		try
		{
			await JS.CopyToClipboardAsync(guid);
			Snackbar?.Add("GUID copied to clipboard and removed from list", Severity.Info);
			GeneratedGuidList?.Remove(guid);
			StateHasChanged();
		}
		catch (Exception ex)
		{
			Snackbar?.Add($"Copy to clipboard failed. Error: {ex.GetBaseException().Message}", Severity.Error);
		}
	}
}
