using Kiler.Services;

namespace Kiler.Configuration
{
	/// <summary>
	/// Authentication ve Authorization servisleri için extension methods
	/// </summary>
	public static class AuthenticationExtensions
	{
		/// <summary>
		/// Authentication servislerini DI container'a ekler
		/// </summary>
		public static IServiceCollection AddAuthenticationServices(this IServiceCollection services)
		{
			services.AddScoped<IAuthenticationService, AuthenticationService>();
			return services;
		}

		/// <summary>
		/// Session yapılandırmasını ekler
		/// </summary>
		public static IServiceCollection AddSessionConfiguration(this IServiceCollection services)
		{
			services.AddDistributedMemoryCache();
			services.AddSession(options =>
			{
				options.Cookie.HttpOnly = true;
				options.Cookie.IsEssential = true;
				options.IdleTimeout = TimeSpan.FromMinutes(30);
				options.Cookie.Name = ".Kiler.Session";
			});
			return services;
		}

		/// <summary>
		/// Session middleware'ini pipeline'a ekler
		/// </summary>
		public static IApplicationBuilder UseSessionConfiguration(this IApplicationBuilder app)
		{
			app.UseSession();
			return app;
		}
	}
}
