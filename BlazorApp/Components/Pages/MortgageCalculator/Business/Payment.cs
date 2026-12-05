
using static BlazorApp.Components.Pages.MortgageCalculator.MortgageDetails;

namespace BlazorApp.Components.Pages.MortgageCalculator;

public sealed class Payment
{
	public int Number { get; private set; }
	public DateTime PaymentDate { get; private set; }
	public int? Year { get; private set; }
	public string? Interest { get; private set; }
	public string? PaymentPeriod { get; private set; }
	public double InterestAmount { get; private set => field = RoundToCents(value); }
	public double PrincipalAmount { get; private set => field = RoundToCents(value); }
	public double ExtraAmount { get; private set => field = RoundToCents(value); }
	public double PaymentAmount { get; private set => field = RoundToCents(value); }
	public double Balance { get; private set => field = RoundToCents(value); }

	readonly MortgageDetails Details;
	readonly Payment? previousPayment;
	readonly PaymentCollection? Parent;
	readonly bool countExtraPayments;

	double currentRate;
	double CurrentPaymentAmount { get; set => field = RoundToCents(value); }
	bool isLastPayment;
	int year;

	public Payment(MortgageDetails details, PaymentCollection? parent = null, bool countExtraPayments = false)
		: this(details, null, parent, countExtraPayments)
	{
		Calculate();
	}

	Payment(MortgageDetails details, Payment? previousPayment = null, PaymentCollection? parent = null, bool countExtraPayments = false)
	{
		this.Details = details;
		this.previousPayment = previousPayment;
		Parent = parent;
		this.countExtraPayments = countExtraPayments;
	}

	public Payment? CreateNext(bool? countExtraPaymentsOverride = null)
	{
		return new Payment(Details, this, Parent, countExtraPayments: countExtraPaymentsOverride ?? countExtraPayments).Calculate();
	}

	public Payment? Calculate()
	{
		if (previousPayment != null && (previousPayment.Number == Details.PaymentCount || previousPayment.isLastPayment))
		{
			return null;
		}

		Number = previousPayment?.Number + 1 ?? 1;
		PaymentDate = GetNextPaymentDate(previousPayment?.PaymentDate ?? Details.AdvanceDate, Number);

		if (previousPayment == null)
		{
			currentRate = Details.InterestRates.InitialRate;
			CurrentPaymentAmount = CalculatePaymentAmount(currentRate, Details.PaymentCount, previousPayment?.Balance ?? Details.LoanAmount);
		}
		else
		{
			if (Details.IsFixed)
			{
				CurrentPaymentAmount = previousPayment.CurrentPaymentAmount;
			}
			else
			{
				currentRate = Details.InterestRates.GetRate(PaymentDate);

				if (currentRate != previousPayment.currentRate && Details.IsARM)
				{
					if (countExtraPayments && (Parent?.WithNoExtraPayments.HasData() ?? false))
					{
						CurrentPaymentAmount = CalculatePaymentAmount(currentRate, Details.PaymentCount - Number, Parent.WithNoExtraPayments[Number - 1].Balance);

						//var paymentCount111 = 1;
						//Payment? ppp = previousPayment;
						//for (int i = ppp.Number + 1; i <= Details.PaymentCount; i++)
						//{
						//	ppp = ppp.CreateNext(false);
						//	if (ppp == null)
						//	{
						//		paymentCount111 = i;
						//		break;
						//	}
						//}
						//CurrentPaymentAmount = CalculatePaymentAmount(currentRate, paymentCount111, previousPayment.Balance);

					}
					else
					{
						// previousPayment.Balance instead of old logic's balance?
						CurrentPaymentAmount = CalculatePaymentAmount(currentRate, Details.PaymentCount - Number, previousPayment.Balance);
					}
				}
				else
				{
					CurrentPaymentAmount = previousPayment.CurrentPaymentAmount;
				}
			}
		}
		
		InterestAmount = CalculateInterestAmount(previousPayment?.PaymentDate ?? Details.AdvanceDate, PaymentDate, previousPayment?.Balance ?? Details.LoanAmount);
		PrincipalAmount = CurrentPaymentAmount - InterestAmount;

		ExtraAmount = countExtraPayments ? Details.ExtraPayments.GetExtraPaymentAmounts(Number) : 0D;
		Balance = (previousPayment?.Balance ?? Details.LoanAmount) - PrincipalAmount - ExtraAmount;


		if (Balance <= 0)
		{
			ExtraAmount += Balance;
			if (ExtraAmount < 0)
			{
				PrincipalAmount += ExtraAmount;
				ExtraAmount = 0;
			}
			CurrentPaymentAmount = InterestAmount + PrincipalAmount;
			Balance = 0;
			isLastPayment = true;
		}
		else if (Number == Details.PaymentCount && Balance > 0 && !Details.IsVRM)
		{
			PrincipalAmount += Balance;
			CurrentPaymentAmount = InterestAmount + PrincipalAmount;
			Balance = 0;
		}

		double[] ratesForPeriod = Details.IsFixed ? [Details.InterestRates.InitialRate] : Details.InterestRates.GetRatesForPeriod(previousPayment?.PaymentDate ?? Details.AdvanceDate, PaymentDate);
		Interest = string.Join(" → ", ratesForPeriod.Select(x => string.Format("{0}%", x)));

		PaymentPeriod = string.Format("{0:yyyy-MM-dd} → {1:yyyy-MM-dd}", previousPayment?.PaymentDate ?? Details.AdvanceDate, PaymentDate.AddDays(-1));

		year = previousPayment?.year ?? 1;
		Year = (Number % Details.PaymentFrequency == 0 || isLastPayment) ? year++ : null;
		PaymentAmount = CurrentPaymentAmount + ExtraAmount;

		return this;
	}

#region Interest Amount

