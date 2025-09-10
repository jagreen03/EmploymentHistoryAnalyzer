using System;
using System.Collections.Generic;
using System.Text;

namespace EmploymentHistory.Core
{
	public class EducationPeriod : IActivityPeriod
	{
		public DateTime StartDate { get; set; }
		public DateTime EndDate { get; set; }
		public string Context => "Education";
		public string InstitutionName { get; set; } = string.Empty;
	}
}
