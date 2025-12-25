using System.ComponentModel.DataAnnotations;

namespace Kiler.Models
{
	public class LoginViewModel
	{
		[Required(ErrorMessage = "E-posta alanı zorunludur.")]
		[EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")]
		public string Email { get; set; } = string.Empty;

		[Required(ErrorMessage = "Şifre alanı zorunludur.")]
		[DataType(DataType.Password)]
		public string Password { get; set; } = string.Empty;
	}

	public class RegisterViewModel
	{
		[Required(ErrorMessage = "Adınızı girin.")]
		[StringLength(100)]
		public string FirstName { get; set; } = string.Empty;

		[Required(ErrorMessage = "Soyadınızı girin.")]
		[StringLength(100)]
		public string LastName { get; set; } = string.Empty;

		[Required(ErrorMessage = "E-posta alanı zorunludur.")]
		[EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")]
		public string Email { get; set; } = string.Empty;

		[Required(ErrorMessage = "Şifre alanı zorunludur.")]
		[StringLength(100, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
		[DataType(DataType.Password)]
		public string Password { get; set; } = string.Empty;

		[Required(ErrorMessage = "Şifre tekrar alanı zorunludur.")]
		[Compare(nameof(Password), ErrorMessage = "Şifreler eşleşmiyor.")]
		[DataType(DataType.Password)]
		public string ConfirmPassword { get; set; } = string.Empty;
	}
}
