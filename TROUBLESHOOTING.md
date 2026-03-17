# Sorun Çözme ve Hata Yönetimi

## 📌 Yaygın Sorunlar

### 1. FileNotFoundException: 'appsettings.json'

**Hata:**
```
System.IO.FileNotFoundException: 'The configuration file 'appsettings.json' 
was not found and is not optional.'
```

**Çözüm:**
- ✅ `.csproj` dosyasına bu satırları ekleyin:
```xml
<ItemGroup>
  <None Update="appsettings.json">
    <CopyToOutputDirectory>Always</CopyToOutputDirectory>
  </None>
</ItemGroup>
```

- ✅ Manuel olarak kopyalayın:
```powershell
Copy-Item "appsettings.json" "bin/Debug/net8.0/appsettings.json"
```

---

### 2. SQL Server Bağlantı Hatası

**Hata:**
```
Connecting to the database server. A network or instance-specific error 
was encountered.
```

**Çözümler:**

#### A) InMemory Database Kullanma (Test için)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "InMemory"
  }
}
```

#### B) Local SQL Server LocalDB
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "(LocalDB)\\mssqllocaldb;Database=RepositoryCRUD"
  }
}
```

#### C) SQL Server Express
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=RepositoryCRUD;Integrated Security=true;TrustServerCertificate=true;"
  }
}
```

#### D) Windows Authentication
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=RepositoryCRUD;Integrated Security=true;TrustServerCertificate=true;"
  }
}
```

#### E) SQL Server Authentication (Kullanıcı/Şifre)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=RepositoryCRUD;User Id=sa;Password=YourPassword;TrustServerCertificate=true;"
  }
}
```

---

### 3. Migration Hatası (Relational Specific Methods)

**Hata:**
```
Relational-specific methods can only be used when the context is using 
a relational database provider.
```

**Çözüm:**
- InMemory database ile migration çalıştırılamaz
- Migration'lar sadece SQL Server/MSSQL ile çalışır
- Program InMemory database kullanılırken migration hatasını yok sayar

---

### 4. Dosya Kilitleme Hatası

**Hata:**
```
The process cannot access the file because it is being used by another process.
```

**Çözüm:**
```powershell
# Çalışan dotnet process'lerini durdur
Get-Process | Where-Object {$_.ProcessName -match "dotnet"} | Stop-Process -Force

# Veya VS Code'u kapat
```

---

### 5. Database'i Sıfırlama

```powershell
# Tüm migration'ları kaldır
dotnet ef migrations remove -f -s ../RepositoryCRUD.App

# Yeni migration oluştur
dotnet ef migrations add InitialCreate -s ../RepositoryCRUD.App

# Uygula
dotnet ef database update -s ../RepositoryCRUD.App

# Veya tamamen sil ve yenile
dotnet ef database drop -f -s ../RepositoryCRUD.App
dotnet ef database update -s ../RepositoryCRUD.App
```

---

### 6. Package Dependency Uyarısı

**Uyarı:**
```
AutoMapper.Extensions.Microsoft.DependencyInjection 12.0.1 requires 
AutoMapper (= 12.0.1) but version AutoMapper 13.0.1 was resolved.
```

**Çözüm (İsteğe bağlı - Çalışmayı etkilemez):**
```xml
<PackageReference Include="AutoMapper" Version="12.0.1" />
```

---

## 🧪 Test Modları

### InMemory Database ile Test
```powershell
# appsettings.json
"DefaultConnection": "InMemory"

# Sonra çalıştır
dotnet run
# Tüm CRUD işlemleri InMemory'de çalışır
```

### SQL Server ile Test
```powershell
# appsettings.json
"DefaultConnection": "Server=.;Database=RepositoryCRUD;Integrated Security=true;TrustServerCertificate=true;"

# Migration oluştur ve uygula
dotnet ef migrations add InitialCreate -s ../RepositoryCRUD.App
dotnet ef database update -s ../RepositoryCRUD.App

# Çalıştır
dotnet run
# Veriler SQL Server'da depolanır
```

---

## ✅ Çalışmasını Doğrulama

### Çıktıyı İnceyin
```
📊 InMemory Database kullanılıyor (test modu)
VEYA
🗄️  SQL Server bağlantısı kuruldu

Veritabanı migration'ları uygulanıyor...
✓ Veritabanı migration'ları başarıyla uygulandı!

=== REPOSITORY PATTERN CRUD İŞLEMLERİ ===

1. CREATE - Yeni ürün ekleme:
   ✓ Ürün oluşturuldu: Lenovo Laptop (ID: 1)
```

Tüm bu adımlar görülüyorsa sistem çalışıyor demektir! ✅

---

## 💡 Debug İçin Yararlı Komutlar

```powershell
# Veritabanı sürümünü kontrol et
dotnet ef dbcontext info -s ../RepositoryCRUD.App

# Veritabanının mevcut olup olmadığını kontrol et
dotnet ef database list

# SQL sorgularını göster (çalıştırmadan)
dotnet ef migrations script 0 -s ../RepositoryCRUD.App

# .NET sürümünü kontrol et
dotnet --version
```

---

## 🎯 Hızlı Çözüm Flowchart

```
1. appsettings.json hatası mı?
   → None Update="CopyToOutputDirectory" ekle
   
2. SQL Server bağlantısı mı?
   → SQL Server çalışıyor mu kontrol et
   → InMemory database'ye geçiş yap
   
3. Migration hatası mı?
   → InMemory ile migration kayıt sisteminden geç
   → SQL Server'da migration çalıştır
   
4. Dosya kilitleme mı?
   → dotnet process'lerini durdur
   → VS Code'u kapat
   
5. Yine de çalışmıyor mu?
   → dotnet clean && dotnet build
   → dotnet restore
   → VS Code'u yeniden başlat
```

---

## 📞 Daha Fazla Yardım

- [Entity Framework Core İstisnalar](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.dbcontext)
- [SQL Server Bağlantı Dizeleri](https://learn.microsoft.com/en-us/dotnet/api/microsoft.data.sqlclient.sqlconnection.connectionstring)
- [.NET Sorun Giderme](https://learn.microsoft.com/en-us/dotnet/fundamentals/debugging)

---

**Son Güncelleme:** 2026 | **Versiyon:** 1.0
