using System.Collections.Generic;

namespace EmploymentHistory.Core
{
	public interface IGapDetector
	{
		List<UnemploymentPeriodWithEmployer> DetectGaps(List<JobEmployment> history);
	}
}
