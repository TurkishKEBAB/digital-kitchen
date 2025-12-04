# 🚀 Hızlı Başlangıç Rehberi

## 📋 1 Dakikalık Özet

✅ **Kimlik Doğrulama Sistemi Kuruldu:**
- Login/Register/Logout
- Admin/Editor/User rolleri
- Protected pages
- Session yönetimi

## ⚡ 5 Dakikalık Setup

```bash
# Projeyi başlat
cd /Users/ata/Downloads/digital-kitchen-feature-admin
dotnet build
dotnet run

# Tarayıcıda aç
https://localhost:7000
```

## 🔑 Demo Hesapları

| Rol | Email | Şifre | Dashboard |
|-----|-------|-------|-----------|
| Admin | admin@kiler.com | admin123 | /Admin |
| Editor | editor@kiler.com | editor123 | /Admin |
| User | (Register yap) | (Kendi şifren) | /App |

## 🎯 Temel Akışlar

### Giriş Yap
```
/Account/Login → Email + Şifre → /Dashboard
```

### Kayıt Ol
```
/Account/Register → Form Doldur → /Dashboard
```

### Çıkış Yap
```
Header "Çıkış Yap" → /Home
```

### Admin Paneline Git
```
Admin olarak login → Header "Yönetim Paneli"
```

## 📁 Dosya Yapısı

```
├── Controllers/
│   ├── AccountController.cs      # Login/Register
│   ├── AdminController.cs        # Admin Panel (Protected)
│   └── AppController.cs          # User Dashboard (Protected)
├── Models/
│   ├── User.cs                   # User Model
│   └── LoginViewModel.cs         # Form Models
├── Services/
│   └── AuthenticationService.cs  # Auth Logic
├── Helpers/
│   └── AuthorizationHelper.cs    # Auth Helpers
├── Attributes/
│   └── AuthorizationAttributes.cs # [Authorize], [AdminOnly]
├── Views/
│   ├── Account/
│   │   ├── Login.cshtml
│   │   └── Register.cshtml
│   ├── Admin/
│   │   └── Dashboard.cshtml
│   └── Shared/
│       └── _Layout.cshtml
└── Docs/
    ├── SETUP_SUMMARY.md
    ├── IMPLEMENTATION_GUIDE.md
    ├── TEST_SCENARIOS.md
    └── AUTHENTICATION_SETUP.md
```

## 🛡️ Güvenlik Özellikleri

✅ Session-based authentication  
✅ Role-based access control  
✅ Password hashing (SHA256)  
✅ CSRF protection  
✅ HttpOnly cookies  
✅ 30 dakika session timeout  

## 🔗 Önemli URLs

| URL | Açıklama | Gerekli |
|-----|----------|---------|
| `/` | Ana sayfa | Hayır |
| `/Account/Login` | Giriş | Hayır |
| `/Account/Register` | Kayıt | Hayır |
| `/App/Dashboard` | Kullanıcı | Evet |
| `/App/Recipes` | Tarifler | Evet |
| `/Admin/Dashboard` | Admin | Admin/Editor |
| `/Admin/Users` | Kullanıcılar | Admin/Editor |

## 💡 Kod Örnekleri

### Protected Page Yapması
```csharp
[Authorize]
public class AppController : Controller
{
    public IActionResult Dashboard()
    {
        return View();
    }
}
```

### Admin-Only Page
```csharp
[EditorOnly]
public class AdminController : Controller
{
    public IActionResult Dashboard()
    {
        return View();
    }
}
```

### View'de Rol Kontrolü
```html
@using Kiler.Helpers

@if (AuthorizationHelper.IsAdmin(Context))
{
    <a href="/Admin/Dashboard">Admin Paneli</a>
}
```

### Kullanıcı Bilgisini Almak
```csharp
var userName = AuthorizationHelper.GetUserName(HttpContext);
var userRole = AuthorizationHelper.GetUserRole(HttpContext);
var userEmail = AuthorizationHelper.GetUserEmail(HttpContext);
```

## 🧪 Hızlı Test

### Test 1: Admin Girişi
```
1. /Account/Login'e git
2. admin@kiler.com / admin123
3. /Admin/Dashboard'a yönlendir ✓
```

### Test 2: Protected Page
```
1. Logout et
2. /App/Dashboard'a git
3. /Account/Login'e yönlendir ✓
```

### Test 3: User Admin Sayfasına
```
1. Normal user olarak login
2. /Admin/Dashboard'a git
3. Forbid (403) hatası ✓
```

## 📚 Daha Fazla Bilgi İçin

- **SETUP_SUMMARY.md** - Genel özet
- **IMPLEMENTATION_GUIDE.md** - Detaylı rehber
- **TEST_SCENARIOS.md** - 25+ test senaryosu
- **AUTHENTICATION_SETUP.md** - Teknik detaylar

## ✨ Sonraki Adımlar

- [ ] Database (Entity Framework)
- [ ] Email verification
- [ ] Password reset
- [ ] 2FA
- [ ] Audit logging

## 🆘 Sorun Giderme

### "Yapı hatası" görüyorum
```bash
dotnet clean
dotnet build
```

### Login çalışmıyor
- Email doğru mu? (admin@kiler.com)
- Şifre doğru mu? (admin123)
- Session etkinmiş mi?

### Protected page'lere erişemiyorum
- Login ettiniz mi?
- Session timeout mu oldu?
- Rol yetkili mi?

## 🎉 Başardınız!

Sistemi başarıyla kurup çalıştırıyorsunuz! 

Admin paneline erişmek için:
```
📧 admin@kiler.com
🔒 admin123
```

---

**💬 Sorularınız varsa, Dokümantasyon Dosyalarını Kontrol Edin!**
