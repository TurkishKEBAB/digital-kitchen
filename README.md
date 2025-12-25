TR
==

Kiler MVC Uygulamasi - Veritabani Kurulumu
-----------------------------------------

Bu proje Entity Framework Core kullanarak SQL Server uzerinde calisir. Veritabani otomatik olusmazsa asagidaki adimlarla `KilerContext` icin gerekli tablolar hazirlanabilir.

Onkosullar
---------
- .NET 8.0 SDK (Visual Studio 2022 icinde veya ayri olarak kurulu olmalidir).
- SQL Server Express / LocalDB veya erisebildiginiz herhangi bir SQL Server ornegi.
- EF Core CLI araci: `dotnet tool install --global dotnet-ef` (daha once kuruluysa tekrar etmeniz gerekmez).
- SQL Server Management Studio

Adimlar
-------
1. Proje kok dizinine gidin  
   `cd D:\digital-kitchen\digital-kitchen`

2. `appsettings.json` icindeki `ConnectionStrings:DefaultConnection` degerini kendi SQL Server ortaminiza gore guncelleyin. Varsayilan baglanti:  
   `Server=localhost;Database=KilerDB;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True`

3. EF Core CLI aracini kullanarak mevcut tum migrasyonlari uygulayin:  
   `dotnet ef database update --project Kiler.csproj`

   Visual Studio Paket Yoneticisi Konsolu'nu tercih ediyorsaniz `Kiler` projesini varsayilan olarak secip `Update-Database` komutunu calistirabilirsiniz.

4. Komut basariyla tamamlandiginda SQL Server'da `KilerDB` (veya baglanti dizesinde belirttiginiz ad) olusur ve `Recipes`, `Ingredients`, `RecipeSteps`, `RecipeComments`, `Categories`, `UserAccounts` tablolar dahil tum sema migrasyonlari uygulanir.

5. Uygulamayi calistirirken admin oturumu acmak icin `appsettings.json` altinda yer alan `AdminAccount` bolumundeki e-posta/parolayi kullanabilirsiniz. Normal kullanici kayitlari arayuzden olusturulur ve `UserAccounts` tablosuna kaydedilir.

Ek
--
- `dotnet ef` komutunu calistirirken "No executable found" hatasi alirsaniz yukaridaki onkosul adimindaki gibi araci kurdugunuzdan emin olun ve terminali yeniden acin.
- SQL Server'a baglanilamiyorsa baglanti dizesinde `Server`, `Database`, `Trusted_Connection` gibi parametreleri ortaminiza gore duzenleyin; gerekiyorsa `User ID` / `Password` ekleyin.

Bu adimlari tamamladiktan sonra proje veritabaniyla birlikte sorunsuz calisir.

ENG
===

Kiler MVC Application - Database Setup
--------------------------------------

This project runs on SQL Server via Entity Framework Core. If the database is not created automatically, follow the steps below to prepare the required tables for `KilerContext`.

Prerequisites
-------------
- .NET 8.0 SDK (installed either with Visual Studio 2022 or separately).
- SQL Server Express / LocalDB or any SQL Server instance you can access.
- EF Core CLI tool: `dotnet tool install --global dotnet-ef` (skip if already installed).
- SQL Server Management Studio

Steps
-----
1. Navigate to the project root directory  
   `cd D:\digital-kitchen\digital-kitchen`

2. Update `ConnectionStrings:DefaultConnection` in `appsettings.json` to match your SQL Server environment. Default string:  
   `Server=localhost;Database=KilerDB;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True`

3. Apply all existing migrations with the EF Core CLI:  
   `dotnet ef database update --project Kiler.csproj`

   If you prefer the Visual Studio Package Manager Console, set `Kiler` as the default project and run `Update-Database`.

4. When the command completes successfully, SQL Server will host `KilerDB` (or the name specified in the connection string) and migrations will create tables such as `Recipes`, `Ingredients`, `RecipeSteps`, `RecipeComments`, `Categories`, and `UserAccounts`.

5. To sign in as admin, use the credentials under the `AdminAccount` section of `appsettings.json`. Regular user accounts are created from the UI and stored in `UserAccounts`.

Extras
------
- If `dotnet ef` reports "No executable found", ensure the tool is installed per the prerequisite step and reopen the terminal.
- If SQL Server cannot be reached, tweak `Server`, `Database`, or `Trusted_Connection` fields; include `User ID` / `Password` when needed.

Once these steps are complete, the project runs smoothly with the database in place.
