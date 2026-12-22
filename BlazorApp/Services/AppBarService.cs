namespace BlazorApp.Services;

class AppBarService
{
	public event EventHandler? ValueChanged;

	public string? Title
	{
		get;
		set
		{
			if (field != value)
			{
				field = value;
				OnValueChanged();
			}
		}
	}

	public bool FabMenuOpened
	{
		get;
		set
		{
			if (field != value)
			{
				field = value;
				OnValueChanged();
			}
		}
	}

	void OnValueChanged()
	{
		ValueChanged?.Invoke(this, EventArgs.Empty);
	}
}
