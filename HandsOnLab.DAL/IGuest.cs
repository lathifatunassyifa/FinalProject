using System.Collections.Generic;
using HandsOnLab.BO.Models;

namespace HandsOnLab.DAL
{
    public interface IGuest : ICrud<Guest>
    {
        IEnumerable<Guest> GetByName(string name);
        IEnumerable<Guest> GetByPhone(string phone);
        IEnumerable<Guest> GetByEmail(string email);
    }
}
