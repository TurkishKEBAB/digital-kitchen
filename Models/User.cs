namespace Kiler.Models
{
	public class User
	{
		public int Id { get; set; }
		public string FirstName { get; set; } = string.Empty;
		public string LastName { get; set; } = string.Empty;
		public string Email { get; set; } = string.Empty;
		public string PasswordHash { get; set; } = string.Empty;
		public UserRole Role { get; set; } = UserRole.User;
		public bool IsActive { get; set; } = true;
		public DateTime CreatedAt { get; set; } = DateTime.Now;
		public DateTime? LastLogin { get; set; }
	}

	public enum UserRole
	{
		User = 0,
		Editor = 1,
		Admin = 2
	}
}
