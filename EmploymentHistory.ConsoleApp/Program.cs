// See https://aka.ms/new-console-template for more information
using EmploymentHistory.Core;
using EmploymentHistory.Shared;

var history = new TimelineManager();

var mobileLock = new SoftwareApplication(
				name: "DeWalt MobileLockTM",
				description: "Primary full stack developer",
				technologies: new List<string> { "SQL Server", "C#", "ASP.NET", "Javascript" },
				roleOnProject: "Developer",
				keyTeamMembers:
				[
					new ProjectRole(person: KeyPeople.MikeCriscolo, role: "Lead Developer / Architect")
				]
			);

var celemetry = new SoftwareApplication(
				name: "Celemetry",
				description: "A joint venture between Numerex and Cingular",
				technologies: new List<string> { "Apache Tomcat", "Servlets", "JAVA" },
				roleOnProject: "Conversions of data in COBOL format",
				[
					new ProjectRole(person: KeyPeople.MikeCriscolo, role: "Lead Developer / Architect")
				]
			);

history.AddJob(new JobEmployment(startDate: new DateTime(2006, 7, 1),endDate: new DateTime(2008, 5, 31),employer: EmploymentConstants.NmerexCorp,job: "Sr. Software/Systems Developer",	location: "Atlanta, GA",
	type: JobType.ContractorAndDirectHire,apps:	[mobileLock,celemetry]));

history.AddJob(new JobEmployment(startDate: new DateTime(2008, 5, 1), endDate: new DateTime(2008,  7, 31),employer: EmploymentConstants.VerizonWireless,job: "Software Developer",location: "Alpharetta, Georgia", type: JobType.Contractor, apps: []));
history.AddJob(new JobEmployment(startDate: new DateTime(2008, 9, 1), endDate: new DateTime(2008, 12, 31), employer: EmploymentConstants.Prommis, job: "Software Applications Developer", type: JobType.Contractor, location: "Roswell, Georgia", apps: [] ));
history.AddJob(new JobEmployment(startDate: new DateTime(2009, 1, 1), endDate: new DateTime(2009,  3, 31), employer: EmploymentConstants.CenterForDiseaseControl, job: "Computer Programmer III", type: JobType.DirectHire, location:"Atlanta, GA", apps: [] ));
history.AddJob(new JobEmployment(startDate: new DateTime(2009, 9, 1), endDate: new DateTime(2010,  9, 30), employer: EmploymentConstants.MonetaCorp, job: "Sr. Developer", type: JobType.ContractorAndDirectHire, location:"Atlanta, GA", apps: [] ));
history.AddJob(new JobEmployment(startDate: new DateTime(2011, 8, 1), endDate: new DateTime(2013,  7, 31), employer: EmploymentConstants.PlanetPayment, job: "Senior Software Engineer", type: JobType.DirectHire, location:"Alpharetta Georgia", apps: []));
history.AddJob(new JobEmployment(startDate: new DateTime(2017, 9, 1), endDate: new DateTime(2021,  2, 28), employer: EmploymentConstants.Alogent, job: "Senior Software Engineer", type: JobType.ContractorAndDirectHire, location:"Norcross Georgia", apps: []));
history.AddJob(new JobEmployment(startDate: new DateTime(2021, 5, 1), endDate: new DateTime(2025,  8, 31), employer: EmploymentConstants.IngeniousMed, job: "Software Engineer II", type: JobType.ContractorAndDirectHire, location:"Atlanta Georgia", apps: []));

var unemploymentGaps = history.CalculateUnemploymentIntervals(EmploymentConstants.UnemploymentContextFormat, EmploymentConstants.PresentContext);

//	Dictionary<string, UnemploymentPeriod> lookup = unemploymentGaps
//	.GroupBy(gap => gap.Context.Split().FirstOrDefault ?? gap.Context)
//	.ToDictionary(group => group.Key , group => group.First());
//

//Dictionary<string, UnemploymentPeriod> lookup = unemploymentGaps
//.GroupBy(gap => gap.Context)
//.ToDictionary(group => group.Key, group => group.First());

Dictionary<string, UnemploymentPeriod> lookupByEmployer = unemploymentGaps
	.GroupBy(gap => gap.PreviousJob.EmployerName)
	.ToDictionary(group => group.Key, group => group.First());

// ... (existing code to add reasons using lookupByEmployer)

