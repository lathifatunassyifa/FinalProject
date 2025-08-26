using HandsOnLab.BO.Models;

namespace HandsOnLab.DAL
{
    public interface ICar : ICrud<Car>
    {
        // Tidak ada method tambahan, cukup CRUD by Id
    }
}
