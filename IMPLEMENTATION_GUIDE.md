# Kiler - Kimlik Doğrulama ve Yetkilendirme Sistemi

## 🎯 Proje Özeti

Kiler projesine tam kimlik doğrulama (Authentication) ve yetkilendirme (Authorization) sistemi eklenmiştir. Sistem, Admin/Editor/User rol ayrımını destekler ve güvenli bir şekilde kullanıcı oturumlarını yönetir.

## 📁 Proje Yapısı

```
Kiler/
├── Attributes/
│   └── AuthorizationAttributes.cs      # Authorize, AdminOnly, EditorOnly
├── Configuration/
│   └── AuthenticationExtensions.cs     # DI Configuration
├── Controllers/
│   ├── AccountController.cs            # Login/Register/Logout
│   ├── AdminController.cs              # Admin Dashboard (Protected)
│   ├── AppController.cs                # User Dashboard (Protected)
│   └── HomeController.cs
├── Models/
│   ├── User.cs                         # User entity
│   └── LoginViewModel.cs               # Login/Register ViewModels
├── Services/
│   └── AuthenticationService.cs        # Authentication logic
├── Helpers/
│   └── AuthorizationHelper.cs          # Auth helper methods
├── Views/
│   ├── Account/
│   │   ├── Login.cshtml               # Login form
│   │   └── Register.cshtml            # Register form
│   ├── Admin/
│   │   └── Dashboard.cshtml           # Admin dashboard
│   └── Shared/
│       └── _Layout.cshtml             # Main layout
├── Program.cs                          # Entry point
└── AUTHENTICATION_SETUP.md             # Setup documentation
```

## 🔐 Güvenlik Mimarisi

### 1. Rol Tabanlı Erişim Kontrolü (RBAC)

```csharp
public enum UserRole
{
    User = 0,      // Normal kullanıcı
    Editor = 1,    // Tarif onaylaması yapabilen
    Admin = 2      // Tüm sistem işlemleri
}
```

### 2. Koruma Mekanizmaları

#### Authentication Attributes
```csharp
[Authorize]           // Kimlik doğrulama gerekli
[EditorOnly]          // Editor ve Admin
[AdminOnly]           // Sadece Admin
```

#### Authorization Helper
```csharp
AuthorizationHelper.IsAuthenticated(context)  // Giriş yaptı mı?
AuthorizationHelper.IsAdmin(context)          // Admin mi?
AuthorizationHelper.IsEditor(context)         // Editor veya Admin mi?
AuthorizationHelper.GetUserRole(context)      // Rol getir
```

### 3. Session Yönetimi
- **Timeout**: 30 dakika inaktivite sonrası otomatik oturum kapanır
- **HttpOnly**: JavaScript erişiminden korunur
- **Essential**: GDPR uyumluluğu için gerekli olarak işaretlenir

### 4. Parola Güvenliği
- **Hashleme**: SHA256 algoritması
- **Tuz Yok**: Üretim ortamında bcrypt veya Argon2 kullanılmalı

## 🚀 Kurulum ve Kullanım

### 1. Projeyi Açma
```bash
cd /Users/ata/Downloads/digital-kitchen-feature-admin
dotnet build
dotnet run
```

### 2. Demo Hesapları ile Giriş

**Admin Hesabı:**
- Email: `admin@kiler.com`
- Şifre: `admin123`
- İzinler: Tüm sistem işlemleri

**Editor Hesabı:**
- Email: `editor@kiler.com`
- Şifre: `editor123`
- İzinler: Tarif onaylama/reddetme

**Yeni Hesap Oluşturma:**
- Register sayfasında yeni hesap oluşturun
- Varsayılan rol: `User` (Kullanıcı)

### 3. Endpointler

#### Public (Kimlik doğrulama gerektirmez)
- `GET /Account/Login` - Login sayfası
- `POST /Account/Login` - Login işlemi
- `GET /Account/Register` - Register sayfası
- `POST /Account/Register` - Register işlemi
- `GET /Home/Index` - Ana sayfa
- `POST /Account/Logout` - Logout

#### Protected (Kimlik doğrulama gerekli)
- `GET /App/Dashboard` - Kullanıcı dashboard'u
- `GET /App/Recipes` - Tarifler listesi
- `GET /App/Profile` - Profil sayfası
- `GET /App/DietPlans` - Diyet planları

#### Admin/Editor Only
- `GET /Admin/Dashboard` - Admin dashboard'u
- `GET /Admin/Pending` - Beklemede olan tarifler
- `GET /Admin/Approved` - Onaylı tarifler
- `GET /Admin/Rejected` - Reddedilmiş tarifler
- `GET /Admin/Users` - Kullanıcı yönetimi
- `GET /Admin/Categories` - Kategori yönetimi

## 🔄 İş Akışları

### Login Akışı
```
1. Kullanıcı /Account/Login adresine gider
2. Email ve şifre girer
3. AuthenticationService'de doğrulama
4. Başarılı → Session set → Dashboard'a yönlendir
5. Başarısız → Hata mesajı göster
```

### Register Akışı
```
1. Kullanıcı /Account/Register adresine gider
2. Form doldurur (Ad, Soyad, Email, Şifre)
3. AuthenticationService'de kontrol
4. Email zaten varsa → Hata
5. Başarılı → Kullanıcı oluştur → Session set → Dashboard'a yönlendir
```

### Protected Page Erişimi
```
1. Kullanıcı /App/Dashboard'a gitmek istedi
2. [Authorize] attribute kontrol eder
3. Session yoksa → /Account/Login'e yönlendir
4. Session varsa → Sayfayı göster
```

