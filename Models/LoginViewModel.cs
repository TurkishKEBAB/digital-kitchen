using System.ComponentModel.DataAnnotations;

namespace Kiler.Models
{
	public class LoginViewModel
	{
		[Required(ErrorMessage = "Email alanı gereklidir.")]
		[EmailAddress(ErrorMessage = "Geçerli bir email girin.")]
		public string Email { get; set; } = string.Empty;

		[Required(ErrorMessage = "Şifre alanı gereklidir.")]
		[DataType(DataType.Password)]
		public string Password { get; set; } = string.Empty;

		[Display(Name = "Beni Hatırla")]
		public bool RememberMe { get; set; }
	}

	public class RegisterViewModel
	{
		[Required(ErrorMessage = "Ad alanı gereklidir.")]
		[StringLength(100)]
		public string FirstName { get; set; } = string.Empty;

		[Required(ErrorMessage = "Soyad alanı gereklidir.")]
		[StringLength(100)]
		public string LastName { get; set; } = string.Empty;

		[Required(ErrorMessage = "Email alanı gereklidir.")]
		[EmailAddress(ErrorMessage = "Geçerli bir email girin.")]
		public string Email { get; set; } = string.Empty;

		[Required(ErrorMessage = "Şifre alanı gereklidir.")]
		[StringLength(100, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
		[DataType(DataType.Password)]
		public string Password { get; set; } = string.Empty;

		[Required(ErrorMessage = "Şifre onayı gereklidir.")]
		[DataType(DataType.Password)]
		[Compare("Password", ErrorMessage = "Şifreler eşleşmiyor.")]
		public string ConfirmPassword { get; set; } = string.Empty;
	}
}
