using System.Web;

namespace BlazorApp.Components.Pages.GuidGenerator;

public class GuidFactory
{
	public int GuidsToGenerate { get; set; } = 50;
	
	readonly GuidFormat format;

	public GuidFactory(GuidFormat format)
	{
		this.format = format;
	}

	public LinkedList<string> Generate()
	{
		var result = new LinkedList<string>();

		for (int i = 0; i < GuidsToGenerate; i++)
		{
			result.AddLast(CreateGuidFormatted());
		}

		return result;
	}

	string CreateGuidFormatted()
	{
		string result;
		Guid newGuid = Guid.NewGuid();

		if (format.Base64)
		{
			result = Convert.ToBase64String(newGuid.ToByteArray());

			if (format.UrlEncode)
			{
				result = HttpUtility.UrlEncode(result);
			}
		}
		else
		{
			result = newGuid.ToString();

			if (!format.Hyphens)
			{
				result = result.Replace("-", string.Empty);
			}

			if (format.CurlyBraces)
			{
				result = "{" + result + "}";
			}

			if (format.Uppercase)
			{
				result = result.ToUpper();
			}
		}

		if (format.Quotes)
		{
			result = "'" + result + "'";
		}
		else if (format.DoubleQuotes)
		{
			result = "\"" + result + "\"";
		}

		if (format.Commas)
		{
			result = result + ", ";
		}

		return result;
	}
}