if(lookupByEmployer.TryGetValue(EmploymentConstants.NmerexCorp, out var numerexCorpGap))
{
	numerexCorpGap.AdditionalReasons.Add("MobileLock significant issues on DeWalt's website from around 2020 mentioned the product that the service was based on.");
	numerexCorpGap.AdditionalReasons.Add("The \"Cellular One\" complex history of ownership making specific project consuming COBOL");
	numerexCorpGap.AdditionalReasons.Add("Company aquizitions stratagy aquiring Airdesk and Ublip affected assignments.");
}

if(lookupByEmployer.TryGetValue(EmploymentConstants.SprintNextel, out var sprintNextelGap))
{
	// The key exists, and you can safely access the variable here.
	sprintNextelGap.AdditionalReasons.Add("Security Concerns: Both Classic ASP and Microsoft Access and security vulnerabilities");
	sprintNextelGap.AdditionalReasons.Add("Merger would highlight Microsoft Access is not designed to handle a high volume.");
	sprintNextelGap.AdditionalReasons.Add("Classic ASP was already being phased out in favor of the more modern ASP.NET");
	sprintNextelGap.UnemploymentRateAverage = 6.5;
}

if(lookupByEmployer.TryGetValue(EmploymentConstants.VerizonWireless, out var verizonWireless))
{
	if(verizonWireless == null)
	{
		throw new Exception($"The employer \"{EmploymentConstants.VerizonWireless}\" was not found but was expected.");
	}
	else
	{
		verizonWireless.AdditionalReasons.Add("Acquisition Turbulence: Verizon's large-scale acquisitions often led to internal restructuring, possible my team was affected by this uncertainty.");
		verizonWireless.AdditionalReasons.Add("The traditional Waterfall model was still common, especially in large, established companies like Verizon");
		verizonWireless.AdditionalReasons.Add("Waterfall places a strong emphasis on upfront planning and documentation, and might explains initial lack of a clear plan");
		verizonWireless.AdditionalReasons.Add("Agile Manifesto was written in 2001, its adoption was still growing in 2008");
		verizonWireless.AdditionalReasons.Add("Data reporting evolved greatly from this automated/manual spreadsheets often out-of-date by delivery which I delivered, Excel from MS SQL and Oracle databases.");
		verizonWireless.UnemploymentRateAverage = 6.8;
	}
}

// Use the EmployerName constant for the lookup.
if(lookupByEmployer.TryGetValue(EmploymentConstants.Prommis, out var prommisGap))
{
	prommisGap.AdditionalReasons.Add("The national Mortgage crisis caused bankruptcy to need automation software, yet the demand dropped.");
	prommisGap.UnemploymentRateAverage = 7.8;
}

if(lookupByEmployer.TryGetValue(EmploymentConstants.CenterForDiseaseControl, out var cdcGap))
{
	cdcGap.AdditionalReasons.Add("This gap coincides with the peak of the Great Recession, where many companies froze hiring.");
	cdcGap.UnemploymentRateAverage = 9.5;
}

if(lookupByEmployer.TryGetValue(EmploymentConstants.Alogent, out var alogentGap))
{
	alogentGap.AdditionalReasons.Add("Gap occurred during the COVID-19 pandemic, a period of widespread hiring freezes and economic uncertainty.");
	alogentGap.UnemploymentRateAverage = 6.0;
}

if(lookupByEmployer.TryGetValue(EmploymentConstants.IngeniousMed, out var ingeniousMedGap))
{
	ingeniousMedGap.AdditionalReasons.Add("This is the current unemployment period as of September 2025. Factors could include the current economic climate.");
	ingeniousMedGap.UnemploymentRateAverage = 4.0;
}
Console.WriteLine("\n--- Unemployment Intervals with Details ---");
Console.WriteLine(new string('-', 75));

foreach(var gap in unemploymentGaps.OrderBy(gap => gap.StartDate))
{
	var durationInMonths = (int)((gap.EndDate - gap.StartDate).TotalDays / (365.25 / 12));
	string summary = string.Format("{0,-20} {1,-20} {2,-15} {3}",
		gap.StartDate.To_yyyy_MM_dd(),
		gap.EndDate.To_yyyy_MM_dd(),
		$"{durationInMonths} months",
		gap.Context);
	Console.WriteLine(summary);

	if(gap.AdditionalReasons.Any())
	{
		foreach(string reason in gap.AdditionalReasons)
		{
			Console.WriteLine($"    - {reason}");
		}
	}
	Console.WriteLine();
}

// Generate the combined timeline report
history.GenerateCombinedTimelineReport(unemploymentGaps, EmploymentConstants.DateFormat_yyyyDashMMDashdd);
