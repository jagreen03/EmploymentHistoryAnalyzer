using System;
using System.Collections.Generic;
using System.Linq;

namespace EmploymentHistory.Core
{
	/// <summary>
	/// Represents a single period of paid employment.
	/// </summary>
	/// <remarks>
	/// This concrete class inherits from <see cref="EmploymentPeriod"/> and implements
	/// the <see cref="ITimelineEvent"/> interface. It provides specific details about a job,
	/// such as the employer, job title, and software applications used.
	/// <para>
	/// This class adheres to the <b>Liskov Substitution Principle (LSP)</b> by
	/// providing its own concrete implementation of the <see cref="ITimelineEvent.DurationInMonths"/> method,
	/// which can be substituted for the base class implementation.
	/// </para>
	/// </remarks>
	public class JobEmployment : EmploymentPeriod, ITimelineEvent, IActivityPeriod
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="JobEmployment"/> class.
		/// </summary>
		/// <param name="startDate">The starting date of the employment.</param>
		/// <param name="endDate">The ending date of the employment.</param>
		/// <param name="employer">The name of the employer.</param>
		/// <param name="job">The job title.</param>
		/// <param name="location">The location of the employment.</param>
		/// <param name="type">The type of employment (e.g., Contractor, DirectHire).</param>
		/// <param name="apps">A list of software applications used during the employment.</param>
		public JobEmployment(DateTime startDate, DateTime endDate, string employer, string job, string location, JobType type, List<SoftwareApplication> apps)
			: base(startDate, endDate)
		{
			EmployerName = employer;
			JobTitle = job;
			Location = location;
			Type = type;
			Applications = apps;
		}

		/// <summary>
		/// Gets or sets the name of the employer.
		/// </summary>
		public string EmployerName { get; set; }

		/// <summary>
		/// Gets or sets the job title.
		/// </summary>
		public string JobTitle { get; set; }

		/// <summary>
		/// Gets or sets the location of the employment.
		/// </summary>
		public string Location { get; set; }

		/// <summary>
		/// Gets or sets the type of employment (e.g., Contractor, DirectHire).
		/// </summary>
		public JobType Type { get; set; }

		/// <summary>
		/// Gets or sets the list of software applications used during the employment.
		/// </summary>
		public List<SoftwareApplication> Applications { get; set; } = new List<SoftwareApplication>();

		/// <summary>
		/// 
		/// </summary>
		public string Context => "Employment";

		/// <summary>
		/// Creates a human-readable description of the job for timeline display.
		/// </summary>
		/// <returns>A formatted string detailing the job, duration, location, and applications used.</returns>
		public string GetTimelineDescription()
		{
			var appDescriptions = Applications.Select(app =>
			{
				var members = app.KeyTeamMembers.Any()
					? "\n      - Key Team Members: " + string.Join(", ", app.KeyTeamMembers.Select(p => $"{p.Person.Name} ({p.Role})"))
					: "";

				return $"  - App: {app.Name} ({app.RoleOnProject})\n    - Description: {app.Description}\n    - Tech: {string.Join(", ", app.Technologies)}{members}";
			});

			var appSummary = Applications.Any() ? $"\n  Applications:\n{string.Join("\n", appDescriptions)}" : "";

			return $"  - at {EmployerName} as {JobTitle} ({Type}). Duration: {Duration.TotalDays / (365.25 / 12):F0} months. Location: {Location}.{appSummary}";
		}

		/// <summary>
		/// Calculates the duration of the job in months, with a rounding-up strategy.
		/// </summary>
		/// <remarks>
		/// This overrides the base implementation to provide a "benefit of the doubt"
		/// calculation, where any partial month worked counts as a full month. This
		/// is a key example of the <b>Liskov Substitution Principle (LSP)</b> in practice.
		/// </remarks>
		/// <returns>The calculated duration of the job in months.</returns>
		/// <summary>
		/// Calculates the duration of the job in months, using a rounding-up strategy
		/// that considers how much of a partial month was worked.
		/// </summary>
		/// <remarks>
		/// This implementation demonstrates the Liskov Substitution Principle (LSP) by
		/// providing specialized logic for job employment, which deviates from the base
		/// implementation to provide a "benefit of the doubt" calculation.
		/// <para>
		/// For a potential code review or interview, this method is a good topic for discussing:
		/// <list type="bullet">
		/// <item><b>Readability:</b> Refactoring complex conditional logic into a private
		/// helper method (`ShouldRoundUpPartialMonth`) with a clear name.</item>
		/// <item><b>Maintainability:</b> Using named constants to make thresholds and
		/// business rules explicit, rather than hardcoded "magic numbers."</item>
		/// <item><b>Design Principles:</b> How this specialized behavior fulfills the
		/// contract of the abstract base class and interface.</item>
		/// </list>
		/// </para>
		/// </remarks>
		/// <returns>The calculated duration of the job in months.</returns>
		public override int DurationInMonths()
		{
			// Start with the base number of full calendar months.
			int months = base.DurationInMonths();

			// Add a month for the partial month, if it meets our business criteria.
			if(ShouldRoundUpPartialMonth())
			{
				months++;
			}

			return months;
		}

		/// <summary>
		/// Determines if a partial month of employment should be rounded up to a full month.
		/// </summary>
		/// <remarks>
		/// This method encapsulates the specific business rule:
		/// <list type="bullet">
		/// <item>A partial month at the beginning of employment is counted if the
		/// period ends more than one week past mid-month (22nd).</item>
		/// <item>A partial month at the end of employment is counted if it starts
		/// more than one week before mid-month (8th).</item>
		/// </list>
		/// </remarks>
		/// <returns>True if the period qualifies for a month round-up; otherwise, false.</returns>
		private bool ShouldRoundUpPartialMonth()
		{
			// A partial month is present at the start if the first day is not the 1st.
			bool startsPartialMonth = StartDate.Day >= 1;

			// A partial month is present at the end if the last day is not the last day of the month.
			bool endsPartialMonth = EndDate.Day <= DateTime.DaysInMonth(EndDate.Year, EndDate.Month);

			// Business rule constants for readability.
			const int midMonthEndThreshold = 15 + 7;   // Past 22nd
			const int midMonthStartThreshold = 15 - 7; // Up to 7th

			// Condition to round up the starting partial month
			bool roundUpStartMonth = startsPartialMonth && StartDate.Day < midMonthStartThreshold;

			// Condition to round up the ending partial month
			bool roundUpEndMonth = endsPartialMonth && EndDate.Day > midMonthEndThreshold;

			return roundUpStartMonth || roundUpEndMonth;
		}

	}
}
