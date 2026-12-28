using BlazorApp.Components.Shared;
using SkiaSharp;
using SkiaSharp.QrCode;
using SkiaSharp.QrCode.Image;
using System.Buffers;
using System.Text;

namespace BlazorApp.Components.Pages.QrCodeGenerator;

public sealed class QrCodeImageFactory
{
	public readonly bool IsPreview;
	public readonly QrCodeOptions Options;
	public readonly QrCodeStyling Styling;

	readonly ArrayBufferWriter<byte> buffer;

	int ImageSize => IsPreview ? Constants.PreviewImageSize : Options.Size;

	ModuleShape? ModuleShape => Styling.ModuleShape is RoundedRectangleModuleShape
		? new RoundedRectangleModuleShape(Styling.ModuleShapeCornerRadius) : Styling.ModuleShape;

	public QrCodeImageFactory(QrCodeOptions options, QrCodeStyling styling, bool isPreview = false)
	{
		ArgumentNullException.ThrowIfNull(options);
		ArgumentNullException.ThrowIfNull(styling);
		Options = options;
		Styling = styling;
		IsPreview = isPreview;

		buffer = new ArrayBufferWriter<byte>((int)HelperMethods.MegaBytesToBytes(2));
	}

	public string ToSvgString(bool removeXmlDeclaration = false)
	{
		var bytes = BuildImage(inSvg: true);
		var result = Encoding.UTF8.GetString(bytes);

		return removeXmlDeclaration ? result.Substring(result.IndexOf("<svg ")) : result;
	}

	public byte[] ToSvgBytes()
	{
		return BuildImage(inSvg: true).ToArray();
	}

	public byte[] ToPngBytes()
	{
		return BuildImage().ToArray();
	}

	ReadOnlySpan<byte> BuildImage(bool inSvg = false)
	{
		return Options.Symbology == SymbologyKind.QrCode ? BuildQrCodeImage(inSvg) : BuildMicroQrCodeImage(inSvg);
	}

	ReadOnlySpan<byte> BuildQrCodeImage(bool inSvg = false)
	{
		var qrCodeData = QRCodeGenerator.CreateQrCode(Options.Content.AsSpan(), Options.Ecc,
			requestedVersion: Options.Version, quietZoneSize: Options.QuietZone);

		var builder = new QRCodeImageBuilder(qrCodeData)
			.WithSize(ImageSize, ImageSize)
			.WithFinderPatternShape(Styling.FinderPatternShape)
			.WithModuleShape(ModuleShape, Styling.ModuleSizePercent)
			.WithColors(Styling.SKModuleColor1, Styling.TransparentBackground ? SKColors.Transparent : SKColors.White)
			.WithGradient(Styling.Gradient);

		buffer.Clear();

		if (inSvg)
		{
			builder.SaveToSvg(buffer);
		}
		else
		{
			builder.SaveTo(buffer);
		}

		return buffer.WrittenSpan;
	}

	ReadOnlySpan<byte> BuildMicroQrCodeImage(bool inSvg = false)
	{
		var microQrCodeData = MicroQRCodeGenerator.CreateMicroQRCode(Options.Content.AsSpan(), Options.MicroEcc,
			Options.Version is >= 1 and <= 4 ? (MicroQRVersion)Options.Version : null, Options.QuietZone);

		var builder = new MicroQRCodeImageBuilder(microQrCodeData)
			.WithSize(ImageSize, ImageSize)
			.WithModuleShape(ModuleShape, Styling.ModuleSizePercent)
			.WithColors(Styling.SKModuleColor1, Styling.TransparentBackground ? SKColors.Transparent : SKColors.White)
			.WithGradient(Styling.Gradient);

		buffer.Clear();

		if (inSvg)
		{
			builder.SaveToSvg(buffer);
		}
		else
		{
			builder.SaveTo(buffer);
		}

		return buffer.WrittenSpan;
	}

}
