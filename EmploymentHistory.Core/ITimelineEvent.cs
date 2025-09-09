using System;
using System.Collections.Generic;
using System.Text;

namespace EmploymentHistory.Core
{
	/// <summary>
	/// Defines a contract for any event that can be placed on a timeline.
	/// </summary>
	/// <remarks>
	/// This interface demonstrates the <b>Interface Segregation Principle (ISP)</b> by defining a
	/// highly focused and specific contract. Instead of a monolithic interface, it contains
	/// only the members directly relevant to a timeline event. This allows implementing classes
	/// to adhere only to what they need, promoting loose coupling.
	/// <para>
	/// It is implemented by concrete classes like `JobEmployment` and `UnemploymentPeriod`,
	/// enabling the `TimelineManager` to operate on a unified collection of events polymorphically.
	/// </para>
	/// </remarks>
	public interface ITimelineEvent
	{
		/// <summary>
		/// Gets the starting date of the event.
		/// </summary>
		DateTime StartDate { get; }

		/// <summary>
		/// Gets the ending date of the event.
		/// </summary>
		DateTime EndDate { get; }

		/// <summary>
		/// Calculates the duration of the event in months, based on specific business rules.
		/// </summary>
		/// <remarks>
		/// The implementation of this method will vary depending on the concrete class
		/// (e.g., `JobEmployment` vs. `UnemploymentPeriod`), demonstrating
		/// the <b>Liskov Substitution Principle (LSP)</b>.
		/// </remarks>
		/// <returns>The calculated duration of the event in months.</returns>
		int DurationInMonths();

		/// <summary>
		/// Gets a human-readable description of the event for timeline display.
		/// </summary>
		/// <returns>A formatted string describing the event.</returns>
		string GetTimelineDescription();
	}
}
