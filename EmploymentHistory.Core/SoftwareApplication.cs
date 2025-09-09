using System;
using System.Collections.Generic;
using System.Text;

namespace EmploymentHistory.Core
{
	public class SoftwareApplication
	{
		public SoftwareApplication(string name, string description, List<string> technologies, string roleOnProject, List<ProjectRole> keyTeamMembers)
		{
			Name = name;
			Description = description;
			Technologies = technologies;
			RoleOnProject = roleOnProject;
			KeyTeamMembers = keyTeamMembers;
		}

		public string Name { get; set; }
		public string Description { get; set; }
		public List<string> Technologies { get; set; } = new List<string>();
		public string RoleOnProject { get; set; }
		public List<ProjectRole> KeyTeamMembers { get; set; } = new List<ProjectRole>();
	}

}
