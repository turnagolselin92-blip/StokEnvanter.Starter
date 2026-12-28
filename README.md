# Stok ve Envanter — MVC Başlangıç Projesi

Bu depo, **staj ödevi için hazırlanmış çalışır veri katmanı iskeletidir**. Ürün/kategori Controller'ları ile Razor ekranları **bilerek yoktur**; onları stajyerler geliştirecektir.

## Gerekenler

- .NET 10 SDK
- Bir kod editörü / IDE (Visual Studio, Rider veya VS Code)

## Çalıştırma

Proje klasöründe:

```bash
dotnet restore
dotnet run
```

Tarayıcıda `http://localhost:5100/` adresi başlangıç bilgilendirmesini gösterir. CRUD ekranları eklendiğinde beklenen adresler `/Products` ve `/Categories` olacaktır.

## Hazır altyapı

- `Models/`: Product ve Category
- `Data/InventoryDbContext.cs`: EF Core ilişkileri, benzersiz ürün kodu indeksi, örnek veri tanımları
- `Migrations/`: başlangıç migration'ı ve model snapshot'ı
- `inventory.db`: 3 kategori + 6 ürünle önceden hazırlanmış SQLite dosyası
- `Program.cs`: dependency injection, SQLite bağlantısı ve migration uygulama
- `Views/_ViewImports.cshtml`: MVC Tag Helpers kaydı

**Veritabanını sıfırlamak için:** uygulama kapalıyken `inventory.db` dosyasını silip `dotnet run` çalıştırın. Başlangıç migration'ı ve örnek veriler yeniden uygulanır. Bu işlem kendi eklediğiniz kayıtları siler.

## Sizden beklenen

- `Controllers/ProductsController.cs` ve `Controllers/CategoriesController.cs` geliştirmek
- `Views/Products/` ve `Views/Categories/` altına CRUD Razor sayfalarını yazmak
- `Views/Shared/_Layout.cshtml` ve navigasyon oluşturmak
- İhtiyaç duyarsanız `Views/_ViewStart.cshtml` üzerinden ortak layout'u bağlamak
- Ürün adına göre arama ve form doğrulamalarını tamamlamak

Otomatik CRUD scaffolding kullanılmayacak. Tüm gereksinimler için kökteki `../ODEV.md` dosyasını okuyun.

## Önemli notlar

- SQLite'da `decimal` fiyat alanı `TEXT` olarak saklanır. Bu ödevde fiyat aralığına göre sıralama/filtreleme istenmediğinden ek dönüştürme gerekli değildir.
- Unique ürün kodu indeksinin veritabanında hazır olması, hatalı kaydı kullanıcıya uygun mesajla iletme görevini ortadan kaldırmaz.
- Başlangıç verilerinin mevcut olması, yeni veri ekleyip düzenlemeyi test etmeye engel değildir.

> Veri modeli ve migration dosyaları teslimin hazır parçasıdır; çalışma sonunda yazdığınız MVC kodlarını GitHub'a ekleyin.
