using System;
using System.Collections.Generic;

namespace EmploymentHistory.Core
{
	public class UnemploymentPeriodWithEmployer
	{
		public DateTime StartDate { get; set; }
		public DateTime EndDate { get; set; }
		public string PreviousEmployerName { get; set; } = string.Empty;
		public List<string> AdditionalReasons { get; set; } = new List<string>();
		public double UnemploymentRateAverage { get; set; }
	}
}
