using System;
using System.Collections.Generic;
using System.Linq;

using EmploymentHistory.Core;

namespace EmploymentHistory.Shared
{
	public static class EmploymentDataInitializer
	{
		public static List<UnemploymentPeriodWithEmployer> InitializeData(TimelineManager history)
		{
			var mobileLock = new SoftwareApplication(
				name: "DeWalt MobileLockTM",
				description: "Primary full stack developer",
				technologies: ["SQL Server", "C#", "ASP.NET", "Javascript"],
				roleOnProject: "Developer",
				keyTeamMembers:
				[
					new ProjectRole(person: KeyPeople.MikeCriscolo, role: "Lead Developer / Architect")
				]
			);

			var celemetry = new SoftwareApplication(
				name: "Celemetry",
				description: "A joint venture between Numerex and Cingular",
				technologies: ["Apache Tomcat", "Servlets", "JAVA"],
				roleOnProject: "Conversions of data in COBOL format",
				keyTeamMembers:
				[
					new ProjectRole(person: KeyPeople.MikeCriscolo, role: "Lead Developer / Architect")
				]
			);

			history.AddJob(new JobEmployment(startDate: new DateTime(2006, 7, 1), endDate: new DateTime(2008, 5, 31), employer: EmploymentConstants.NmerexCorp, job: "Sr. Software/Systems Developer", location: "Atlanta, GA", type: JobType.ContractorAndDirectHire, apps: [mobileLock, celemetry]));
			history.AddJob(new JobEmployment(startDate: new DateTime(2008, 5, 1), endDate: new DateTime(2008, 7, 31), employer: EmploymentConstants.VerizonWireless, job: "Software Developer", location: "Alpharetta, Georgia", type: JobType.Contractor, apps: []));
			history.AddJob(new JobEmployment(startDate: new DateTime(2008, 9, 1), endDate: new DateTime(2008, 12, 31), employer: EmploymentConstants.Prommis, job: "Software Applications Developer", type: JobType.Contractor, location: "Roswell, Georgia", apps: []));
			history.AddJob(new JobEmployment(startDate: new DateTime(2009, 1, 1), endDate: new DateTime(2009, 3, 31), employer: EmploymentConstants.CenterForDiseaseControl, job: "Computer Programmer III", type: JobType.DirectHire, location: "Atlanta, GA", apps: []));
			history.AddJob(new JobEmployment(startDate: new DateTime(2009, 9, 1), endDate: new DateTime(2010, 9, 30), employer: EmploymentConstants.MonetaCorp, job: "Sr. Developer", type: JobType.ContractorAndDirectHire, location: "Atlanta, GA", apps: []));
			history.AddJob(new JobEmployment(startDate: new DateTime(2011, 8, 1), endDate: new DateTime(2013, 7, 31), employer: EmploymentConstants.PlanetPayment, job: "Senior Software Engineer", type: JobType.DirectHire, location: "Alpharetta Georgia", apps: []));
			history.AddJob(new JobEmployment(startDate: new DateTime(2017, 9, 1), endDate: new DateTime(2021, 2, 28), employer: EmploymentConstants.Alogent, job: "Senior Software Engineer", type: JobType.ContractorAndDirectHire, location: "Norcross Georgia", apps: []));
			history.AddJob(new JobEmployment(startDate: new DateTime(2021, 5, 1), endDate: new DateTime(2025, 8, 31), employer: EmploymentConstants.IngeniousMed, job: "Software Engineer II", type: JobType.ContractorAndDirectHire, location: "Atlanta Georgia", apps: []));

			var unemploymentGapsWithEmployers = history.GetUnemploymentGaps();
			var lookupByEmployer = unemploymentGapsWithEmployers
				.Where(gap => gap.PreviousEmployerName != null)
				.GroupBy(gap => gap.PreviousEmployerName)
				.ToDictionary(group => group.Key, group => group.First());

			if(lookupByEmployer.TryGetValue(EmploymentConstants.NmerexCorp, out var numerexCorpGap))
			{
				numerexCorpGap.AdditionalReasons.Add("MobileLock significant issues on DeWalt's website from around 2020 mentioned the product that the service was based on.");
				numerexCorpGap.AdditionalReasons.Add("The \"Cellular One\" complex history of ownership making specific project consuming COBOL");
				numerexCorpGap.AdditionalReasons.Add("Company aquizitions stratagy aquiring Airdesk and Ublip affected assignments.");
			}

			if(lookupByEmployer.TryGetValue(EmploymentConstants.SprintNextel, out var sprintNextelGap))
			{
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

			// Inside EmploymentDataInitializer.cs, within the InitializeData method
			// Add this if block to assign the additional reasons for MonetaCorp.

			if(lookupByEmployer.TryGetValue(EmploymentConstants.MonetaCorp, out var monetaCorpGap))
			{
				monetaCorpGap.AdditionalReasons.Add("A reason for the MonetaCorp. gap.");
				monetaCorpGap.UnemploymentRateAverage = 9.5; // Example value, replace with actual
			}

			// Inside EmploymentDataInitializer.cs, within the InitializeData method, after the MonetaCorp. block.
			// Add this if block to assign the additional reasons for PlanetPayment.

			if(lookupByEmployer.TryGetValue(EmploymentConstants.PlanetPayment, out var planetPaymentGap))
			{
				planetPaymentGap.AdditionalReasons.Add("Planet Payment experienced significant issues that led to an employment gap."); // Replace with actual reason
				planetPaymentGap.UnemploymentRateAverage = 6.0; // Example value, replace with actual
			}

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

			return unemploymentGapsWithEmployers;
		}
	}
}