	double CalculateInterestAmount(DateTime from, DateTime to, double balance)
	{
		return Details.InterestAccrualMethod == InterestAccrualMethods.PerDay
				? CalculateInterestAmountForPeriod(from, to, balance)
				: CalculateInterestAmountForPayment(from, to, balance);
	}

	double CalculateInterestAmountForPeriod(DateTime from, DateTime to, double balance)
	{
		var result = 0D;

		for (var day = from.Date; day.Date < to.Date; day = day.AddDays(1))
		{
			var interestRateForDay = Details.InterestRates.GetRate(day);
			result += balance * GetEffectiveAnnualRatePerDay(interestRateForDay, day);
		}

		return result;
	}

	double CalculateInterestAmountForPayment(DateTime from, DateTime to, double balance)
	{
		double result = 0D;
		double[] ratesForPeriod = Details.InterestRates.GetRatesForPeriod(from, to);

		if (ratesForPeriod.Length == 1)
		{
			double ratePerPayment = GetEffectiveAnnualRatePerPayment(ratesForPeriod[0]);
			result = balance * ratePerPayment;
		}
		else
		{
			result = CalculateInterestAmountForPeriod(from, to, balance);
		}

		return result;
	}

	double GetEffectiveAnnualRatePerPayment(double contractRate)
	{
		return Compound(contractRate, Details.CompoundPeriod, Details.PaymentFrequency);
	}

	double GetEffectiveAnnualRatePerDay(double contractRate, DateTime date)
	{
		var daysInYear = 365;

		if (Details.FiscalYear == FiscalYears._365or366)
		{
			var isLeapYear = DateTime.IsLeapYear(date.Year);
			daysInYear = isLeapYear ? 366 : 365;
		}
		else if (Details.FiscalYear == FiscalYears._360)
		{
			daysInYear = 360;
		}

		return Compound(contractRate, Details.CompoundPeriod, daysInYear);
	}

	public static double GetEffectiveAnnualRate(double contractRate, int compoundPeriod)
	{
		return Compound(contractRate, compoundPeriod, 1);
	}

	static double Compound(double contractRate, double compoundPeriod, int denominator)
	{
		var rate = contractRate / 100;
		return compoundPeriod == 0D
			? rate / denominator
			: Math.Pow(1D + rate / compoundPeriod, compoundPeriod / denominator) - 1;
	}

#endregion

#region Payment Date

	DateTime GetNextPaymentDate(DateTime currentDate, int currentPaymentNumber)
	{
		var result = DateTime.MinValue;
		var fpdate = Details.AdvanceDate;
		var anchor = fpdate.Day;

		switch (Details.PaymentFrequency)
		{
			case 12:
				result = GetAnchorDate(currentDate.AddMonths(1), anchor);
				break;

			case 24:
				if (++currentPaymentNumber % 2 == 0)
				{
					result = anchor >= 15 ? GetAnchorDate(currentDate.AddMonths(1), fpdate.AddDays(-14).Day) : currentDate.AddDays(14);
				}
				else
				{
					result = GetAnchorDate(anchor >= 15 ? currentDate : currentDate.AddMonths(1), anchor);
				}
				break;

			case 52:
				result = currentDate.AddDays(7);
				break;

			case 26:
				result = currentDate.AddDays(14);
				break;
		}

		return result;
	}

	DateTime GetAnchorDate(DateTime date, int day)
	{
		return new DateTime(date.Year, date.Month, Math.Min(day, DateTime.DaysInMonth(date.Year, date.Month)));
	}

	#endregion

#region Payment Amount

	double CalculatePaymentAmount(double interestRate, int paymentCount, double balance)
	{
		double ratePerPayment = GetEffectiveAnnualRatePerPayment(interestRate);
		return PMT(ratePerPayment, paymentCount, balance);
	}

	double PMT(double rate, int numberOfPayments, double loanAmount)
	{
		var denominator = Math.Pow(1 + rate, numberOfPayments) - 1;
		return Math.Round((rate + (rate / denominator)) * loanAmount, 2);
	}

	#endregion

	double RoundToCents(double amount) => Math.Round(amount, 2);

}
