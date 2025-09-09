using System;
using System.Collections.Generic;
using System.Linq;

namespace EmploymentHistory.Core
{
	public class TimelineManager : ITimelineManager
	{
		private readonly List<JobEmployment> _jobs = new List<JobEmployment>();

		public void AddJob(JobEmployment job)
		{
			_jobs.Add(job);
		}

		// This is the key method to calculate the unemployment intervals.
		public List<UnemploymentPeriod> CalculateUnemploymentIntervals(string format, string presentContext)
		{
			var unemploymentPeriods = new List<UnemploymentPeriod>();

			var sortedJobs = _jobs.OrderBy(j => j.StartDate).ToList();

			for(int i = 0; i < sortedJobs.Count - 1; i++)
			{
				var currentJob = sortedJobs[i];
				var nextJob = sortedJobs[i + 1];

				if(currentJob.EndDate < nextJob.StartDate)
				{
					unemploymentPeriods.Add(new UnemploymentPeriod(
						startDate: currentJob.EndDate.AddDays(1),
						endDate: nextJob.StartDate.AddDays(-1),
						context: string.Format(format, currentJob.EmployerName, nextJob.EmployerName),
						previousJob: currentJob // Assign the previous job
					));
				}
			}

			if(sortedJobs.Any())
			{
				var lastJob = sortedJobs.Last();
				var today = DateTime.Today;
				if(lastJob.EndDate < today)
				{
					unemploymentPeriods.Add(new UnemploymentPeriod
					(
						startDate: lastJob.EndDate.AddDays(1),
						endDate: today,
						context: string.Format(format, lastJob.EmployerName, presentContext),
						previousJob: lastJob // Assign the last job
					));
				}
			}

			return unemploymentPeriods;
		}

		public void GenerateCombinedTimelineReport(List<UnemploymentPeriod> unemploymentGaps, string dateFormat)
		{
			// Combine all jobs and unemployment periods into a single list of ITimelineEvent
			var timelineEvents = new List<ITimelineEvent>();
			timelineEvents.AddRange(_jobs);
			timelineEvents.AddRange(unemploymentGaps);

			// Sort all events by their start date
			var sortedTimeline = timelineEvents.OrderBy(e => e.StartDate).ToList();

			Console.WriteLine("\n--- Combined Employment & Unemployment Timeline ---");
			Console.WriteLine(new string('-', 80));

			foreach(var ev in sortedTimeline)
			{
				if(ev is JobEmployment job)
				{
					Console.WriteLine($"Worked From: {job.StartDate.ToString(dateFormat)} To: {job.EndDate.ToString(dateFormat)}");
					Console.WriteLine($"  {job.GetTimelineDescription()}");
				}
				else if(ev is UnemploymentPeriod unemployment)
				{
					Console.WriteLine($"Searching From: {unemployment.StartDate.ToString(dateFormat)} To: {unemployment.EndDate.ToString(dateFormat)}");
					Console.WriteLine($"  {unemployment.GetTimelineDescription()}");

					// Print Duration and Unemployment Rate Avg in the same style as reasons
					var durationInMonths = (int)((unemployment.EndDate - unemployment.StartDate).TotalDays / (365.25 / 12));
					Console.WriteLine($"    - Duration: {durationInMonths} months");

					if(unemployment.UnemploymentRateAverage > 0)
					{
						Console.WriteLine($"    - Unemployment Rate Avg: {unemployment.UnemploymentRateAverage}%");
					}

					// Now print the additional reasons
					if(unemployment.AdditionalReasons.Any())
					{
						foreach(string reason in unemployment.AdditionalReasons)
						{
							Console.WriteLine($"    - {reason}");
						}
					}
				}
				Console.WriteLine(); // Blank line for separation
			}
			Console.WriteLine(new string('-', 80));
		}

		// Additional methods can go here, like finding total employment duration.
	}
}