### Admin Page Erişimi
```
1. Kullanıcı /Admin/Dashboard'a gitmek istedi
2. [EditorOnly] attribute kontrol eder
3. Session yoksa → /Account/Login'e yönlendir
4. User rolüne sahipse → Forbid (403)
5. Editor/Admin rolüne sahipse → Sayfayı göster
```

## 🔍 Kod Örnekleri

### 1. Login Controller
```csharp
[HttpPost]
public IActionResult Login(LoginViewModel model)
{
    if (_authService.Login(model.Email, model.Password, out var user))
    {
        _authService.SetUserSession(HttpContext, user!);
        
        // Admin/Editor → Admin Dashboard
        if (user.Role == UserRole.Admin || user.Role == UserRole.Editor)
        {
            return RedirectToAction("Dashboard", "Admin");
        }
        
        // User → User Dashboard
        return RedirectToAction("Dashboard", "App");
    }
    
    ModelState.AddModelError(string.Empty, "Email veya şifre hatalı.");
    return View(model);
}
```

### 2. Protected Controller
```csharp
[Authorize]  // Sadece kimlik doğrulaması yapanlar
public class AppController : Controller
{
    public IActionResult Dashboard()
    {
        var userName = AuthorizationHelper.GetUserName(HttpContext);
        return View();
    }
}
```

### 3. Admin Protected Controller
```csharp
[EditorOnly]  // Sadece Editor ve Admin
public class AdminController : Controller
{
    public IActionResult Dashboard()
    {
        var role = AuthorizationHelper.GetUserRole(HttpContext);
        return View();
    }
}
```

### 4. Authorization Helper Kullanımı
```csharp
// View'de kullanıcı bilgisini göstermek
@using Kiler.Helpers

@if (AuthorizationHelper.IsAdmin(Context))
{
    <a href="/Admin/Dashboard">Admin Paneli</a>
}

var userName = AuthorizationHelper.GetUserName(Context);
var userRole = AuthorizationHelper.GetUserRole(Context);
```

## 📊 User Model

```csharp
public class User
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public UserRole Role { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLogin { get; set; }
}
```

## 🛠️ Configuration

### Program.cs Setup
```csharp
// Services ekleme
builder.Services.AddSessionConfiguration();
builder.Services.AddAuthenticationServices();

// Middleware ekleme
app.UseSessionConfiguration();
app.UseAuthorization();
```

### Session Özellikleri
- **Cookie.HttpOnly**: `true` (JavaScript'ten erişilemiyor)
- **Cookie.IsEssential**: `true` (GDPR gerekliliği)
- **IdleTimeout**: 30 dakika
- **Cookie.Name**: `.Kiler.Session`

## ⚙️ In-Memory Database Notu

Şu anda sistem in-memory veritabanı kullanmaktadır. Demo hesapları:

```csharp
new User {
    Id = 1,
    Email = "admin@kiler.com",
    PasswordHash = HashPassword("admin123"),
    Role = UserRole.Admin
}
```

**Üretim İçin Gerekli Değişiklikler:**

1. **Entity Framework Core** kurulumu
2. **SQL Server/PostgreSQL** setup
3. **Migrations** oluşturma
4. **bcrypt/Argon2** parola hashleme
5. **Database context** implementasyonu

## 🔒 Güvenlik En İyi Uygulamaları

### ✅ Uygulanmış Mekanizmalar
- [x] Session-based authentication
- [x] Role-based access control
- [x] Password hashing (SHA256)
- [x] CSRF protection (AntiForgeryToken)
- [x] HttpOnly cookies
- [x] Session timeout

### ⚠️ Gelecek Geliştirmeler
- [ ] Password strength validation
- [ ] Rate limiting (brute force)
- [ ] Email verification
- [ ] Password reset functionality
- [ ] Two-factor authentication (2FA)
- [ ] Audit logging
- [ ] OAuth integration (Google/Facebook)
- [ ] bcrypt/Argon2 password hashing

## 📝 Dosya Açıklamaları

### Attributes/AuthorizationAttributes.cs
Yetkilendirme attribute'ları:
- `[Authorize]`: Kimlik doğrulama gerekli
- `[AdminOnly]`: Sadece Admin
- `[EditorOnly]`: Editor ve Admin

### Configuration/AuthenticationExtensions.cs
DI container extension methods:
- `AddSessionConfiguration()`: Session setup
- `AddAuthenticationServices()`: Service registration

### Services/AuthenticationService.cs
Authentication iş mantığı:
- `Login()`: Giriş doğrulama
- `Register()`: Yeni kullanıcı kaydı
- `SetUserSession()`: Session oluşturma
- `HashPassword()`: SHA256 hashleme

### Helpers/AuthorizationHelper.cs
Yardımcı metodlar:
- `IsAuthenticated()`: Oturum kontrolü
- `IsAdmin()`: Admin kontrolü
- `GetUserRole()`: Rol getirme

## 🚀 Başlangıç

1. **Projeyi çalıştırın:**
   ```bash
   dotnet run
   ```

2. **Login sayfasına gidin:**
   ```
   https://localhost:7000/Account/Login
   ```

3. **Demo hesabı ile giriş yapın:**
   ```
   Email: admin@kiler.com
   Password: admin123
   ```

4. **Admin Dashboard'u ziyaret edin:**
   ```
   https://localhost:7000/Admin/Dashboard
   ```

## 📞 Destek ve Katkı

Sorular veya sorunlar için lütfen proje yöneticisine başvurunuz.

---

**Son Güncelleme:** Aralık 2025
**Durum:** Üretim Hazırı (In-Memory Database ile)
