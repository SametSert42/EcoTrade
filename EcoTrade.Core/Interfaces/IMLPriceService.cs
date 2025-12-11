namespace EcoTrade.Application.Interfaces
{
    
    public interface IMLPriceService
    {
        
        Task TrainModelAsync();

        
        float PredictPrice(string name, string description);
    }
}