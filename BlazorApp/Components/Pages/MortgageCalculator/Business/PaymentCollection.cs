using static BlazorApp.Components.Pages.MortgageCalculator.MortgageDetails;

namespace BlazorApp.Components.Pages.MortgageCalculator;

public sealed class PaymentCollection : List<Payment>
{
	public readonly MortgageDetails Details;

	public bool HasExtraPayments => this.Any(x => x.ExtraAmount > 0D);

	public PaymentCollection? WithNoExtraPayments { get; private set; }

	PaymentCollection(MortgageDetails settings)
		: base(settings.PaymentCount)
	{
		Details = settings;
	}

	public static PaymentCollection Create(MortgageDetails details)
	{
		var result = new PaymentCollection(details);
		if (details.HasExtraPayments)
		{
			result.WithNoExtraPayments = new PaymentCollection(details);
			result.WithNoExtraPayments.CalculateAmortizationSchedule(false);
			result.CalculateAmortizationSchedule(true);
		}
		else
		{
			result.CalculateAmortizationSchedule(false);
		}
		return result;
	}

	void CalculateAmortizationSchedule(bool countExtraPayments)
	{
		var payment = new Payment(Details, parent: this, countExtraPayments: countExtraPayments);
		Add(payment);
		while ((payment = payment.CreateNext()) != null)
		{
			Add(payment);
		}
	}

	public Payment? GetLastPaymentForYear(int year)
	{
		return this.FirstOrDefault(x => x.Year.HasValue && x.Year.Value == year);
	}

	public List<Payment> GetAllPaymentsForPeriod(int fromPayment, int toPayment)
	{
		return this.Where(x => x.Number >= fromPayment && x.Number <= toPayment).ToList();
	}

}

public static class PaymentCollectionExtensionMethods
{
	public static bool HasData(this PaymentCollection? value)
	{
		return value != null && value.Count > 0;
	}
}
