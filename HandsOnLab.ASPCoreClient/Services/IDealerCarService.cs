using HandsOnLab.ASPCoreClient.Models;

public interface IDealerCarService
{
    Task<List<DealerCar>> GetAllAsync();
    Task<List<DealerCar>> GetByDealerAsync(int dealerId);
}
