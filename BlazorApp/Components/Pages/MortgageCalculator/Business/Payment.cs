
using static BlazorApp.Components.Pages.MortgageCalculator.MortgageDetails;
using static MudBlazor.CategoryTypes;

namespace BlazorApp.Components.Pages.MortgageCalculator;

public sealed class Payment
{
	public int Number { get; private set; }
	public DateTime PaymentDate { get; private set; }
	public int? Year { get; private set; }
	public string? AnnualInterestRateFormatted { get; private set; }
	public string? PaymentPeriod { get; private set; }
	public double InterestAmount { get; private set => field = RoundToCents(value); }
	public double PrincipalAmount { get; private set => field = RoundToCents(value); }
	public double ExtraAmount { get; private set => field = RoundToCents(value); }
	public double PaymentDue { get; set => field = RoundToCents(value); }
	public double PaymentDueIncludingExtraAmount => RoundToCents(PaymentDue + ExtraAmount);
	public double RemainingBalance { get; private set => field = RoundToCents(value); }
	public double EffectiveAnnualRate => Compound(interestRateOnPaymentDate, details.CompoundPeriod, 1) * 100;

	DateTime PreviousPaymentDate => previousPayment?.PaymentDate ?? details.AdvanceDate;
	double PreviousRemainingBalance => previousPayment?.RemainingBalance ?? details.LoanAmount;

	readonly MortgageDetails details;
	readonly Payment? previousPayment;
	readonly bool countExtraPayments;

	IReadOnlyList<Payment>? paymentListExcludingExtraPayments;
	IReadOnlyList<double>? interestRatesForPaymentPeriod;
	double interestRateOnPaymentDate;
	bool isLastPayment;
	int year;


	public Payment(MortgageDetails details, bool countExtraPayments = false)
		: this(details, countExtraPayments, null)
	{
		Calculate();
	}

	Payment(MortgageDetails details, bool countExtraPayments, Payment? previousPayment)
	{
		this.details = details;
		this.previousPayment = previousPayment;
		this.countExtraPayments = countExtraPayments;
	}

	public Payment? CreateNext()
	{
		CreatePaymentListExcludingExtraPaymentsIfNeeded();
		return new Payment(details, countExtraPayments, this) { paymentListExcludingExtraPayments = this.paymentListExcludingExtraPayments }.Calculate();
	}

	void CreatePaymentListExcludingExtraPaymentsIfNeeded()
	{
		if (countExtraPayments && paymentListExcludingExtraPayments == null && details.HasExtraPayments)
		{
			var list = new List<Payment>(details.PaymentCount);
			var payment = new Payment(details, countExtraPayments: false);

			do
			{
				list.Add(payment);
				payment = payment.CreateNext();
			}
			while (payment != null);

			paymentListExcludingExtraPayments = list;
		}
	}

	Payment? Calculate()
	{
		if (previousPayment != null && (previousPayment.Number == details.PaymentCount || previousPayment.isLastPayment))
		{
			return null;
		}

		Number = previousPayment?.Number + 1 ?? 1;
		PaymentDate = CalculatePaymentDate();

		interestRatesForPaymentPeriod = details.IsFixed 
			? [details.InterestRates.InitialRate] 
			: details.InterestRates.GetRatesForPeriod(PreviousPaymentDate, PaymentDate);
		AnnualInterestRateFormatted = string.Join(" → ", interestRatesForPaymentPeriod.Select(x => string.Format("{0}%", x)));

		PaymentPeriod = string.Format("{0:yyyy-MM-dd} → {1:yyyy-MM-dd}", PreviousPaymentDate, PaymentDate.AddDays(-1));

		PaymentDue = CalculatePaymentDue();
		InterestAmount = details.InterestAccrualMethod == InterestAccrualMethods.PerDay
				? CalculateInterestAmountAccruingDaily()
				: CalculateInterestAmount();
		PrincipalAmount = PaymentDue - InterestAmount;
		ExtraAmount = countExtraPayments ? details.ExtraPayments.GetExtraPaymentAmounts(Number) : 0D;
		RemainingBalance = PreviousRemainingBalance - PrincipalAmount - ExtraAmount;

		isLastPayment = AdjustAmountsIfLastPayment();

		year = previousPayment?.year ?? 1;
		Year = (Number % details.PaymentFrequency == 0 || isLastPayment) ? year++ : null;

		return this;
	}

	bool AdjustAmountsIfLastPayment()
	{
		var isLast = false;

		if (RemainingBalance <= 0)
		{
			ExtraAmount += RemainingBalance;
			if (ExtraAmount < 0)
			{
				PrincipalAmount += ExtraAmount;
				ExtraAmount = 0;
			}
			isLast = true;
		}
		else if (Number == details.PaymentCount && RemainingBalance > 0 && !details.IsVRM)
		{
			PrincipalAmount += RemainingBalance;
			isLast = true;
		}

		if (isLast)
		{
			PaymentDue = InterestAmount + PrincipalAmount;
			RemainingBalance = 0;
		}

		return isLast;
	}

