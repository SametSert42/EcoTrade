
using Microsoft.ML.Data;

namespace EcoTrade.ML.DataModels
{
    public class ProductPriceData
    {
        [LoadColumn(0)]
        public string? Name { get; set; }

        [LoadColumn(1)]
        public string? Description { get; set; }

       
        [LoadColumn(2)]
        public float Price { get; set; }
    }
}