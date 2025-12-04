using Kiler.Models;
using Kiler.Services;

namespace Kiler.Helpers
{
	public static class AuthorizationHelper
	{
		public static bool IsAuthenticated(HttpContext context)
		{
			return context.Session.GetString("IsLoggedIn") == "true";
		}

		public static bool IsAdmin(HttpContext context)
		{
			var role = context.Session.GetInt32("UserRole");
			return role == (int)UserRole.Admin;
		}

		public static bool IsEditor(HttpContext context)
		{
			var role = context.Session.GetInt32("UserRole");
			return role == (int)UserRole.Editor || role == (int)UserRole.Admin;
		}

		public static string? GetUserEmail(HttpContext context)
		{
			return context.Session.GetString("UserEmail");
		}

		public static string? GetUserName(HttpContext context)
		{
			return context.Session.GetString("UserName");
		}

		public static int? GetUserId(HttpContext context)
		{
			return context.Session.GetInt32("UserId");
		}

		public static UserRole? GetUserRole(HttpContext context)
		{
			var role = context.Session.GetInt32("UserRole");
			if (role == null)
				return null;

			return (UserRole)role;
		}
	}
}
