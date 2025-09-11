using System;
using System.Collections.Generic;
using System.Linq;

namespace EmploymentHistory.Core
{
	public class UnemploymentPeriodWithEmployer : ITimelineEvent
	{
		public DateTime StartDate { get; set; }
		public DateTime EndDate { get; set; }
		public string PreviousEmployerName { get; set; } = string.Empty;
		public List<string> AdditionalReasons { get; set; } = new List<string>();
		public double UnemploymentRateAverage { get; set; }

		public int DurationInMonths()
		{
			// Calculate the duration of the unemployment period in months.
			var months = (EndDate.Year - StartDate.Year) * 12 + EndDate.Month - StartDate.Month;
			// Subtract a month if the end day is before the start day in the same month span.
			if(EndDate.Day < StartDate.Day)
			{
				months--;
			}
			return months;
		}

		/// <summary>
		/// Creates a human-readable description of the unemployment period for timeline display.
		/// </summary>
		/// <returns>A formatted string detailing the unemployment period.</returns>
		public string GetTimelineDescription()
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
