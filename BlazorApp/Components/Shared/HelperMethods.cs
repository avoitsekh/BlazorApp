namespace BlazorApp.Components.Shared;

public static class HelperMethods
{
	static readonly string[] Size = { "bytes", "KB", "MB", "GB", "TB", "PB", "EB", "ZB", "YB" };

	public static string FormatBytes(long sizeInBytes, int decimalPlaces = 1, bool showZeroDecimals = true)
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

		if (decimalPlaces > 0 && !showZeroDecimals)
		{
			var decimals = dValue - Math.Truncate(dValue);
			if (decimals == 0)
			{
				decimalPlaces = 0;
			}
		}

		return string.Format("{0:N" + decimalPlaces + "} {1}", dValue, Size[i]);
	}

	public static long KiloBytesToBytes(long sizeInKiloBytes) => sizeInKiloBytes * 1024;

	public static long MegaBytesToBytes(long sizeInMegaBytes) => sizeInMegaBytes * 1024 * 1024;

	// Creates a debounced version of Action delegate.
	// Sets a delay timer before the delegate is executed. Any subsequent delegate calls will reset the delay timer prolonging the delay.
	// Use this method when you want a delegate to be executed after a certain amount of time has passed since it was last called.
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

	// Creates a debounced version of Action delegate that takes one parameter.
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

	// Creates a throttled version of Action delegate.
	// Executes the delegate immediatelly with subsequent delay timer. Any subsequent delegate calls will be postponed until the delay timer is elapsed.
	// Use this method when you want a delegate to be executed once in a specified period of time, even if it is called multiple times during that period.
	public static Action Throttle(this Action action, int milliseconds)
	{
		bool isThrottling = false;
		bool isCalledDuringThrottling = false;

		return () =>
		{
			if (isThrottling)
			{
				isCalledDuringThrottling = true;
				return;
			}

			isThrottling = true;
			isCalledDuringThrottling = false;
			action();

			Task.Delay(milliseconds).ContinueWith(task => 
			{
				isThrottling = false;
				if (isCalledDuringThrottling)
				{
					isCalledDuringThrottling = false;
					action();
				}
			});
		};
	}

}
