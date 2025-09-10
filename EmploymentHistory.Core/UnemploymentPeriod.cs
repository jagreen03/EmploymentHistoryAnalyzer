using System;
using System.Collections.Generic;

namespace EmploymentHistory.Core
{
	/// <summary>
	/// Represents a period of unemployment.
	/// </summary>
	/// <remarks>
	/// This concrete class inherits from <see cref="EmploymentPeriod"/> and implements
	/// the <see cref="ITimelineEvent"/> interface. It provides specific details about
	/// the transition between jobs, contextual information, and average unemployment rates.
	/// <para>
	/// The specialized implementation of the `DurationInMonths` method demonstrates
	/// the <b>Liskov Substitution Principle (LSP)</b>, allowing the `TimelineManager`
	/// to correctly calculate the duration based on rules specific to unemployment.
	/// </para>
	/// </remarks>
	public class UnemploymentPeriod : EmploymentPeriod, ITimelineEvent
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="UnemploymentPeriod"/> class.
		/// </summary>
		/// <param name="startDate">The start date of the unemployment period.</param>
		/// <param name="endDate">The end date of the unemployment period.</param>
		/// <param name="context">The descriptive context for the transition.</param>
		/// <param name="previousJob">The job held before this period of unemployment.</param>
		public UnemploymentPeriod(DateTime startDate, DateTime endDate, string context, JobEmployment? previousJob)
			: base(startDate, endDate)
		{
			Context = context;
			PreviousJob = previousJob;
		}

		/// <summary>
		/// Gets or sets a descriptive context for the transition into unemployment.
		/// </summary>
		public string Context { get; set; } = string.Empty;

		/// <summary>
		/// Gets or sets a list of additional reasons or details for the unemployment period.
		/// </summary>
		public List<string> AdditionalReasons { get; set; } = new List<string>();

		/// <summary>
		/// Gets or sets the average unemployment rate during this period.
		/// </summary>
		public double UnemploymentRateAverage { get; set; }

		/// <summary>
		/// Gets or sets the previous job held, or null if this was the first job.
		/// </summary>
		public JobEmployment? PreviousJob { get; set; }

		/// <summary>
		/// Creates a human-readable description of the unemployment period for timeline display.
		/// </summary>
		/// <returns>A formatted string detailing the transition context.</returns>
		public string GetTimelineDescription()
		{
			return $"Unemployed (Transition from {Context})";
		}

		/// <summary>
		/// Calculates the duration of the unemployment in months, with a rounding-down strategy.
		/// </summary>
		/// <remarks>
		/// This overrides the base implementation to provide a calculation that
		/// minimizes the perceived length of the unemployment gap. Any period
		/// less than a full calendar month is rounded down to zero months.
		/// This is a key example of the <b>Liskov Substitution Principle (LSP)</b>.
		/// </remarks>
		/// <returns>The calculated duration of the unemployment in months.</returns>
		public override int DurationInMonths()
		{
			// The base calculation gives the difference in total months.
			int months = base.DurationInMonths();

			// Adjust the months based on the day.
			// The base method returns 2 for Jan 31st to Mar 30th.
			// The rounding down logic needs to be robust for end-of-month dates.

			// A more reliable way to round down is to check if the end day is before the start day.
			// But this can be fooled by months with different lengths (e.g., Jan 31st vs Feb 28th).
			// A robust fix: Check if adding the calculated months from the start date lands on or after the end date.
			DateTime dateAtMonths = StartDate.AddMonths(months);

			// If adding the calculated months lands after the actual end date,
			// it means a full calendar month was not completed, so we round down.
			if(dateAtMonths > EndDate)
			{
				months--;
			}

			// Ensure the result is not negative.
			if(months < 0)
			{
				return 0;
			}

			return months;
		}
	}
}
