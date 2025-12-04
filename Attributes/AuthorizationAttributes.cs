using Kiler.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Kiler.Attributes
{
	/// <summary>
	/// Sadece kimlik doğrulaması yapmış kullanıcılara erişim verir
	/// </summary>
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
	public class AuthorizeAttribute : Attribute, IAuthorizationFilter
	{
		public void OnAuthorization(AuthorizationFilterContext context)
		{
			if (!AuthorizationHelper.IsAuthenticated(context.HttpContext))
			{
				context.Result = new RedirectToActionResult("Login", "Account", null);
			}
		}
	}

	/// <summary>
	/// Sadece Admin rolüne sahip kullanıcılara erişim verir
	/// </summary>
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
	public class AdminOnlyAttribute : Attribute, IAuthorizationFilter
	{
		public void OnAuthorization(AuthorizationFilterContext context)
		{
			if (!AuthorizationHelper.IsAuthenticated(context.HttpContext))
			{
				context.Result = new RedirectToActionResult("Login", "Account", null);
			}
			else if (!AuthorizationHelper.IsAdmin(context.HttpContext))
			{
				context.Result = new ForbidResult();
			}
		}
	}

	/// <summary>
	/// Sadece Editor ve Admin rollerine sahip kullanıcılara erişim verir
	/// </summary>
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
	public class EditorOnlyAttribute : Attribute, IAuthorizationFilter
	{
		public void OnAuthorization(AuthorizationFilterContext context)
		{
			if (!AuthorizationHelper.IsAuthenticated(context.HttpContext))
			{
				context.Result = new RedirectToActionResult("Login", "Account", null);
			}
			else if (!AuthorizationHelper.IsEditor(context.HttpContext))
			{
				context.Result = new ForbidResult();
			}
		}
	}
}
