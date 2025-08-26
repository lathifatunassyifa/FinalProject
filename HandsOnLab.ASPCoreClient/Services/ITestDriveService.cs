using HandsOnLab.ASPCoreClient.Models;

public interface ITestDriveService
{
    Task<List<TestDrive>> GetAllAsync();
    Task<TestDrive?> GetByIdAsync(int id);

    Task<TestDrive> CreateAsync(TestDriveInsert body);
    Task<TestDrive> UpdateAsync(int id, TestDrive body); // kirim field yang perlu (partial)
    Task<bool> DeleteAsync(int id);
}
