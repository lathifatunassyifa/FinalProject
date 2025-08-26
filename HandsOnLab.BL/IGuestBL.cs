using System.Collections.Generic;
using HandsOnLab.BL.DTO;

namespace HandsOnLab.BL
{
    public interface IGuestBL
    {
        IEnumerable<GuestDTO> GetGuests();
        GuestDTO GetById(int id);

        // Insert pakai GuestInsertDTO (tanpa Id), update pakai GuestDTO
        GuestDTO AddGuest(GuestInsertDTO insertDto);
        GuestDTO UpdateGuest(GuestDTO dto);

        void DeleteGuest(int id);

        // Pencarian sederhana
        IEnumerable<GuestDTO> GetGuestsByName(string name);
        IEnumerable<GuestDTO> GetGuestsByPhone(string phone);
        IEnumerable<GuestDTO> GetGuestsByEmail(string email);
    }
}
