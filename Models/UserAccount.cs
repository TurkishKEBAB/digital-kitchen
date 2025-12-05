using System;
using System.ComponentModel.DataAnnotations;

namespace Kiler.Models
{
	public class UserAccount
	{
		public int Id { get; set; }

		[Required]
		[StringLength(100)]
		public string FirstName { get; set; } = string.Empty;

		[Required]
		[StringLength(100)]
		public string LastName { get; set; } = string.Empty;

		[Required]
		[EmailAddress]
		[StringLength(200)]
		public string Email { get; set; } = string.Empty;

		[Required]
		public string PasswordHash { get; set; } = string.Empty;

		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	}
}
