using AutoMapper;

namespace HandsOnLab.BL.Profiles
{
    /// <summary>
    /// Converter global untuk DateOnly <-> DateTime (termasuk nullable).
    /// </summary>
    public class TemporalTypesProfile : Profile
    {
        public TemporalTypesProfile()
        {
            // Non-nullable
            CreateMap<DateOnly, DateTime>()
                .ConvertUsing(d => d.ToDateTime(TimeOnly.MinValue));

            CreateMap<DateTime, DateOnly>()
                .ConvertUsing(dt => DateOnly.FromDateTime(dt));

            // Nullable
            CreateMap<DateOnly?, DateTime?>()
                .ConvertUsing(d => d.HasValue ? d.Value.ToDateTime(TimeOnly.MinValue) : (DateTime?)null);

            CreateMap<DateTime?, DateOnly?>()
                .ConvertUsing(dt => dt.HasValue ? DateOnly.FromDateTime(dt.Value) : (DateOnly?)null);
        }
    }
}
