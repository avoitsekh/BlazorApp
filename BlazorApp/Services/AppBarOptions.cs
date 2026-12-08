namespace BlazorApp.Services;

class AppBarOptions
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
	} = false;

	void OnValueChanged()
	{
		ValueChanged?.Invoke(this, EventArgs.Empty);
	}
}
