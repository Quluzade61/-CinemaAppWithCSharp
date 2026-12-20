# CinemaApp — 3-Qatlı (N-Tier) Kinoteatr Kassa Sistemi

C# (.NET 10) üzərində qurulmuş, 3-qatlı arxitekturaya (`DAL`, `BLL`, `ConsoleUI`) və Repository pattern-ə əsaslanan konsol tətbiqi.

## Arxitektura və Layihə Strukturu

```text
CinemaApp/
├── CinemaApp.DAL/          # Data Access Layer — Modellər, İnterfeyslər, InMemory və InFile Repository-lər
├── CinemaApp.BLL/          # Business Logic Layer — DTO-lar, Service-lər, RepositoryFactory, BusinessException
├── CinemaApp.ConsoleUI/    # Presentation Layer — Konsol menyuları və giriş/çıxış köməkçiləri
├── sample-data/            # Test üçün hazır movies.txt, sessions.txt, tickets.txt faylları
└── CinemaApp.slnx
```

### Əsas Arxitektura Prinsipləri
- **Qat izolyasiyası:** `CinemaApp.BLL` layihəsi `CinemaApp.DAL`-a `PrivateAssets="all"` ilə istinad edir. Beləliklə, `CinemaApp.ConsoleUI` birbaşa DAL modellərini və repository-lərini görə bilmir; bütün məlumat mübadiləsi DTO-lar vasitəsilə aparılır.
- **1 sətirlə yaddaş dəyişimi:** `StorageType` (`InMemory` / `File`) və `RepositoryFactory` vasitəsilə `Program.cs` faylında yalnız 1 sətri dəyişərək bütün tətbiqin saxlanma rejimini dəyişmək mümkündür.
- **Müstəqil biznes qaydaları:** Bütün validasiyalar və biznes qaydaları (`Q1`–`Q16`) yalnız BLL qatında yoxlanılır və pozulduqda xüsusi `BusinessException` atılır. UI qatı yalnız tip/format yoxlaması (`TryParse` / `TryParseExact`) aparır.
- **Regional müstəqillik:** Fayl oxuma/yazma əməliyyatları `Encoding.UTF8`, `CultureInfo.InvariantCulture` (`yyyy-MM-dd HH:mm` tarix və nöqtəli onluq qiymət) və `Environment.SpecialFolder.MyDocuments` yolu ilə işləyir.

## Funksionallıq

- **Filmlər (Movies):** Siyahı, böyük-kiçik hərf fərq etmədən axtarış, əlavə etmə, yeniləmə və silmə.
- **Seanslar (Showtimes):** Vaxta görə sıralanmış siyahı, bugünkü seanslar, əlavə etmə (+15 dəqiqə təmizlik müddəti daxil zal toqquşma yoxlaması), yeniləmə və silmə.
- **Bilet Kassası (Ticket Office):** 5×8 oturacaq xəritəsi, yaş həddi və yer yoxlaması ilə bilet satışı, seansa 60 dəqiqədən çox qaldıqda biletin qaytarılması, seans biletlərinin siyahısı.
- **Hesabatlar (Reports):** LINQ ilə film üzrə ümumi gəlir (satış anındakı sabit qiymətlərlə, 0 biletli filmlər daxil), seansların doluluq faizi və bugünkü seanslar.

## İşə Salma Təlimatı

### 1. Layihəni yığmaq və işə salmaq
```bash
dotnet build
dotnet run --project CinemaApp.ConsoleUI
```

### 2. Hazır test məlumatları (`sample-data`) ilə yoxlamaq
`sample-data/` qovluğundakı `movies.txt`, `sessions.txt` və `tickets.txt` fayllarını aşağıdakı qovluğa kopyalayın (yoxdursa yaradın):
- **Windows:** `Documents\CinemaApp\` (və ya `Sənədlər\CinemaApp\`)

### 3. Yaddaş rejimini dəyişmək
`CinemaApp.ConsoleUI/Program.cs` faylında ilk sətri dəyişin:
```csharp
StorageType storageType = StorageType.File;     // Faylda qalıcı saxlama
// StorageType storageType = StorageType.InMemory; // Yalnız RAM-da saxlama
```
