using EcoTrade.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace EcoTrade.Infrastructure.Data
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            
            if (await context.Products.CountAsync() > 50)
            {
                return;
            }

            // Dosya yolunu bul
            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hepsiburada.csv");

            if (!File.Exists(path))
            {
                Console.WriteLine("UYARI: 'hepsiburada.csv' dosyası bulunamadı. Lütfen dosyanın özelliklerinden 'Çıktı dizinine kopyala' seçeneğini kontrol et.");
                return;
            }

            var lines = await File.ReadAllLinesAsync(path);

            // Performans için ürünleri hafızada tutalım
            // Anahtar: Ürün Adı, Değer: Product Nesnesi
            var productCache = new Dictionary<string, Product>();

            // Mevcut ürünleri cache'e yükle (varsa)
            var existingProducts = await context.Products.ToListAsync();
            foreach (var p in existingProducts)
            {
                if (!productCache.ContainsKey(p.Name))
                    productCache[p.Name] = p;
            }

            var newReviews = new List<Review>();
            var random = new Random();

            Console.WriteLine("[SEEDER] Hepsiburada verileri analiz ediliyor...");

            // İlk satır başlık olduğu için 1'den başlıyoruz
            // Çok fazla veri varsa (binlerce) başlangıçta yavaşlamasın diye sınır koyabiliriz.
            // Hepsini almak istersen 'lines.Length' yapabilirsin.
            int limit = Math.Min(lines.Length, 5000);

            for (int i = 1; i < limit; i++)
            {
                var line = lines[i];
                var parts = line.Split(',');

                // En az 3 parça olmalı (Ürün Adı, Puan, Yorum)
                if (parts.Length < 3) continue;

                // 1. Sütun: Ürün Adı
                string productName = parts[0].Trim();
                // Ürün ismi 200 karakterden uzunsa, ilk 197 karakteri alıp sonuna "..." ekle
                if (productName.Length > 200)
                {
                    productName = productName.Substring(0, 197) + "...";
                }
                // 2. Sütun: Puan (Sadece ilk karakteri alıyoruz, örn: "5,0" -> "5")
                string ratingStr = parts[1].Trim().Substring(0, 1);

                // 3. Sütun ve sonrası: Yorum Metni (Virgül içeriyorsa parçalanmış olabilir, birleştiriyoruz)
                string reviewBody = string.Join(",", parts.Skip(2)).Trim().Trim('"');

                if (string.IsNullOrEmpty(productName)) continue;

                // --- ÜRÜN OLUŞTURMA ---
                if (!productCache.ContainsKey(productName))
                {
                    var newProduct = new Product
                    {
                        Name = productName,
                        Description = "Orijinal Hepsiburada Ürünü. " + productName,
                        // Fiyat verisi olmadığı için 100 ile 10.000 TL arası rastgele atıyoruz
                        Price = random.Next(100, 10000),
                        StockQuantity = 10
                    };

                    // Veritabanı takipçisine ekle
                    context.Products.Add(newProduct);
                    // Cache'e ekle ki bir sonraki yorumda tekrar oluşturmasın
                    productCache[productName] = newProduct;
                }

                // --- YORUM OLUŞTURMA ---
                if (int.TryParse(ratingStr, out int rating))
                {
                    var review = new Review
                    {
                        Rating = rating,
                        Comment = reviewBody,
                        Product = productCache[productName] // Yorumu ürüne bağla
                    };
                    newReviews.Add(review);
                }
            }

            // Veritabanına kaydet
            if (newReviews.Count > 0)
            {
                await context.Reviews.AddRangeAsync(newReviews);
                await context.SaveChangesAsync();
                Console.WriteLine($"[SEEDER] BAŞARILI: {productCache.Count} farklı ürün ve {newReviews.Count} yorum veritabanına eklendi!");
            }
        }
    }
}