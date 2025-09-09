using System;
using System.Collections.Generic;
using System.Text;

namespace EmploymentHistory.Core
{
	public class TimeLinePerson
	{
		public TimeLinePerson(string name, string discription)
		{
			Name = name;
			Description = discription;
		}
		public string Name { get; set; }
		public string Description { get; set; }
		public string LinkedIn { get; set; } = string.Empty;
		public string Phone { get; set; } = string.Empty;
		public string Eamil { get; set; } = string.Empty;
	}
}
