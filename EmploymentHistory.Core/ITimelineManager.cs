using System;
using System.Collections.Generic;
using System.Text;

namespace EmploymentHistory.Core
{
	public interface ITimelineManager
	{
		void AddJob(JobEmployment job);
		List<UnemploymentPeriod> CalculateUnemploymentIntervals(string format, string presentContext);
		void GenerateCombinedTimelineReport(List<UnemploymentPeriod> unemploymentGaps, string dateFormat);
	}
}
