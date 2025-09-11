// See https://aka.ms/new-console-template for more information
using EmploymentHistory.Core;
using EmploymentHistory.Shared;

using System.Linq;

// Set up the timeline manager with the unemployment gap detector
var gapDetector = new UnemploymentGapDetector();
var history = new TimelineManager(gapDetector);

// Initialize all employment data and capture the enriched list of gaps
var unemploymentGapsWithEmployers = EmploymentDataInitializer.InitializeData(history);

// Collect all jobs and unemployment periods into a single timeline
var timelineEvents = new List<ITimelineEvent>();
timelineEvents.AddRange(history.GetJobEmployments().Cast<ITimelineEvent>());
timelineEvents.AddRange(unemploymentGapsWithEmployers.Cast<ITimelineEvent>());

// Sort all events chronologically
var sortedTimeline = timelineEvents.OrderBy(e => e.StartDate).ToList();

Console.WriteLine("\n--- Combined Employment & Unemployment Timeline ---");
Console.WriteLine(new string('-', 80));

foreach(var ev in sortedTimeline)
{
	if(ev is JobEmployment job)
	{
		Console.WriteLine($"[JOB] {job.EmployerName}: {job.JobTitle}");
		Console.WriteLine($"\tWorked From: {job.StartDate:d} To: {job.EndDate:d}");
		Console.WriteLine($"\tLocation: {job.Location}");
		Console.WriteLine($"\tDuration: {job.DurationInMonths()} months");
		if(job.Applications.Any())
		{
			Console.WriteLine("\tApplications:");
			foreach(var app in job.Applications)
			{
				Console.WriteLine($"\t\t- {app.Name}");
			}
		}
	}
	else if(ev is UnemploymentPeriodWithEmployer unemployment)
	{
		Console.WriteLine($"[GAP] Unemployment Period");
		Console.WriteLine($"\tTime Frame: {unemployment.StartDate:d} To: {unemployment.EndDate:d}");
		Console.WriteLine($"\tDuration: {unemployment.DurationInMonths()} months");
		if(unemployment.PreviousEmployerName != null)
		{
			Console.WriteLine($"\tPrevious Employer: {unemployment.PreviousEmployerName}");
		}
		if(unemployment.UnemploymentRateAverage > 0)
		{
			Console.WriteLine($"\tAverage Unemployment Rate: {unemployment.UnemploymentRateAverage:F1}%");
		}
		if(unemployment.AdditionalReasons.Any())
		{
			Console.WriteLine("\tAdditional Reasons:");
			foreach(var reason in unemployment.AdditionalReasons)
			{
				Console.WriteLine($"\t\t- {reason}");
			}
		}
	}
	Console.WriteLine(new string('-', 80));
}
