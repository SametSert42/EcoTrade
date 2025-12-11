using EcoTrade.Application.Interfaces;
using EcoTrade.Core.Interfaces;
using EcoTrade.ML.DataModels;
using Microsoft.ML;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace EcoTrade.ML.Services
{
    public class MLPriceService : IMLPriceService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly MLContext _mlContext;
        private ITransformer? _model;

        public MLPriceService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            _mlContext = new MLContext(seed: 0);
        }

      
        public async Task TrainModelAsync()
        {
            Console.WriteLine("[ML-EĞİTİM] TrainModelAsync metodu çalıştırıldı.");

            using (var scope = _serviceProvider.CreateScope())
            {
                var productRepository = scope.ServiceProvider.GetRequiredService<IProductRepository>();

                var dbProducts = await productRepository.GetAllAsync();

                var trainingData = dbProducts.Select(p => new ProductPriceData
                {
                    Name = p.Name,
                    Description = p.Description ?? "",
                    Price = (float)p.Price
                }).ToList();

                Console.WriteLine($"[ML-EĞİTİM] Veritabanından {trainingData.Count} adet ürün bulundu.");

                if (!trainingData.Any())
                {
                    Console.WriteLine("[ML-EĞİTİM-HATA] Eğitilecek veri yok. Model ( _model ) 'null' olarak kalacak.");
                    return;
                }

                IDataView dataView = _mlContext.Data.LoadFromEnumerable(trainingData);

                
                var pipeline = _mlContext.Transforms.Text.FeaturizeText("NameFeaturized", nameof(ProductPriceData.Name))
                    .Append(_mlContext.Transforms.Text.FeaturizeText("DescriptionFeaturized", nameof(ProductPriceData.Description)))
                    .Append(_mlContext.Transforms.Concatenate("Features", "NameFeaturized", "DescriptionFeaturized"))
                    .Append(_mlContext.Transforms.CopyColumns(outputColumnName: "Label", inputColumnName: nameof(ProductPriceData.Price)))

                  
                    // 'FastTree' yerine, az veriyle daha iyi çalışan 'Sdca'yı kullanıyoruz.
                    
                    .Append(_mlContext.Regression.Trainers.Sdca(
                        labelColumnName: "Label",
                        featureColumnName: "Features"));
                

                _model = pipeline.Fit(dataView);

                Console.WriteLine("[ML-EĞİTİM] Model başarıyla eğitildi. _model artık 'null' değil.");
            }
        }

        // --- 2. TAHMIN (PREDICT) ---
        public float PredictPrice(string name, string description)
        {
            Console.WriteLine("[ML-TAHMİN] PredictPrice metodu çağrıldı.");

            if (_model == null)
            {
                Console.WriteLine("[ML-TAHMİN-HATA] _model 'null' olduğu için 0 döndürülüyor.");
                return 0;
            }

            var predictionEngine = _mlContext.Model.CreatePredictionEngine<ProductPriceData, PricePrediction>(_model);

            var input = new ProductPriceData
            {
                Name = name,
                Description = description ?? ""
            };

            var prediction = predictionEngine.Predict(input);

            Console.WriteLine($"[ML-TAHMİN] Ham tahmin (Score): {prediction.Price}");

            if (prediction.Price < 0) return 0;

            return (float)Math.Round(prediction.Price, 2);
        }
    }
}