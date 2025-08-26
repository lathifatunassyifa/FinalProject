using HandsOnLab.ASPCoreClient.Models;

public interface IGuestService
{
    Task<List<Guest>> GetAllAsync();
    Task<Guest?> GetByIdAsync(int id);

    Task<Guest> CreateAsync(GuestInsert body);
    Task<Guest> UpdateAsync(int id, Guest body);  // body punya GuestId, tapi API kita kirim fields saja
    Task<bool> DeleteAsync(int id);
}
