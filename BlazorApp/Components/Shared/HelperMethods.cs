namespace BlazorApp.Components.Shared;

public static class HelperMethods
{
	static readonly string[] Size = { "bytes", "KB", "MB", "GB", "TB", "PB", "EB", "ZB", "YB" };

	public static string FormatBytes(Int64 sizeInBytes, int decimalPlaces = 1, bool showZeroDecimals = true)
	{
		int i = 0;
		decimal dValue = (decimal)sizeInBytes;

		while (Math.Round(dValue, decimalPlaces) >= 1024)
		{
			dValue /= 1024;
			i++;
		}

		dValue = Math.Round(dValue, decimalPlaces);

		if (decimalPlaces > 0 && Size[i] == Size[0])
		{
			decimalPlaces = 0;
		}

		if (!showZeroDecimals)
		{
			var decimals = dValue - Math.Truncate(dValue);
			if (decimals == 0)
			{
				decimalPlaces = 0;
			}
		}

		return string.Format("{0:N" + decimalPlaces + "} {1}", dValue, Size[i]);
	}

	public static Action Debounce(this Action action, int milliseconds)
	{
		CancellationTokenSource? lastToken = null;

		return () =>
		{
			lastToken?.Cancel();

			try
			{
				lastToken?.Dispose();
			}
			catch
			{
			}

			var token = lastToken = new CancellationTokenSource();
			Task.Delay(milliseconds).ContinueWith(task => action(), token.Token);
		};
	}

	public static Action Debounce<T>(this Action<T> action, int milliseconds, T param)
	{
		CancellationTokenSource? lastToken = null;

		return () =>
		{
			lastToken?.Cancel();

			try
			{
				lastToken?.Dispose();
			}
			catch
			{
			}

			var token = lastToken = new CancellationTokenSource();
			Task.Delay(milliseconds).ContinueWith(task => action(param), token.Token);
		};
	}
}