	static double RoundToCents(double amount) => Math.Round(amount, 2);

	#region Interest Amount

	double CalculateInterestAmount()
	{
		bool paymentPeriodHasInterestRateChange = interestRatesForPaymentPeriod!.Count > 1;

		return paymentPeriodHasInterestRateChange
			? CalculateInterestAmountAccruingDaily()
			: PreviousRemainingBalance * GetEffectiveAnnualRatePerPayment(interestRatesForPaymentPeriod[0]);
	}

	double CalculateInterestAmountAccruingDaily()
	{
		var result = 0D;

		for (var day = PreviousPaymentDate.Date; day.Date < PaymentDate.Date; day = day.AddDays(1))
		{
			var interestRateForDay = details.InterestRates.GetRate(day);
			result += PreviousRemainingBalance * GetEffectiveAnnualRatePerDay(interestRateForDay, day);
		}

		return result;
	}

	double GetEffectiveAnnualRatePerPayment(double contractRate)
	{
		return Compound(contractRate, details.CompoundPeriod, details.PaymentFrequency);
	}

	double GetEffectiveAnnualRatePerDay(double contractRate, DateTime date)
	{
		var daysInYear = 365;

		if (details.FiscalYear == FiscalYears._365or366)
		{
			var isLeapYear = DateTime.IsLeapYear(date.Year);
			daysInYear = isLeapYear ? 366 : 365;
		}
		else if (details.FiscalYear == FiscalYears._360)
		{
			daysInYear = 360;
		}

		return Compound(contractRate, details.CompoundPeriod, daysInYear);
	}

	static double Compound(double contractRate, double compoundPeriod, int denominator)
	{
		double rate = Math.Round(contractRate / 100, 4);
		return compoundPeriod == 0D ? rate / denominator : Math.Pow(1D + rate / compoundPeriod, compoundPeriod / denominator) - 1;
	}

	#endregion

	#region Payment Date

	DateTime CalculatePaymentDate()
	{
		var result = DateTime.MinValue;
		var fpdate = details.AdvanceDate;
		var anchor = fpdate.Day;
		var previousDate = PreviousPaymentDate;
		var currentPaymentNumber = Number;

		switch (details.PaymentFrequency)
		{
			case 12:
				result = GetAnchorDate(previousDate.AddMonths(1), anchor);
				break;

			case 24:
				if (++currentPaymentNumber % 2 == 0)
				{
					result = anchor >= 15 ? GetAnchorDate(previousDate.AddMonths(1), fpdate.AddDays(-14).Day) : previousDate.AddDays(14);
				}
				else
				{
					result = GetAnchorDate(anchor >= 15 ? previousDate : previousDate.AddMonths(1), anchor);
				}
				break;

			case 52:
				result = previousDate.AddDays(7);
				break;

			case 26:
				result = previousDate.AddDays(14);
				break;
		}

		return result;
	}

	static DateTime GetAnchorDate(DateTime date, int day) 
		=> new(date.Year, date.Month, Math.Min(day, DateTime.DaysInMonth(date.Year, date.Month)));

	#endregion

	#region Payment Due

	double CalculatePaymentDue()
	{
		double result = 0D;

		if (previousPayment == null)
		{
			interestRateOnPaymentDate = details.InterestRates.InitialRate;
			result = PMT(interestRateOnPaymentDate, details.PaymentCount, PreviousRemainingBalance);
		}
		else
		{
			interestRateOnPaymentDate = details.IsFixed ? previousPayment.interestRateOnPaymentDate : details.InterestRates.GetRate(PaymentDate);

			if (details.IsFixed || details.IsVRM || interestRateOnPaymentDate == previousPayment.interestRateOnPaymentDate)
			{
				result = previousPayment.PaymentDue;
			}
			else
			{
				var calculateAgainstBalance = countExtraPayments && paymentListExcludingExtraPayments?.Count > 0
						? paymentListExcludingExtraPayments[Number - 1].RemainingBalance
						: previousPayment.RemainingBalance;
				result = PMT(interestRateOnPaymentDate, details.PaymentCount - Number, calculateAgainstBalance);
			}
		}

		return result;
	}

	double PMT(double contractRate, int paymentCount, double balance)
	{
		double rate = GetEffectiveAnnualRatePerPayment(contractRate);
		var denominator = Math.Pow(1 + rate, paymentCount) - 1;

		return Math.Round((rate + (rate / denominator)) * balance, 2);
	}

	#endregion

}
