using SkiaSharp;
using SkiaSharp.QrCode.Image;

namespace BlazorApp.Components.Pages.QrCodeGenerator;

public sealed class QrCodeStyling
{
	public ModuleShape? ModuleShape { get; set; }

	public float ModuleShapeCornerRadius 
	{
		get;
		set => field = Math.Clamp(value, Constants.ModuleShapeCornerRadiusMin, Constants.ModuleShapeCornerRadiusMax);
	} = 0f;

	public float ModuleSizePercent
	{
		get;
		set => field = Math.Clamp(value, Constants.ModuleSizePercentMin, Constants.ModuleSizePercentMax);
	} = 1.0f;

	public FinderPatternShape? FinderPatternShape { get; set; }

	public string ModuleColor1 { get; set; } = "#000000";

	public string ModuleColor2 { get; set; } = "#000000";

	public SKColor SKModuleColor1 => SKColor.TryParse(ModuleColor1, out var color) ? color : SKColors.Black;

	public SKColor SKModuleColor2 => SKColor.TryParse(ModuleColor2, out var color) ? color : SKColors.Black;

	public bool TransparentBackground { get; set; }

	public GradientDirection GradientDirection { get; set; } = GradientDirection.None;

	public GradientOptions? Gradient => GradientDirection == GradientDirection.None 
		? null : new GradientOptions([SKModuleColor1, SKModuleColor2], GradientDirection);

	public string? Preset { get; set; }
}
