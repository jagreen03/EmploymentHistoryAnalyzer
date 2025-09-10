using System;
using System.Collections.Generic;

namespace EmploymentHistory.Core
{
	public interface ITimelineManager
	{
		void AddJob(JobEmployment job);

		[Obsolete("CalculateUnemploymentIntervals is deprecated. Implement GetUnemploymentGaps() instead.", false)]
		List<UnemploymentPeriod> CalculateUnemploymentIntervals(string format, string presentContext);
		void GenerateCombinedTimelineReport(List<UnemploymentPeriod> unemploymentGaps, string dateFormat);
	}
}
