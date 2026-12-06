namespace BlazorApp.Components.Pages.MortgageCalculator;

public sealed class PaymentStatistics(PaymentCollection? payments)
{
	public PaymentStatistics()
		: this(null)
	{
	}

	public double? InterestPaid;
	public double? PrincipalPaid;
	public double? ExtraPaid;
	public double? TotalPaid;
	public double? RemainingBalance;
	public DateTime? LastPaymentDate;
	public int? NumberOfPayments;
	public double? InterestSavings;

	public double? PaymentDue;
	public double? InterestAmount;
	public double? PrincipalAmount;
	public double? EffectiveAnnualRate;
	public double? YearsToPayOff;
	public double? AmortizationOffset;

	const double yearAverageDays = 365.2425D;

	public void CalculateSummary()
	{
		if (payments.HasData())
		{
			var details = payments.Details;
			var payment = payments.First();

			EffectiveAnnualRate = payment.EffectiveAnnualRate;
			PaymentDue = payment.PaymentDue;
			InterestAmount = payment.InterestAmount;
			PrincipalAmount = payment.PrincipalAmount;

			var totalDays = (payments.Last().PaymentDate - details.AdvanceDate).TotalDays;
			YearsToPayOff = Math.Round(totalDays / yearAverageDays, 1);
			AmortizationOffset = (((double)payments.Count / details.PaymentCount) - 1) * 100;
		}
	}

	public void CalculateForYear(int year)
	{
		if (year > 0)
		{
			if (payments.HasData())
			{
				var lastPayment = payments!.GetLastPaymentForYear(year);
				if (lastPayment != null)
				{
					int lastPaymentNumber = lastPayment.Number;
					LastPaymentDate = lastPayment.PaymentDate;
					RemainingBalance = lastPayment.RemainingBalance;

					var paymentsForPeriod = payments.GetPaymentsForPeriod(1, lastPaymentNumber);
					InterestPaid = Math.Round(paymentsForPeriod.Sum(x => x.InterestAmount), 2);
					PrincipalPaid = Math.Round(paymentsForPeriod.Sum(x => x.PrincipalAmount), 2);
					ExtraPaid = Math.Round(paymentsForPeriod.Sum(x => x.ExtraAmount), 2);
					TotalPaid = Math.Round(paymentsForPeriod.Sum(x => x.PaymentDueIncludingExtraAmount), 2);
					NumberOfPayments = paymentsForPeriod.Count;

					var paymentsNoExtras = payments.ExcludingExtraPayments;
					if (paymentsNoExtras.HasData())
					{
						var lastPaymentNoExtras = paymentsNoExtras!.GetLastPaymentForYear(year);
						var paymentsForPeriodNoExtras = paymentsNoExtras.GetPaymentsForPeriod(1, lastPaymentNumber);
						var interestPaidNoExtras = Math.Round(paymentsForPeriodNoExtras.Sum(x => x.InterestAmount), 2);
						InterestSavings = interestPaidNoExtras - InterestPaid;
					}
					else
					{
						InterestSavings = 0D;
					}
				}
			}
			else
			{
				InterestPaid = default;
				PrincipalPaid = default;
				ExtraPaid = default;
				TotalPaid = default;
				RemainingBalance = default;
				LastPaymentDate = default;
				NumberOfPayments = default;
				InterestSavings = default;
			}
		}
	}
}
