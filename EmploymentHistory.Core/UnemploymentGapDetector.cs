using System;
using System.Collections.Generic;
using System.Linq;

namespace EmploymentHistory.Core
{
	public class UnemploymentGapDetector : IGapDetector
	{
		public List<UnemploymentPeriodWithEmployer> DetectGaps(List<JobEmployment> history) // Return the new type
		{
			history = history.OrderBy(j => j.StartDate).ToList();

			var gaps = new List<UnemploymentPeriodWithEmployer>(); // List of the new type
			if(history.Count == 0) return gaps;

			DateTime currentEnd = history[0].StartDate; // Start at the beginning of the first job
			string lastEmployerName = null; // To store the previous employer's name

			foreach(var job in history)
			{
				if(job.StartDate > currentEnd)
				{
					gaps.Add(new UnemploymentPeriodWithEmployer
					{
						StartDate = currentEnd,
						EndDate = job.StartDate,
						PreviousEmployerName = lastEmployerName // Assign the last employer name
					});
				}
				if(job.EndDate > currentEnd)
				{
					currentEnd = job.EndDate;
				}
				lastEmployerName = job.EmployerName; // Update for the next iteration
			}

			// Handle gap from last job to present if needed
			// if (DateTime.Now > currentEnd)
			// {
			//     gaps.Add(new UnemploymentPeriodWithEmployer { StartDate = currentEnd, EndDate = DateTime.Now, PreviousEmployerName = lastEmployerName });
			// }

			return gaps;
		}
	}
}
