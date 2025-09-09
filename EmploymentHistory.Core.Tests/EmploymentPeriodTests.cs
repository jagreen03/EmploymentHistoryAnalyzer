using EmploymentHistory.Core;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using System;

namespace EmploymentHistory.Core.Tests
{
	// A helper class to test the abstract EmploymentPeriod's constructor logic.
	public class TestEmploymentPeriod : EmploymentPeriod
	{
		public TestEmploymentPeriod(DateTime startDate, DateTime endDate) : base(startDate, endDate) { }
	}

	[TestClass]
	public class EmploymentPeriodTests
	{
		[TestMethod]
		public void Constructor_ValidDates_SetsPropertiesCorrectly()
		{
			// Arrange
			var startDate = new DateTime(2025, 1, 1);
			var endDate = new DateTime(2025, 2, 1);

			// Act
			var period = new TestEmploymentPeriod(startDate, endDate);

			// Assert
			Assert.AreEqual(startDate, period.StartDate);
			Assert.AreEqual(endDate, period.EndDate);
		}

		[TestMethod]
		[ExpectedException(typeof(ArgumentException))]
		public void Constructor_EndDateBeforeStartDate_ThrowsArgumentException()
		{
			// Arrange
			var startDate = new DateTime(2025, 2, 1);
			var endDate = new DateTime(2025, 1, 1);

			// Act & Assert
			new TestEmploymentPeriod(startDate, endDate);
		}
	}
}
