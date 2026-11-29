using SkiaSharp.QrCode.Image;

namespace BlazorApp.Components.Pages.QrCodeGenerator;

public sealed class PresetCollection : Dictionary<string, Action<QrCodeStyling>>
{
	public const string Custom = "Custom";

	public PresetCollection()
	{
		Add("Classic Black & White", (x) =>
		{
			x.FinderPatternShape = null;
			x.ModuleShape = null;
			x.ModuleShapeCornerRadius = 0.0f;
			x.ModuleSizePercent = 1.0f;
			x.ModuleColor1 = "#000000";
			x.ModuleColor2 = "#000000";
			x.GradientDirection = GradientDirection.None;
			x.TransparentBackground = false;
		});

		Add("Ocean", (x) =>
		{
			x.FinderPatternShape = RoundedRectangleCircleFinderPatternShape.Default;
			x.ModuleShape = CircleModuleShape.Default;
			x.ModuleShapeCornerRadius = 0.0f;
			x.ModuleSizePercent = 0.90f;
			x.ModuleColor1 = "#066efe";
			x.ModuleColor2 = "#06e076";
			x.GradientDirection = GradientDirection.TopLeftToBottomRight;
			x.TransparentBackground = false;
		});

		Add("Squares & Circles", (x) =>
		{
			x.FinderPatternShape = CircleFinderPatternShape.Default;
			x.ModuleShape = null;
			x.ModuleShapeCornerRadius = 0.0f;
			x.ModuleSizePercent = 0.83f;
			x.ModuleColor1 = "#424242";
			x.ModuleColor2 = "#912e18";
			x.GradientDirection = GradientDirection.TopToBottom;
			x.TransparentBackground = false;
		});
	}
}
