using System;
using System.Collections.Generic;

using EmploymentHistory.Core;
using EmploymentHistory.Shared;

using Microsoft.ApplicationInsights.Channel;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EmploymentHistory.Core.Tests
{
	[TestClass]
	public class UnemploymentPeriodTests
	{
		private JobEmployment previousJob = new JobEmployment(
				startDate: new DateTime(2006, 7, 1),
				endDate: new DateTime(2008, 5, 31),
				employer: EmploymentConstants.NmerexCorp,
				job: "Sr. Software/Systems Developer",
				location: "Atlanta, GA",
				type: JobType.ContractorAndDirectHire, apps: []
				);

		[TestInitialize]
		public void initialize()
		{
			previousJob = new JobEmployment(
				startDate: new DateTime(2006, 7, 1),
				endDate: new DateTime(2008, 5, 31),
				employer: EmploymentConstants.NmerexCorp,
				job: "Sr. Software/Systems Developer",
				location: "Atlanta, GA",
				type: JobType.ContractorAndDirectHire, apps: []
				);
		}

		[TestMethod]
		public void DurationInMonths_SameMonth_ReturnsZero()
		{
			// Arrange: A gap within the same calendar month.
			var unemployment = new UnemploymentPeriod(
				startDate: new DateTime(2025, 8, 1),
				endDate: new DateTime(2025, 8, 31),
				context: "Test Context",
				previousJob: previousJob
			);

			// Act
			int months = unemployment.DurationInMonths();

			// Assert
			Assert.AreEqual(0, months, "Periods within the same calendar month should be 0.");
		}

		[TestMethod]
		public void DurationInMonths_PartialMonth_RoundsDownToZero()
		{
			// Arrange: A gap that crosses a month boundary but is less than a full month.
			var unemployment = new UnemploymentPeriod(
				startDate: new DateTime(2025, 8, 15),
				endDate: new DateTime(2025, 9, 10),
				context: "Test Context",
				previousJob: previousJob
			);

			// Act
			int months = unemployment.DurationInMonths();

			// Assert
			Assert.AreEqual(0, months, "Periods spanning less than a full calendar month should be 0.");
		}

		[TestMethod]
		public void DurationInMonths_ExactMonth_RoundsDownToZero()
		{
			// Arrange: Exactly one month apart but the end day is before the start day.
			var unemployment = new UnemploymentPeriod(
				startDate: new DateTime(2025, 8, 15),
				endDate: new DateTime(2025, 9, 14),
				context: "Test Context",
				previousJob: previousJob
			);

			// Act
			int months = unemployment.DurationInMonths();

			// Assert
			Assert.AreEqual(0, months, "A period exactly one month apart (day-wise) should be 0.");
		}

		[TestMethod]
		public void DurationInMonths_MultipleFullMonths_ReturnsCorrectCount()
		{
			// Arrange: A gap spanning multiple full calendar months.
			var unemployment = new UnemploymentPeriod(
				startDate: new DateTime(2025, 1, 15),
				endDate: new DateTime(2025, 3, 14),
				context: "Test Context",
				previousJob: previousJob
			);

			// Act
			int months = unemployment.DurationInMonths();

			// Assert
			Assert.AreEqual(1, months, "Jan 15 to Mar 14 is 1 full calendar month.");
		}

		[TestMethod]
		public void DurationInMonths_LastDayOfMonth_ReturnsCorrectMonths()
		{
			// Arrange: Jan 31st to Feb 28th should be one full month.
			var unemployment = new UnemploymentPeriod(
				startDate: new DateTime(2025, 1, 31),
				endDate: new DateTime(2025, 2, 28),
				context: "Test Context",
				previousJob: previousJob
			);

			// Act
			int months = unemployment.DurationInMonths();

			// Assert
			Assert.AreEqual(1, months, "Jan 31st to Feb 28th is one full calendar month.");
		}

		[TestMethod]
		public void DurationInMonths_OneDayShortOfFullMonth_ReturnsZero()
		{
			// Arrange: Jan 31st to Feb 27th should be zero full months.
			var unemployment = new UnemploymentPeriod(
				startDate: new DateTime(2025, 1, 31),
				endDate: new DateTime(2025, 2, 27),
				context: "Test Context",
				previousJob: previousJob
			);

			// Act
			int months = unemployment.DurationInMonths();

			// Assert
			Assert.AreEqual(0, months, "Jan 31st to Feb 27th is less than one full month.");
		}

		[TestMethod]
		public void DurationInMonths_MultipleFullMonthsWithLastDay_ReturnsCorrectCount()
		{
			// Arrange: Jan 31st to Mar 31st should be two full months.
			var unemployment = new UnemploymentPeriod(
				startDate: new DateTime(2025, 1, 31),
				endDate: new DateTime(2025, 3, 31),
				context: "Test Context",
				previousJob: previousJob
			);

			// Act
			int months = unemployment.DurationInMonths();

			// Assert
			Assert.AreEqual(2, months, "Jan 31st to Mar 31st is two full calendar months.");
		}
	}
}
