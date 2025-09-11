using System;
using System.Collections.Generic;
using System.Linq;

namespace EmploymentHistory.Core
{
	// Concrete class for an employment period (a job)
	public class JobPeriod : EmploymentPeriod, ITimelineEvent
	{
		// Add job-specific properties
		public string Company { get; set; } = string.Empty;
		public string Position { get; set; } = string.Empty;
		public string Location { get; set; } = string.Empty;
		public List<string> Applications { get; set; } = new List<string>();

		// Call the base constructor
		public JobPeriod(DateTime startDate, DateTime endDate)
			: base(startDate, endDate)
		{
		}

		// Explicit interface implementation for a simple timeline description.
		string ITimelineEvent.GetTimelineDescription()
		{
			return $"[JOB] {Company}: {Position}";
		}

		// A separate public method for generating the detailed console output.
		public string GetFormattedConsoleDescription()
		{
			var applications = Applications.Any()
				? $"\n        Applications:\n                - {string.Join("\n                - ", Applications)}"
				: "";

			return $"  [JOB] {Company}: {Position}\n" +
				   $"        Worked From: {StartDate:M/d/yyyy} To: {EndDate:M/d/yyyy}\n" +
				   $"        Location: {Location}\n" +
				   $"        Duration: {DurationInMonths()} months" +
				   $"{applications}";
		}
	}
}
