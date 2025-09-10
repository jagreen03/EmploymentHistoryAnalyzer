using System;

namespace EmploymentHistory.Core
{

	/// <summary>
	/// Defines an entity representing a period of active engagement, such as employment or education.
	/// </summary>
	/// <remarks>
	/// <para>This interface is distinct and necessary for several reasons:</para>
	/// <list type="table">
	///   <item>
	///     <term>Semantic Clarity</term>
	///     <description>IActivityPeriod clearly defines entities that represent periods of engagement or active contribution (employment, education, significant projects). This is a more specific subset of ITimelineEvent.</description>
	///   </item>
	///   <item>
	///     <term>LSP and Focused Functionality</term>
	///     <description>If ITimelineEvent needs to represent any event on a timeline (active or inactive, like an unemployment period), adding properties or methods specific only to active periods (e.g., EmployerName, InstitutionName) directly to ITimelineEvent would violate the Liskov Substitution Principle and lead to "interface pollution." An UnemploymentPeriod wouldn't have an EmployerName, forcing you to implement it with nulls or throw NotImplementedException, which is bad design.</description>
	///   </item>
	///   <item>
	///     <term>Targeted Operations</term>
	///     <description>The gap detection logic explicitly relies on identifying these "active" blocks to find the spaces between them. A dedicated IActivityPeriod allows you to write methods (like IdentifyGapsImproved) that specifically operate on these active entities without needing to filter or cast broader ITimelineEvent types.</description>
	///   </item>
	/// </list>
	/// </remarks>
	public interface IActivityPeriod
	{
		/// <summary>
		/// Gets the start date of the activity period.
		/// </summary>
		DateTime StartDate { get; }

		/// <summary>
		/// Gets the end date of the activity period.
		/// </summary>
		DateTime EndDate { get; }

		/// <summary>
		/// Gets the context of the activity, e.g., "Employment", "Education", "Volunteer".
		/// </summary>
		string Context { get; }
	}

}
