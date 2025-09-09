using System;

namespace EmploymentHistory.Shared
{
	public static class DateTimeExtensions
	{
		public static string To_yyyy_MM(this DateTime dateTime)
		{
			return dateTime.ToString("yyyy-MM");
		}
		public static string To_yyyy_MM_dd(this DateTime dateTime)
		{
			return dateTime.ToString("yyyy-MM-dd");
		}
		public static string To_MMM_SP_yyyy(this DateTime dateTime)
		{
			return dateTime.ToString("MMM yyyy");
		}
	}
}
