# Kimlik Doğrulama Sistemi - Test Senaryoları

## ✅ Test Edilmesi Gereken Özellikler

### 1. Login Fonksiyonları

#### Test 1.1: Başarılı Admin Girişi
```
Adımlar:
1. /Account/Login'e git
2. Email: admin@kiler.com
3. Şifre: admin123
4. Submit et

Beklenen Sonuç:
✓ Başarı mesajı gösterilir
✓ /Admin/Dashboard'a yönlendirilir
✓ Header'da "Admin" badge gösterilir
✓ Session set edilmiş olur
```

#### Test 1.2: Başarılı Editor Girişi
```
Adımlar:
1. /Account/Login'e git
2. Email: editor@kiler.com
3. Şifre: editor123
4. Submit et

Beklenen Sonuç:
✓ Başarı mesajı gösterilir
✓ /Admin/Dashboard'a yönlendirilir
✓ Header'da "Editör" badge gösterilir
```

#### Test 1.3: Hatalı Şifre
```
Adımlar:
1. /Account/Login'e git
2. Email: admin@kiler.com
3. Şifre: yanlıs123
4. Submit et

Beklenen Sonuç:
✗ "Email veya şifre hatalı." mesajı gösterilir
✗ Session oluşturulmaz
✗ Login sayfasında kalır
```

#### Test 1.4: Mevcut Olmayan Email
```
Adımlar:
1. /Account/Login'e git
2. Email: yok@example.com
3. Şifre: anypassword
4. Submit et

Beklenen Sonuç:
✗ "Email veya şifre hatalı." mesajı gösterilir
✗ Session oluşturulmaz
```

#### Test 1.5: Zaten Login'i Durumda Login Sayfasına Gitmek
```
Adımlar:
1. Admin olarak login ol
2. /Account/Login'e git

Beklenen Sonuç:
✓ /App/Dashboard'a yönlendirilir (admin için /Admin/Dashboard)
```

### 2. Register Fonksiyonları

#### Test 2.1: Başarılı Kayıt
```
Adımlar:
1. /Account/Register'a git
2. Ad: Ahmet
3. Soyad: Yılmaz
4. Email: ahmet@example.com
5. Şifre: secure123
6. Şifre Onayı: secure123
7. Submit et

Beklenen Sonuç:
✓ Başarı mesajı gösterilir
✓ /App/Dashboard'a yönlendirilir
✓ Kullanıcı rol: "User" (Normal kullanıcı)
✓ Session oluşturulur
✓ Header'da "Kullanıcı" badge gösterilir
```

#### Test 2.2: Zaten Kayıtlı Email
```
Adımlar:
1. /Account/Register'a git
2. Ad: Fatih
3. Soyad: Kara
4. Email: admin@kiler.com (zaten var)
5. Şifre: secure123
6. Şifre Onayı: secure123
7. Submit et

Beklenen Sonuç:
✗ "Bu email adresi zaten kayıtlı." mesajı gösterilir
✗ Yeni kullanıcı oluşturulmaz
```

#### Test 2.3: Şifreler Eşleşmiyor
```
Adımlar:
1. /Account/Register'a git
2. Form doldur
3. Şifre: secure123
4. Şifre Onayı: different456
5. Submit et

Beklenen Sonuç:
✗ "Şifreler eşleşmiyor." mesajı gösterilir
✗ Kayıt yapılmaz
```

#### Test 2.4: Kısa Şifre
```
Adımlar:
1. /Account/Register'a git
2. Ad: Ali
3. Soyad: Demir
4. Email: ali@example.com
5. Şifre: 123 (4 karakter)
6. Şifre Onayı: 123
7. Submit et

Beklenen Sonuç:
✗ "Şifre en az 6 karakter olmalıdır." mesajı gösterilir
```

#### Test 2.5: Boş Alanlar
```
Adımlar:
1. /Account/Register'a git
2. Boş form gönder

Beklenen Sonuç:
✗ Gerekli alan hataları gösterilir
✗ Kayıt yapılmaz
```

### 3. Logout Fonksiyonları

#### Test 3.1: Başarılı Logout
```
Adımlar:
1. Admin olarak login ol
2. Header'daki "Çıkış Yap" butonuna tıkla
3. Submit et

Beklenen Sonuç:
✓ "Başarıyla çıkış yaptınız." mesajı gösterilir
✓ /Home/Index'e yönlendirilir
✓ Session temizlenir
✓ Çıkış yaptıktan sonra /App/Dashboard'a giremez (login gerekli)
```

#### Test 3.2: Logout Sonrası Protected Page Erişimi
```
Adımlar:
1. Admin olarak login ol
2. /App/Dashboard'ı ziyaret et (başarılı)
3. Logout et
4. /App/Dashboard'ı tekrar ziyaret et

Beklenen Sonuç:
✓ /Account/Login'e yönlendirilir
```

