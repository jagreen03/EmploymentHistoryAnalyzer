using EmploymentHistory.Core;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using System;
using System.Collections.Generic;

namespace EmploymentHistory.Core.Tests
{
	[TestClass]
	public class JobEmploymentTests
	{
		[TestMethod]
		public void DurationInMonths_SameMonth_ReturnsOne()
		{
			// Arrange: Starts and ends in the same calendar month.
			var job = new JobEmployment(
				startDate: new DateTime(2025, 8, 1),
				endDate: new DateTime(2025, 8, 31),
				employer: "Test Employer",
				job: "Test Job",
				location: "Test Location",
				type: JobType.Contractor,
				apps: new List<SoftwareApplication>()
			);

			// Act
			int months = job.DurationInMonths();

			// Assert
			Assert.AreEqual(1, months, "Periods within the same calendar month should round up to 1 month.");
		}

		[TestMethod]
		public void DurationInMonths_PartialMonth_RoundsUpToOne()
		{
			// Arrange: Spans less than one calendar month but crosses a boundary.
			var job = new JobEmployment(
				startDate: new DateTime(2025, 8, 15),
				endDate: new DateTime(2025, 9, 10),
				employer: "Test Employer",
				job: "Test Job",
				location: "Test Location",
				type: JobType.Contractor,
				apps: new List<SoftwareApplication>()
			);

			// Act
			int months = job.DurationInMonths();

			// Assert
			Assert.AreEqual(1, months, "A partial month at the start and end should round up to 1 months.");
		}

		[TestMethod]
		public void DurationInMonths_ExactMonthToDay_RoundsUpToOne()
		{
			// Arrange: One month to the day, should return 1 month (not 2).
			var job = new JobEmployment(
				startDate: new DateTime(2025, 8, 15),
				endDate: new DateTime(2025, 9, 15),
				employer: "Test Employer",
				job: "Test Job",
				location: "Test Location",
				type: JobType.Contractor,
				apps: new List<SoftwareApplication>()
			);

			// Act
			int months = job.DurationInMonths();

			// Assert
			Assert.AreEqual(1, months, "Exactly one month to the day should round up to 1 month.");
		}

		[TestMethod]
		public void DurationInMonths_MultipleFullMonths_RoundsUpToCorrectCount()
		{
			// Arrange: Multiple full months
			var job = new JobEmployment(
				startDate: new DateTime(2025, 1, 1),
				endDate: new DateTime(2025, 3, 31),
				employer: "Test Employer",
				job: "Test Job",
				location: "Test Location",
				type: JobType.Contractor,
				apps: new List<SoftwareApplication>()
			);

			// Act
			int months = job.DurationInMonths();

			// Assert
			Assert.AreEqual(3, months, "Three full months should be 3.");
		}
	}
}
