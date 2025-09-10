// Create a new file: EmploymentDataManager.cs in EmploymentHistory.Core
using System.Collections.Generic;
using System.Linq; // Needed for LINQ extensions
using System; // For DateTime

namespace EmploymentHistory.Core
{
	public class EmploymentDataManager
	{
		private readonly List<JobEmployment> _allJobEmployments;
		private readonly Dictionary<string, JobEmployment> _jobEmploymentLookupByName;

		// Constructor to initialize with all available job employments
		public EmploymentDataManager(IEnumerable<JobEmployment> allJobEmployments)
		{
			_allJobEmployments = allJobEmployments?.ToList() ?? new List<JobEmployment>();
			_jobEmploymentLookupByName = _allJobEmployments.ToDictionary(job => job.EmployerName, job => job, StringComparer.OrdinalIgnoreCase);
		}

		// Method to find a JobEmployment by its employer name
		public JobEmployment? FindPreviousJob(string employerName)
		{
			if(string.IsNullOrEmpty(employerName))
			{
				return null;
			}
			_jobEmploymentLookupByName.TryGetValue(employerName, out var foundJob);
			return foundJob;
		}

		// Method to convert UnemploymentPeriodWithEmployer to UnemploymentPeriod
		public UnemploymentPeriod ConvertToUnemploymentPeriod(UnemploymentPeriodWithEmployer gapWithEmployer)
		{
			JobEmployment? previousJob = FindPreviousJob(gapWithEmployer.PreviousEmployerName);

			return new UnemploymentPeriod(
				startDate: gapWithEmployer.StartDate,
				endDate: gapWithEmployer.EndDate,
				context: gapWithEmployer.PreviousEmployerName, // Or derive a more descriptive context if needed
				previousJob: previousJob
			)
			{ AdditionalReasons = new List<string>(gapWithEmployer.AdditionalReasons) }; // Use new List for safety
		}
	}
}
