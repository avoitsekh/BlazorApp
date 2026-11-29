using SkiaSharp.QrCode;
using SkiaSharp.QrCode.Image;

namespace BlazorApp.Components.Pages.QrCodeGenerator;

public sealed class Constants
{
	public const int PreviewImageSize = 240;
	public const int SizeMin = 64;
	public const int SizeMax = 2048;
	public const int QuietZoneMin = 0;
	public const int QuietZoneMax = 10;
	public const float ModuleSizePercentMin = .5f;
	public const float ModuleSizePercentMax = 1.0f;
	public const float ModuleShapeCornerRadiusMin = 0f;
	public const float ModuleShapeCornerRadiusMax = .5f;

	public static Dictionary<string, SymbologyKind> SymbologyKinds = new()
	{
		{ "QR Code", SymbologyKind.QrCode },
		{ "Micro QR", SymbologyKind.MicroQR },
	};

	public static Dictionary<string, ECCLevel> ErrorCorrectionsQrCode = new()
	{
		{ "L, 7%", ECCLevel.L },
		{ "M, 15%", ECCLevel.M },
		{ "Q, 25%", ECCLevel.Q },
		{ "H, 30%", ECCLevel.H },
	};

	public static Dictionary<string, MicroQREccLevel> ErrorCorrectionsMicroQrCode = new()
	{
		{ "Error Detection Only (M1)", MicroQREccLevel.ErrorDetectionOnly },
		{ "L, 7%", MicroQREccLevel.L },
		{ "M, 15%", MicroQREccLevel.M },
		{ "Q, 25% (M4 only)", MicroQREccLevel.Q },
	};

	public static Dictionary<string, ModuleShape?> ModuleShapes = new()
	{
		{ "Rectangle", null },
		{ "Circle", CircleModuleShape.Default },
		{ "Rounded Rectangle", RoundedRectangleModuleShape.Default },
	};

	public static Dictionary<string, FinderPatternShape?> FinderPatternShapes = new()
	{
		{ "Auto (module shape)", null },
		{ "Rectangle", RectangleFinderPatternShape.Default },
		{ "Circle", CircleFinderPatternShape.Default },
		{ "Rounded", RoundedRectangleFinderPatternShape.Default },
		{ "Rounded + Circle", RoundedRectangleCircleFinderPatternShape.Default },
	};

	public static Dictionary<string, GradientDirection> GradientOptions = new()
	{
		{ "None", GradientDirection.None },
		{ "Gradient (Left → Right)", GradientDirection.LeftToRight },
		{ "Gradient (Top → Bottom)", GradientDirection.TopToBottom },
		{ "Gradient (Top-left → Bottom-right)", GradientDirection.TopLeftToBottomRight },
		{ "Gradient (Top-right → Bottom-left)", GradientDirection.TopRightToBottomLeft },
	};
}

