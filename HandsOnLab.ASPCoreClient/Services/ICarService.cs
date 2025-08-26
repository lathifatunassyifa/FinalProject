using HandsOnLab.ASPCoreClient.Models;

public interface ICarService
{
    Task<List<Car>> GetAllAsync();
    Task<Car?> GetByIdAsync(int id);

    Task<Car> CreateAsync(CarInsert body);
    Task<Car> UpdateAsync(int id, CarInsert body);
    Task<bool> DeleteAsync(int id);
}
