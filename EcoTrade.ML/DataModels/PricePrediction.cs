using Microsoft.ML.Data; 
namespace EcoTrade.ML.DataModels
{
   
    public class PricePrediction
    {
        
        [ColumnName("Score")]
        public float Price { get; set; } 
    }
}