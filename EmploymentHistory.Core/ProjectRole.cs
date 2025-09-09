using System;
using System.Collections.Generic;
using System.Text;

namespace EmploymentHistory.Core
{
	public class ProjectRole
	{
		public ProjectRole(TimeLinePerson person, string role)
		{
			Person = person;
			Role = role;
		}

		public TimeLinePerson Person { get; set; }
		public string Role { get; set; }
	}
}
