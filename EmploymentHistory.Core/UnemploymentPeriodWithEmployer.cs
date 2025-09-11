using System;
using System.Collections.Generic;
using System.Linq;

namespace EmploymentHistory.Core
{
	public class UnemploymentPeriodWithEmployer : EmploymentPeriod, ITimelineEvent
	{
		public string PreviousEmployerName { get; set; } = string.Empty;
		public List<string> AdditionalReasons { get; set; } = new List<string>();
		public double UnemploymentRateAverage { get; set; }

		// This constructor takes the required start and end dates and passes them to the base class.
		public UnemploymentPeriodWithEmployer(DateTime startDate, DateTime endDate)
			: base(startDate, endDate)
		{
		}

		// Ensure you also have a parameterless constructor if needed, or if this is the only constructor,
		// you must use it wherever you instantiate UnemploymentPeriodWithEmployer.
		public UnemploymentPeriodWithEmployer() : base(DateTime.MinValue, DateTime.MaxValue) { }

		/// <summary>
		/// Creates a human-readable description of the unemployment period for timeline display.
		/// </summary>
		/// <returns>A formatted string detailing the unemployment period.</returns>
		string ITimelineEvent.GetTimelineDescription()
		{
			return $"[GAP] Unemployment Period (After: {PreviousEmployerName})";
		}

		public string GetFormattedConsoleDescription()
		{
			var reasons = AdditionalReasons.Any()
				? $"\n        Additional Reasons:\n            - {string.Join("\n            - ", AdditionalReasons)}"
				: "";

			var previousEmployer = !string.IsNullOrEmpty(PreviousEmployerName)
				? $"\n        Previous Employer: {PreviousEmployerName}"
				: "";

			var unemploymentRate = UnemploymentRateAverage > 0
				? $"\n        Average Unemployment Rate: {UnemploymentRateAverage:F1}%"
				: "";

			return $"  [GAP] Unemployment Period\n" +
				   $"        Time Frame: {StartDate:d} To: {EndDate:d}\n" +
				   $"        Duration: {DurationInMonths()} months" +
				   $"{previousEmployer}" +
				   $"{unemploymentRate}" +
				   $"{reasons}";
		}
	}
}
