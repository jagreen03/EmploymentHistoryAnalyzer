using System;
using System.Collections.Generic;
using System.Text;

namespace EmploymentHistory.Core
{
	public static class ExceptionMessages
	{
		public const string StartDateBeforeEndDate = "The start date must be before the end date.";
		public const string InvalidOperation = "This operation is not valid in the current state.";
		// Add more as needed
	}

	// Usage:
	// throw new ArgumentException(ExceptionMessages.StartDateBeforeEndDate, nameof(endDate));

}
