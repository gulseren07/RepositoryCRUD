# MSSQL Veritabanı Kurulum ve Migrations Rehberi

## 📋 Ön Koşullar

✓ Visual Studio 2022 veya VS Code  
✓ .NET 8.0 SDK  
✓ SQL Server (Express, Developer Edition veya full)  
✓ SSMS (SQL Server Management Studio) - isteğe bağlı

## 🚀 Adım 1: Entity Framework Tools Yükle

Terminalde şu komutu çalıştır:

```powershell
dotnet tool install --global dotnet-ef
```

Versiyonunu kontrol et:
```powershell
dotnet ef
```

## 🔧 Adım 2: Bağlantı Dizesini Yapılandır

### Windows Authentication ile (Varsayılan)

`RepositoryCRUD.App/appsettings.json` dosyasını aç ve kontrollet:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=RepositoryCRUD;Integrated Security=true;TrustServerCertificate=true;"
  }
}
```

### Farklı SQL Server Örnekleri için

**SQL Server Express Named Instance:**
```json
"DefaultConnection": "Server=.\\SQLEXPRESS;Database=RepositoryCRUD;Integrated Security=true;TrustServerCertificate=true;"
```

**Remote SQL Server:**
```json
"DefaultConnection": "Server=192.168.1.100;Database=RepositoryCRUD;User Id=sa;Password=YourPassword;TrustServerCertificate=true;"
```

**SQL Server Authentication (Kullanıcı/Şifre):**
```json
"DefaultConnection": "Server=.;Database=RepositoryCRUD;User Id=sa;Password=YourPassword;TrustServerCertificate=true;"
```

## 📊 Adım 3: Migration Oluştur

Proje dizininde (RepositoryCRUD.Data klasöründe):

```powershell
# Test et - hangisi çalışıyor
cd RepositoryCRUD.Data
dotnet ef migrations add InitialCreate -s ../RepositoryCRUD.App

# Veya
dotnet ef migrations add InitialCreate --project . --startup-project ../RepositoryCRUD.App
```

**Beklenen Çıktı:**
```
Build started...
Build succeeded.
Done. To undo this action, use 'ef migrations remove'
```

Migration dosyası oluşacak:
```
Migrations/
├── 20260218120000_InitialCreate.cs
├── 20260218120000_InitialCreate.Designer.cs
└── ApplicationDbContextModelSnapshot.cs
```

## 🗄️ Adım 4: Veritabanını Güncelle

```powershell
dotnet ef database update -s ../RepositoryCRUD.App
```

**Başarılı Çıktı:**
```
Build started...
Build succeeded.
Applying migration '20260218120000_InitialCreate'.
Done.
```

## ✅ Adım 5: Veritabanını Doğrula

### SQL Server Management Studio ile:

1. SSMS aç
2. **Connect to Server**
3. Server: `.` (local) veya `COMPUTERNAME\SQLEXPRESS`
4. Authentication: Windows
5. **Connect** tıkla
6. **Object Explorer** → **Databases** → **RepositoryCRUD**

### SQL Sorgusu ile:

```sql
-- Veritabanını kontrol et
SELECT name FROM sys.databases WHERE name = 'RepositoryCRUD';

-- Tabloları listele
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'Products';

-- Tablo yapısını göster
SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'Products' 
ORDER BY ORDINAL_POSITION;
```

## 🏃 Adım 6: Uygulamayı Çalıştır

```powershell
cd RepositoryCRUD.App
dotnet run
```

**Beklenen Çıktı:**
```
Veritabanı migration'ları uygulanıyor...
✓ Veritabanı hazır!

=== REPOSITORY PATTERN CRUD İŞLEMLERİ ===

1. CREATE - Yeni ürün ekleme:
   ✓ Ürün oluşturuldu: Lenovo Laptop (ID: 1)
   ✓ Ürün oluşturuldu: USB-C Kablo (ID: 2)
   ...
```

## 📝 Migration Yönetimi

### Migration'ları Listele
```powershell
cd RepositoryCRUD.Data
dotnet ef migrations list -s ../RepositoryCRUD.App
```

### Son Migration'ı Geri Al
```powershell
dotnet ef migrations remove -s ../RepositoryCRUD.App
```

### Belirli Bir Migration'a Geri Dön
```powershell
dotnet ef database update 20260218110000_PreviousMigration -s ../RepositoryCRUD.App
```

### Tüm Migration'ları Kaldır (Veritabanı Sıfırla)
```powershell
# Veritabanı bağlantılarını kes
sqlcmd -S . -U sa -Q "ALTER DATABASE RepositoryCRUD SET SINGLE_USER WITH ROLLBACK IMMEDIATE;"

