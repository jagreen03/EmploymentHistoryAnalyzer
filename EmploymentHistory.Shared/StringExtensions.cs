namespace EmploymentHistory.Shared
{
	public static class StringExtensions
	{
		public static string FirstPart(this string input, string separator)
		{
			// Find the index of the separator.
			int index = input.IndexOf(separator);

			// If the separator is not found, return the original string.
			if(index == -1)
			{
				return input;
			}

			// Return the substring from the beginning up to the separator's index.
			return input.Substring(0, index);
		}
	}
}
