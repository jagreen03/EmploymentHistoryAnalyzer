using EmploymentHistory.Core;
using EmploymentHistory.RestAPI.Data;

using Microsoft.AspNetCore.Mvc;

namespace EmploymentHistory.RestAPI.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class EmploymentHistoryController : ControllerBase
	{
		private readonly EmploymentDataService _dataService;

		public EmploymentHistoryController(EmploymentDataService dataService)
		{
			_dataService = dataService;
		}

		// GET api/employmenthistory/hello
		[HttpGet("hello")]
		public ActionResult<string> GetHello()
		{
			return "Hello World! This is a GET request.";
		}

		// POST api/employmenthistory/hello
		// The request body can be empty.
		[HttpPost("hello")]
		public ActionResult<string> PostHello()
		{
			return "Hello World! This is a POST request.";
		}

		/// <summary>
		/// Retrieves the complete, raw timeline of all employment and unemployment events.
		/// </summary>
		/// <returns>A list of all timeline events, sorted chronologically.</returns>
		[HttpGet("history")]
		public ActionResult<IEnumerable<ITimelineEvent>> GetHistory()
		{
			var history = _dataService.GetHistory();
			return Ok(history);
		}

		/// <summary>
		/// Generates and retrieves a detailed employment history analysis report.
		/// </summary>
		/// <remarks>
		/// This report includes aggregated statistics, formatted timeline descriptions,
		/// and identified unemployment gaps, similar to the console application output.
		/// </remarks>
		/// <returns>A structured report object containing the analysis.</returns>
		[HttpGet("reports")]
		public ActionResult<object> GetReport()
		{
			var history = _dataService.GetHistory().ToList();

			// Instantiate and use your TimelineManager here
			// var timelineManager = new TimelineManager(history);
			// var reportData = timelineManager.GenerateReport();

			// For now, return a placeholder until TimelineManager is integrated
			var report = new
			{
				Title = "Employment History Report",
				UnemploymentIntervals = new[] { new { Start = "...", End = "...", Details = "..." } },
				Timeline = history.Select(e => e.GetTimelineDescription())
			};

			return Ok(report);
		}

		/// <summary>
		/// Retrieves a specific analysis report focusing only on unemployment periods.
		/// </summary>
		/// <returns>A list of all unemployment periods and their analysis.</returns>
		[HttpGet("reports/unemployment")]
		public ActionResult<IEnumerable<UnemploymentPeriod>> GetUnemploymentReport()
		{
			var unemploymentPeriods = _dataService.GetHistory()
				.OfType<UnemploymentPeriod>()
				.OrderBy(e => e.StartDate);

			return Ok(unemploymentPeriods);
		}
	}
}
