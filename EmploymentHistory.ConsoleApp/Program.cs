using System;
using System.Collections.Generic;
using System.Linq;

using EmploymentHistory.Core;

class Program
{
	static void Main(string[] args)
	{
		var timelineEvents = new List<ITimelineEvent>();

		// Create instances for all timeline events based on the provided data
		timelineEvents.Add(new JobPeriod(new DateTime(2006, 7, 1), new DateTime(2008, 5, 31))
		{
			Company = "Numerex Corp",
			Position = "Sr. Software/Systems Developer",
			Location = "Atlanta, GA",
			Applications = new List<string> { "DeWalt MobileLockTM", "Celemetry" }
		});

		timelineEvents.Add(new JobPeriod(new DateTime(2008, 5, 1), new DateTime(2008, 7, 31))
		{
			Company = "Verizon Wireless",
			Position = "Software Developer",
			Location = "Alpharetta, Georgia"
		});

		timelineEvents.Add(new UnemploymentPeriodWithEmployer(new DateTime(2008, 7, 31), new DateTime(2008, 9, 1))
		{
			PreviousEmployerName = "Verizon Wireless",
			UnemploymentRateAverage = 6.8,
			AdditionalReasons = new List<string> {
				"Acquisition Turbulence: Verizon's large-scale acquisitions often led to internal restructuring, possible my team was affected by this uncertainty.",
				"The traditional Waterfall model was still common, especially in large, established companies like Verizon",
				"Waterfall places a strong emphasis on upfront planning and documentation, and might explains initial lack of a clear plan",
				"Agile Manifesto was written in 2001, its adoption was still growing in 2008",
				"Data reporting evolved greatly from this automated/manual spreadsheets often out-of-date by delivery which I delivered, Excel from MS SQL and Oracle databases."
			}
		});

		timelineEvents.Add(new JobPeriod(new DateTime(2008, 9, 1), new DateTime(2008, 12, 31))
		{
			Company = "Prommis Solutions",
			Position = "Software Applications Developer",
			Location = "Roswell, Georgia"
		});

		timelineEvents.Add(new UnemploymentPeriodWithEmployer(new DateTime(2008, 12, 31), new DateTime(2009, 1, 1))
		{
			PreviousEmployerName = "Prommis Solutions",
			UnemploymentRateAverage = 7.8,
			AdditionalReasons = new List<string> {
				"The national Mortgage crisis caused bankruptcy to need automation software, yet the demand dropped."
			}
		});

		timelineEvents.Add(new JobPeriod(new DateTime(2009, 1, 1), new DateTime(2009, 3, 31))
		{
			Company = "Centers for Disease Control and Prevention (CDC)",
			Position = "Computer Programmer III",
			Location = "Atlanta, GA"
		});

		timelineEvents.Add(new UnemploymentPeriodWithEmployer(new DateTime(2009, 3, 31), new DateTime(2009, 9, 1))
		{
			PreviousEmployerName = "Centers for Disease Control and Prevention (CDC)",
			UnemploymentRateAverage = 9.5,
			AdditionalReasons = new List<string> {
				"This gap coincides with the peak of the Great Recession, where many companies froze hiring."
			}
		});

		timelineEvents.Add(new JobPeriod(new DateTime(2009, 9, 1), new DateTime(2010, 9, 30))
		{
			Company = "Moneta Corp.",
			Position = "Sr. Developer",
			Location = "Atlanta, GA"
		});

		timelineEvents.Add(new UnemploymentPeriodWithEmployer(new DateTime(2010, 9, 30), new DateTime(2011, 8, 1))
		{
			PreviousEmployerName = "Moneta Corp.",
			UnemploymentRateAverage = 9.5,
			AdditionalReasons = new List<string> {
				"A reason for the MonetaCorp. gap."
			}
		});

		timelineEvents.Add(new JobPeriod(new DateTime(2011, 8, 1), new DateTime(2013, 7, 31))
		{
			Company = "Planet Payment",
			Position = "Senior Software Engineer",
			Location = "Alpharetta Georgia"
		});

		timelineEvents.Add(new UnemploymentPeriodWithEmployer(new DateTime(2013, 7, 31), new DateTime(2017, 9, 1))
		{
			PreviousEmployerName = "Planet Payment",
			UnemploymentRateAverage = 6.0,
			AdditionalReasons = new List<string> {
				"Planet Payment experienced significant issues that led to an employment gap."
			}
		});

		timelineEvents.Add(new JobPeriod(new DateTime(2017, 9, 1), new DateTime(2021, 2, 28))
		{
			Company = "Alogent",
			Position = "Senior Software Engineer",
			Location = "Norcross Georgia"
		});

		timelineEvents.Add(new UnemploymentPeriodWithEmployer(new DateTime(2021, 2, 28), new DateTime(2021, 5, 1))
		{
			PreviousEmployerName = "Alogent",
			UnemploymentRateAverage = 6.0,
			AdditionalReasons = new List<string> {
				"Gap occurred during the COVID-19 pandemic, a period of widespread hiring freezes and economic uncertainty."
			}
		});

		timelineEvents.Add(new JobPeriod(new DateTime(2021, 5, 1), new DateTime(2025, 8, 31))
		{
			Company = "Ingenious Med",
			Position = "Software Engineer II",
			Location = "Atlanta Georgia"
		});

		// Sort all events chronologically
		var sortedTimeline = timelineEvents.OrderBy(e => e.StartDate);

		// Display the unified timeline
		foreach(var timelineEvent in sortedTimeline)
		{
			Console.WriteLine("--------------------------------------------------------------------------------");

			if(timelineEvent is JobPeriod job)
			{
				Console.WriteLine(job.GetFormattedConsoleDescription());
			}
			else if(timelineEvent is UnemploymentPeriodWithEmployer unemployment)
			{
				Console.WriteLine(unemployment.GetFormattedConsoleDescription());
			}
		}
		Console.WriteLine("--------------------------------------------------------------------------------");
	}
}
