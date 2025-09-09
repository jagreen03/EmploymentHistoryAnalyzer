using EmploymentHistory.Core;

namespace EmploymentHistory.RestAPI.Data
{
	// EmploymentHistory.Core/EmploymentDataService.cs
	public class EmploymentDataService
	{
		private static List<ITimelineEvent> _history = new List<ITimelineEvent>();

		public EmploymentDataService()
		{
			// Seed some data for testing
			if(!_history.Any())
			{
				// Add your real employment history data here
				_history.Add(new JobEmployment(
					startDate: new DateTime(2006, 7, 1),
					endDate: new DateTime(2008, 5, 31),
					employer: "Numerex Corp",
					job: "Sr. Software/Systems Developer",
					location: "Atlanta, GA",
					type: JobType.ContractorAndDirectHire,
					apps: new List<SoftwareApplication>()
				));
				// Add all other periods from your console app
			}
		}

		public IEnumerable<ITimelineEvent> GetHistory() => _history.OrderBy(e => e.StartDate);
	}

}
