using HandsOnLab.ASPCoreClient.Models;

public interface IDealerService
{
    Task<List<Dealer>> GetAllAsync();
}
