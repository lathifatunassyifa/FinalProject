using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using HandsOnLab.BL.DTO;
using HandsOnLab.BO.Models;
using HandsOnLab.DAL;

namespace HandsOnLab.BL
{
    public class GuestBL : IGuestBL
    {
        private readonly IGuest _guestDAL;
        private readonly IMapper _mapper;

        public GuestBL(IGuest guestDAL, IMapper mapper)
        {
            _guestDAL = guestDAL;
            _mapper = mapper;
        }

        public IEnumerable<GuestDTO> GetGuests()
        {
            var data = _guestDAL.GetAll();
            return data.Select(g => _mapper.Map<GuestDTO>(g));
        }

        public GuestDTO GetById(int id)
        {
            var entity = _guestDAL.GetById(id); // DAL throw jika tidak ada
            return _mapper.Map<GuestDTO>(entity);
        }

        public GuestDTO AddGuest(GuestInsertDTO insertDto)
        {
            try
            {
                var entity = _mapper.Map<Guest>(insertDto);
                var added = _guestDAL.Create(entity);
                return _mapper.Map<GuestDTO>(added);
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Error adding guest: {ex.Message}");
            }
        }

        public GuestDTO UpdateGuest(GuestDTO dto)
        {
            try
            {
                var existing = _guestDAL.GetById(dto.GuestId);
                existing.FullName = dto.FullName;
                existing.Phone = dto.Phone;
                existing.Email = dto.Email;
                existing.Notes = dto.Notes;

                var updated = _guestDAL.Update(existing);
                return _mapper.Map<GuestDTO>(updated);
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Error updating guest: {ex.Message}");
            }
        }

        public void DeleteGuest(int id)
        {
            try
            {
                _guestDAL.Delete(id);
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Error deleting guest: {ex.Message}");
            }
        }

        public IEnumerable<GuestDTO> GetGuestsByName(string name)
            => _guestDAL.GetByName(name).Select(g => _mapper.Map<GuestDTO>(g));

        public IEnumerable<GuestDTO> GetGuestsByPhone(string phone)
            => _guestDAL.GetByPhone(phone).Select(g => _mapper.Map<GuestDTO>(g));

        public IEnumerable<GuestDTO> GetGuestsByEmail(string email)
            => _guestDAL.GetByEmail(email).Select(g => _mapper.Map<GuestDTO>(g));
    }
}
