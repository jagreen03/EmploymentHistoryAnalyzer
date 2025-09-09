using System;

namespace EmploymentHistory.Core
{
	/// <summary>
	/// Represents a period of employment or unemployment, providing common date and duration functionality.
	/// </summary>
	/// <remarks>
	/// This abstract class serves as a base for all timeline events in the application, such as specific
	/// jobs or periods of unemployment. Its design adheres to several SOLID principles:
	/// <list type="bullet">
	/// <item>
	/// <description>
	/// <b>Single Responsibility Principle (SRP):</b> The class is solely responsible for defining a
	/// time-based period and its core, shared logic. It does not concern itself with the specific
	/// type of period (job vs. unemployment) or data-specific formatting.
	/// </description>
	/// </item>
	/// <item>
	/// <description>
	/// <b>Open/Closed Principle (OCP):</b> The class is open for extension via its `virtual`
	/// methods (like `DurationInMonths`), allowing derived classes to provide specialized
	/// behavior. It is closed for modification, meaning new period types can be added without
	/// altering the core `EmploymentPeriod` class.
	/// </description>
	/// </item>
	/// <item>
	/// <description>
	/// <b>Liskov Substitution Principle (LSP):</b> Any derived class (e.g., `JobEmployment`
	/// or `UnemploymentPeriod`) can be substituted for the `EmploymentPeriod` base class
	/// without altering the correctness of the program. This is demonstrated by the polymorphic
	/// `DurationInMonths()` method.
	/// </description>
	/// </item>
	/// </list>
	/// </remarks>
	public abstract class EmploymentPeriod
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="EmploymentPeriod"/> class.
		/// </summary>
		/// <param name="startDate">The starting date of the period.</param>
		/// <param name="endDate">The ending date of the period.</param>
		/// <exception cref="ArgumentException">Thrown if the end date is before the start date.</exception>
		/// <remarks>
		/// This constructor demonstrates defensive programming by validating the input
		/// to ensure the period's integrity.
		/// <para>
		/// In modern C# versions with nullable reference types enabled, the `startDate == null`
		/// check for `DateTime` (a non-nullable value type) is not required, as it is
		/// enforced by the compiler.
		/// </para>
		/// </remarks>
		protected EmploymentPeriod(DateTime startDate, DateTime endDate)
		{
			if(endDate < startDate)
			{
				throw new ArgumentException("The start date must be before the end date.", nameof(endDate));
			}

			StartDate = startDate;
			EndDate = endDate;
		}

		/// <summary>
		/// Gets or sets the starting date of the employment or unemployment period.
		/// </summary>
		public DateTime StartDate { get; set; }

		/// <summary>
		/// Gets or sets the ending date of the employment or unemployment period.
		/// </summary>
		public DateTime EndDate { get; set; }

		/// <summary>
		/// Gets the total duration of the period as a <see cref="TimeSpan"/>.
		/// </summary>
		public TimeSpan Duration => EndDate - StartDate;

		/// <summary>
		/// Checks if this period overlaps with another period.
		/// </summary>
		/// <param name="other">The other period to check for overlap.</param>
		/// <returns>True if the periods overlap; otherwise, false.</returns>
		public bool OverlapsWith(EmploymentPeriod other)
		{
			return StartDate <= other.EndDate && EndDate >= other.StartDate;
		}

		/// <summary>
		/// Calculates the duration of the period in months.
		/// </summary>
		/// <remarks>
		/// This method, which can be overridden by derived classes, is a clear example of the
		/// <b>Liskov Substitution Principle (LSP)</b>. Consumers can treat any
		/// `EmploymentPeriod` and call this method, and the correct, type-specific
		/// implementation will be executed.
		/// </remarks>
		/// <returns>The duration of the period in months, calculated according to the specific rules of the derived class.</returns>
		public virtual int DurationInMonths()
		{
			// This default, "fallback" implementation calculates the total months.
			int months = ((EndDate.Year - StartDate.Year) * 12) + EndDate.Month - StartDate.Month;

			// Ensure it doesn't give a negative value for same-month periods.
			if(months < 0) return 0;
			return months;
		}
	}
}
