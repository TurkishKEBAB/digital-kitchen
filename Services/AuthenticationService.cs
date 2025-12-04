using Kiler.Models;
using System.Security.Cryptography;
using System.Text;

namespace Kiler.Services
{
	public interface IAuthenticationService
	{
		bool Login(string email, string password, out User? user);
		bool Register(string firstName, string lastName, string email, string password, out User? user);
		void SetUserSession(HttpContext context, User user);
		User? GetUserFromSession(HttpContext context);
		void ClearSession(HttpContext context);
		bool UserExists(string email);
	}

	public class AuthenticationService : IAuthenticationService
	{
		// Basit in-memory veritabanı (gerçek projede Entity Framework kullanın)
		private static List<User> Users = new List<User>
		{
			new User
			{
				Id = 1,
				FirstName = "Admin",
				LastName = "User",
				Email = "admin@kiler.com",
				PasswordHash = HashPassword("admin123"),
				Role = UserRole.Admin,
				IsActive = true,
				CreatedAt = DateTime.Now.AddMonths(-6),
				LastLogin = DateTime.Now.AddHours(-2)
			},
			new User
			{
				Id = 2,
				FirstName = "Editor",
				LastName = "User",
				Email = "editor@kiler.com",
				PasswordHash = HashPassword("editor123"),
				Role = UserRole.Editor,
				IsActive = true,
				CreatedAt = DateTime.Now.AddMonths(-3),
				LastLogin = DateTime.Now.AddDays(-1)
			}
		};

		private static int NextUserId = 3;

		public bool Login(string email, string password, out User? user)
		{
			user = null;

			var existingUser = Users.FirstOrDefault(u => u.Email == email && u.IsActive);
			if (existingUser == null)
				return false;

			if (!VerifyPassword(password, existingUser.PasswordHash))
				return false;

			existingUser.LastLogin = DateTime.Now;
			user = existingUser;
			return true;
		}

		public bool Register(string firstName, string lastName, string email, string password, out User? user)
		{
			user = null;

			if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) ||
				string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
				return false;

			if (Users.Any(u => u.Email == email))
				return false;

			var newUser = new User
			{
				Id = NextUserId++,
				FirstName = firstName,
				LastName = lastName,
				Email = email,
				PasswordHash = HashPassword(password),
				Role = UserRole.User,
				IsActive = true,
				CreatedAt = DateTime.Now,
				LastLogin = DateTime.Now
			};

			Users.Add(newUser);
			user = newUser;
			return true;
		}

		public void SetUserSession(HttpContext context, User user)
		{
			context.Session.SetInt32("UserId", user.Id);
			context.Session.SetString("UserEmail", user.Email);
			context.Session.SetString("UserName", $"{user.FirstName} {user.LastName}");
			context.Session.SetInt32("UserRole", (int)user.Role);
			context.Session.SetString("IsLoggedIn", "true");
		}

		public User? GetUserFromSession(HttpContext context)
		{
			var userId = context.Session.GetInt32("UserId");
			if (userId == null)
				return null;

			return Users.FirstOrDefault(u => u.Id == userId);
		}

		public void ClearSession(HttpContext context)
		{
			context.Session.Clear();
		}

		public bool UserExists(string email)
		{
			return Users.Any(u => u.Email == email);
		}

		private static string HashPassword(string password)
		{
			using (var sha256 = SHA256.Create())
			{
				var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
				return Convert.ToBase64String(hashedBytes);
			}
		}

		private static bool VerifyPassword(string password, string hash)
		{
			var hashOfInput = HashPassword(password);
			return hashOfInput == hash;
		}
	}
}