### 4. Role-Based Access Control

#### Test 4.1: User Admin Sayfasına Erişmeye Çalışır
```
Adımlar:
1. Normal kullanıcı olarak login ol (email: user@example.com)
2. /Admin/Dashboard'a gitmeye çalış

Beklenen Sonuç:
✗ Forbid (403) hatası gösterilir
✗ Sayfaya erişim engellenir
```

#### Test 4.2: Editor Admin Sayfasına Erişebilir
```
Adımlar:
1. Editor olarak login ol (email: editor@kiler.com)
2. /Admin/Dashboard'a git

Beklenen Sonuç:
✓ Sayfaya erişim izni verilir
✓ Dashboard yüklenir
```

#### Test 4.3: Admin Sayfasında "Admin Özel İşlemler" Gösterilir
```
Adımlar:
1. Admin olarak login ol
2. /Admin/Dashboard'u açıkla

Beklenen Sonuç:
✓ "Admin Özel İşlemler" section görülür
✓ Admin-only işlemler listelenir
```

#### Test 4.4: Editor Sayfasında "Admin Özel İşlemler" Gösterilmez
```
Adımlar:
1. Editor olarak login ol
2. /Admin/Dashboard'u aç

Beklenen Sonuç:
✓ "Admin Özel İşlemler" section gösterilmez
```

### 5. Navigation ve UI

#### Test 5.1: Giriş Yapmamış Durumda Navigation
```
Adımlar:
1. /Home/Index'e git (oturum açmadan)
2. Header'ı kontrol et

Beklenen Sonuç:
✓ "Giriş Yap" linki görülür
✓ "Kayıt Ol" butonu görülür
✓ "Yeni Tarif Ekle" butonu görülmez
✓ "Çıkış Yap" butonu görülmez
```

#### Test 5.2: Giriş Yapıldığında Navigation
```
Adımlar:
1. Admin olarak login ol
2. Header'ı kontrol et

Beklenen Sonuç:
✓ "Giriş Yap" linki görülmez
✓ "Kayıt Ol" butonu görülmez
✓ "Yeni Tarif Ekle" butonu görülür
✓ "Çıkış Yap" butonu görülür
✓ "Yönetim Paneli" linki görülür
✓ Kullanıcı adı ve role badge gösterilir
```

#### Test 5.3: User Girişinde Navigation
```
Adımlar:
1. Normal kullanıcı olarak login ol
2. Header'ı kontrol et

Beklenen Sonuç:
✓ "Yönetim Paneli" linki görülmez
✓ Role badge: "Kullanıcı" gösterilir
```

### 6. Session Yönetimi

#### Test 6.1: 30 Dakika Timeout
```
Adımlar:
1. Admin olarak login ol
2. 30+ dakika bekle
3. Herhangi bir sayfayı refresh et

Beklenen Sonuç:
✓ Session timeout olur
✓ /Account/Login'e yönlendirilir
```

#### Test 6.2: HttpOnly Cookie
```
Adımlar:
1. Admin olarak login ol
2. Browser console'unda şunu çalıştır:
   document.cookie

Beklenen Sonuç:
✗ Session cookie gösterilmez (HttpOnly olduğu için)
✓ Güvenlik sağlanmış
```

### 7. Form Validations

#### Test 7.1: Email Format Validasyonu
```
Adımlar:
1. /Account/Login'e git
2. Email: invalidemail (@ yok)
3. Submit et

Beklenen Sonuç:
✗ "Geçerli bir email girin." mesajı gösterilir
```

#### Test 7.2: CSRF Token Kontrolü
```
Adımlar:
1. /Account/Login'i HTML olarak kaydet
2. CSRF token'ı kaldır
3. Form gönder

Beklenen Sonuç:
✗ "Antiforgery token validation failed." hatası
✓ CSRF saldırısı engellenir
```

## 📋 Otomatik Test Komutları (İleride Eklenecek)

```csharp
[TestFixture]
public class AuthenticationTests
{
    [Test]
    public void Login_WithValidCredentials_ShouldSucceed() { }
    
    [Test]
    public void Login_WithInvalidPassword_ShouldFail() { }
    
    [Test]
    public void Register_WithExistingEmail_ShouldFail() { }
    
    [Test]
    public void Admin_RestrictedPage_UserShouldGetForbid() { }
    
    // ... daha fazla test
}
```

## ✨ Özet

- **7 kategori**, **25+ test senaryosu**
- Tüm login/register işlevleri
- Rol-tabanlı erişim kontrolü
- Session ve security
- UI ve navigation
- Form validasyonları

Tüm testleri manuel olarak veya otomatik test framework'ü ile (xUnit, NUnit) yapabilirsiniz.
