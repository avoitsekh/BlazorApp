using SkiaSharp;
using SkiaSharp.QrCode;
using SkiaSharp.QrCode.Image;

namespace BlazorApp.Components.Pages.QrCodeGenerator;

public sealed class QrCodeImageFactory
{
	public readonly bool IsPreview;
	public readonly QrCodeOptions Options;
	public readonly QrCodeStyling Styling;

	public QrCodeImageFactory(QrCodeOptions options, QrCodeStyling styling, bool isPreview = false)
	{
		ArgumentNullException.ThrowIfNull(options);
		ArgumentNullException.ThrowIfNull(styling);
		Options = options;
		Styling = styling;
		IsPreview = isPreview;
	}

	public string ToSvgString(bool removeXmlDeclaration = false)
	{
		using var ms = new MemoryStream();
		BuildImage(ms, inSvg: true);
		ms.Position = 0;

		using var sr = new StreamReader(ms);
		var result = sr.ReadToEnd();

		return removeXmlDeclaration ? result.Substring(result.IndexOf("<svg ")) : result;
	}

	public byte[] ToSvgBytes()
	{
		using var ms = new MemoryStream();
		BuildImage(ms, inSvg: true);

		return ms.ToArray();
	}

	public byte[] ToPngBytes()
	{
		using var ms = new MemoryStream();
		BuildImage(ms);

		return ms.ToArray();
	}

	void BuildImage(Stream stream, bool inSvg = false)
	{
		if (Options.Symbology == SymbologyKind.QrCode)
		{
			BuildQrCodeImage(stream, inSvg);
		}
		else
		{
			BuildMicroQrCodeImage(stream, inSvg);
		}
	}

	void BuildQrCodeImage(Stream stream, bool inSvg = false)
	{
		var qrCodeData = QRCodeGenerator.CreateQrCode(Options.Content.AsSpan(), Options.Ecc,
			requestedVersion: Options.Version, quietZoneSize: Options.QuietZone);

		var builder = new QRCodeImageBuilder(qrCodeData)
			.WithSize(ImageSize, ImageSize)
			.WithFinderPatternShape(Styling.FinderPatternShape)
			.WithModuleShape(ModuleShape, Styling.ModuleSizePercent)
			.WithColors(Styling.SKModuleColor1, Styling.TransparentBackground ? SKColors.Transparent : SKColors.White)
			.WithGradient(Styling.Gradient);

		if (inSvg)
		{
			builder.SaveToSvg(stream);
		}
		else
		{
			builder.SaveTo(stream);
		}
	}

	void BuildMicroQrCodeImage(Stream stream, bool inSvg = false)
	{
		var microQrCodeData = MicroQRCodeGenerator.CreateMicroQRCode(Options.Content.AsSpan(), Options.MicroEcc,
			Options.Version is >= 1 and <= 4 ? (MicroQRVersion)Options.Version : null, Options.QuietZone);

		var builder = new MicroQRCodeImageBuilder(microQrCodeData)
			.WithSize(ImageSize, ImageSize)
			.WithModuleShape(ModuleShape, Styling.ModuleSizePercent)
			.WithColors(Styling.SKModuleColor1, Styling.TransparentBackground ? SKColors.Transparent : SKColors.White)
			.WithGradient(Styling.Gradient);

		if (inSvg)
		{
			builder.SaveToSvg(stream);
		}
		else
		{
			builder.SaveTo(stream);
		}
	}

	int ImageSize => IsPreview ? Constants.PreviewImageSize : Options.Size;

	ModuleShape ModuleShape => Styling.ModuleShape is RoundedRectangleModuleShape 
		? new RoundedRectangleModuleShape(Styling.ModuleShapeCornerRadius) : Styling.ModuleShape;
}
