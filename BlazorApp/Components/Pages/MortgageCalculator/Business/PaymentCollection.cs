using System.Collections;

namespace BlazorApp.Components.Pages.MortgageCalculator;

public sealed class PaymentCollection : IReadOnlyList<Payment>
{
	public readonly MortgageDetails Details;
	readonly List<Payment> payments;

	public PaymentCollection? ExcludingExtraPayments { get; private set; }

	PaymentCollection(MortgageDetails details)
	{
		Details = details;
		payments = new(details.PaymentCount);
	}

	public static PaymentCollection Create(MortgageDetails details)
	{
		var result = new PaymentCollection(details);

		if (details.HasExtraPayments)
		{
			var list = new PaymentCollection(details);
			list.Populate(countExtraPayments: !details.HasExtraPayments);
			result.ExcludingExtraPayments = list;
		}

		result.Populate(countExtraPayments: details.HasExtraPayments);
		return result;
	}

	void Populate(bool countExtraPayments)
	{
		var payment = new Payment(Details, countExtraPayments: countExtraPayments);

		do
		{
			payments.Add(payment);
			payment = payment.CreateNext();
		}
		while (payment != null);
	}

	public Payment? GetLastPaymentForYear(int year)
	{
		return this.FirstOrDefault(x => x.Year.HasValue && x.Year.Value == year);
	}

	public List<Payment> GetPaymentsForPeriod(int fromPayment, int toPayment)
	{
		return this.Where(x => x.Number >= fromPayment && x.Number <= toPayment).ToList();
	}

	#region IReadOnlyList

	public int Count => payments.Count;
	public Payment this[int index] => payments[index];

	public IEnumerator<Payment> GetEnumerator()
	{
		return payments.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable)payments).GetEnumerator();
	}

	#endregion
}

public static class PaymentCollectionExtensionMethods
{
	public static bool HasData(this PaymentCollection? value)
	{
		return value != null && value.Count > 0;
	}
}