# Veritabanı sil
sqlcmd -S . -U sa -Q "DROP DATABASE RepositoryCRUD;"

# Yeni migration oluştur
dotnet ef migrations add InitialCreate -s ../RepositoryCRUD.App

# Uygula
dotnet ef database update -s ../RepositoryCRUD.App
```

## 🔍 SQL Server Object Explorer ile Bağlantı (VS 2022)

1. **View** → **SQL Server Object Explorer** (Ctrl + \, Ctrl + S)
2. **Add SQL Server** simgesine tıkla
3. Server name: `.` (local) veya `COMPUTERNAME\SQLEXPRESS`
4. Authentication: Windows
5. **Connect** tıkla
6. Veritabanları arasında `RepositoryCRUD` bul

### Verileri İncelemek:
1. **RepositoryCRUD** → **Tables** → **Products**
2. Sağ tıkla → **View Data**
3. CRUD işlemlerinin sonuçlarını gör

## 🐛 Sorun Giderme

### "Database file is invalid - cannot be loaded"
```powershell
# Veritabanını yeniden oluştur
dotnet ef database drop -s ../RepositoryCRUD.App
dotnet ef database update -s ../RepositoryCRUD.App
```

### "Cannot open database"
```powershell
# SQL Server çalışıyor mu kontrol et
Get-Service | Where-Object {$_.Name -like "*SQL*"}

# SQL Server Express başlat (Windows)
Start-Service MSSQL$SQLEXPRESS
```

### "Login failed for user"
- Windows Authentication değiştir
- SQL Server Authentication'a geç (sa kullanıcısı)
- appsettings.json'ı güncelleyerek kullanıcı adı/şifre ekle

### Connection string yanlış mı?
```powershell
# Test sorgusu çalıştır
cd RepositoryCRUD.App
dotnet run
# Konsol çıktısında hata mesajını kontrol et
```

## 📚 İlgili Komutlar

### Entity Class Oluştur
```powershell
# Veritabanından Entity'ler otomatik oluştur (Scaffold)
dotnet ef dbcontext scaffold "Server=.;Database=RepositoryCRUD;Integrated Security=true;TrustServerCertificate=true;" Microsoft.EntityFrameworkCore.SqlServer -s ../RepositoryCRUD.App
```

### Migration Script Oluştur
```powershell
# SQL işlemlerini gör (çalıştırmaz)
dotnet ef migrations script -s ../RepositoryCRUD.App

# Belirli migration'lar arasında script
dotnet ef migrations script PreviousMigration -s ../RepositoryCRUD.App
```

### DbContext'i Yeniden Oluştur
```powershell
# DbContextModelSnapshot sıfırla
dotnet ef migrations add ResetMigrations -s ../RepositoryCRUD.App
dotnet ef database update -s ../RepositoryCRUD.App
```

## ✨ En İyi Uygulamalar

1. **Düzenli Migration'larla Veri Tabanını Yönet**
   - Her önemli değişiklikte yeni migration oluştur
   - Açıklayıcı isimler kullan: `AddProductTable`, `RenameProductToItem`

2. **Sensitive Data Sakla**
   - Şifreler appsettings.json'da saklamayı, User Secrets kullan:
   ```powershell
   dotnet user-secrets init -p RepositoryCRUD.App
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=...;Password=YourPassword;" -p RepositoryCRUD.App
   ```

3. **Veritabanı Yedekle**
   ```sql
   BACKUP DATABASE RepositoryCRUD 
   TO DISK = 'C:\Backups\RepositoryCRUD.bak';
   ```

4. **Migration'ları Test Et**
   - Her migration'ı test ortamında test et
   - Geri alma işlemlerini kontrol et

## 📞 Referanslar

- [Entity Framework Core Migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/)
- [SQL Server Connection Strings](https://docs.microsoft.com/en-us/sql/connectors/database-drivers)
- [dotnet ef CLI Commands](https://learn.microsoft.com/en-us/ef/core/cli/dotnet)

---

**Son Güncelleme:** 2026  
**Versiyon:** 1.0
