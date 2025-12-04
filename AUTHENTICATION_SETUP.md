# Kiler - Kimlik Doğrulama ve Yetkilendirme Sistemi

## ✅ Yapılan Değişiklikler

### 1. **Model Sınıfları** (Models/)
- **`User.cs`**: Kullanıcı modeli
  - Id, FirstName, LastName, Email, PasswordHash
  - Role (User, Editor, Admin)
  - IsActive, CreatedAt, LastLogin

- **`LoginViewModel.cs`**: Login ve Register ViewModels
  - LoginViewModel: Email, Password, RememberMe
  - RegisterViewModel: FirstName, LastName, Email, Password, ConfirmPassword

### 2. **Servisler** (Services/)
- **`AuthenticationService.cs`**: Kimlik doğrulama servisi
  - Login(email, password): Kullanıcı giriş
  - Register(firstName, lastName, email, password): Kayıt
  - SetUserSession(): Session ayarla
  - GetUserFromSession(): Session'dan kullanıcı al
  - ClearSession(): Oturumu temizle
  - UserExists(): Email kontrolü
  - SHA256 şifre hashleme

### 3. **Yardımcı Sınıflar** (Helpers/)
- **`AuthorizationHelper.cs`**: Yetkilendirme kontrol fonksiyonları
  - IsAuthenticated(): Oturum açık mı?
  - IsAdmin(): Admin mi?
  - IsEditor(): Editör veya Admin mi?
  - GetUserEmail(), GetUserName(), GetUserId(), GetUserRole()

### 4. **Controller'lar**
- **`AccountController.cs`** (Güncellenmiş)
  - Login: Email/şifre doğrulaması
  - Register: Yeni kullanıcı kaydı
  - Logout: Oturumu sonlandırma
  - Rol-based redirect (Admin → Admin Dashboard, User → User Dashboard)

- **`AppController.cs`** (Güncellenmiş)
  - RequireAuth() middleware
  - Tüm endpoint'ler kimlik doğrulama gerektirir
  - AuthorizationHelper kullanır

- **`AdminController.cs`** (Güncellenmiş)
  - RequireAdmin() middleware
  - Sadece Admin ve Editor erişimine açık
  - Forbid() yanıtı yetkisiz kullanıcılara
  - Dashboard action eklendi

### 5. **Program.cs** (Güncellenmiş)
- AuthenticationService registration
- Session konfigürasyonu (30 dakika timeout)

### 6. **Views**
- **`_Layout.cshtml`** (Güncellenmiş)
  - Kullanıcı bilgisi header'da gösterilir
  - Rol badge (Admin/Editör/Kullanıcı)
  - Admin paneli linki (sadece Admin/Editör)

- **`Account/Login.cshtml`** (Güncellenmiş)
  - ViewModel validation
  - Demo hesapları gösterimi
  - Hata mesajları

- **`Account/Register.cshtml`** (Güncellenmiş)
  - ViewModel validation
  - Şifre eşleşme kontrolü
  - Hata mesajları

- **`Admin/Dashboard.cshtml`** (Yeni)
  - Admin paneli ana sayfa
  - İstatistikler (Tarifleri, Kullanıcılar, Kategoriler)
  - Admin-only kısıtlamalar

## 📝 Demo Hesapları

```
Admin Hesabı:
- Email: admin@kiler.com
- Password: admin123
- Rol: Admin

Editör Hesabı:
- Email: editor@kiler.com
- Password: editor123
- Rol: Editor

Yeni Kullanıcı:
- Register sayfasından yeni hesap oluşturabilirsiniz
- Varsayılan rol: User (Kullanıcı)
```

## 🔒 Güvenlik Özellikleri

1. **Parola Hashleme**: SHA256 ile hashlenen parolalar
2. **Session Yönetimi**: 30 dakika timeout
3. **CSRF Koruma**: AntiForgeryToken
4. **Role-Based Access Control (RBAC)**:
   - `User`: Normal kullanıcı işlemleri
   - `Editor`: Tarif onaylama/reddetme
   - `Admin`: Tüm sistem işlemleri

5. **Endpoint Koruması**:
   - App Controller: Kimlik doğrulama gerekli
   - Admin Controller: Sadece Admin/Editor

## 🔄 İş Akışı

### Login Akışı
1. Kullanıcı Login sayfasına gider
2. Email ve şifre girer
3. AuthenticationService şifreyi doğrular
4. Başarılıysa: Session set edilir, Rol'e göre redirect
5. Başarısızsa: Hata mesajı gösterilir

### Register Akışı
1. Kullanıcı Register sayfasına gider
2. Ad, Soyad, Email, Şifre girer
3. AuthenticationService kontrol eder (email var mı?)
4. Yeni kullanıcı oluşturur (Rol: User)
5. Session set edilir, Dashboard'a redirect

### Protected Pages
- `/App/*`: Tüm sayfalar kimlik doğrulama gerekli
- `/Admin/*`: Sadece Admin/Editor erişebilir

## 📦 In-Memory Database Notu

Şu anda veriler **in-memory** (RAM) saklanmaktadır. Üretim ortamı için:

1. **Entity Framework Core** kullanılmalı
2. **SQL Server / PostgreSQL** veritabanı kurulmalı
3. Password hashing: **bcrypt** veya **Argon2** kullanılmalı
4. **Refresh Token** implementasyonu eklenmeli
5. **2FA (Two-Factor Authentication)** eklenebilir

## 🚀 Sonraki Adımlar

- [ ] Veritabanı entegrasyonu (Entity Framework Core)
- [ ] İleri tarih logları (Audit Trail)
- [ ] Email doğrulama
- [ ] Şifre sıfırlama
- [ ] İki faktörlü kimlik doğrulama
- [ ] OAuth integrasyon (Google, Facebook)
- [ ] Kapsamlı unit test'ler
