using SkiaSharp.QrCode;

namespace BlazorApp.Components.Pages.QrCodeGenerator;

public sealed class QrCodeOptions
{
	public string Content { get; set; } = "Hello, World!";

	public SymbologyKind Symbology { get; set; } = SymbologyKind.QrCode;

	public int Size
	{
		get;
		set => field = Math.Clamp(value, Constants.SizeMin, Constants.SizeMax);
	} = 512;

	public ECCLevel Ecc { get; set; } = ECCLevel.H;

	public MicroQREccLevel MicroEcc { get; set; } = MicroQREccLevel.M;

	public int QuietZone
	{
		get;
		set => field = Math.Clamp(value, Constants.QuietZoneMin, Constants.QuietZoneMax);
	} = 4;

	public int Version { get; set; } = -1;
}

public enum SymbologyKind
{
	QrCode,
	MicroQR,
}

