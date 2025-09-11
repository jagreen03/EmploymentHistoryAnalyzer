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

		public string GetTimelineDescription()
		{
			var reasons = AdditionalReasons.Any() ? $"\n  - Reasons:\n    - {string.Join("\n    - ", AdditionalReasons)}" : "";
			return $"  - Between jobs at {PreviousEmployerName} and the next employer.{reasons}";
		}
	}
}
