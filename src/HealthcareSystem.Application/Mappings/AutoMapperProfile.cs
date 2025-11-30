using AutoMapper;
using HealthcareSystem.Domain.Entities;
using HealthcareSystem.Application.DTOs;
using HealthcareSystem.Domain.Enums;

namespace HealthcareSystem.Application.Mappings;

public class AutoMapperProfile : Profile
{
	public AutoMapperProfile()
	{
		CreateMap<Appointment, AppointmentDto>()
			.ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

		CreateMap<AppointmentDto, Appointment>()
			.ForMember(dest => dest.Status, opt => opt.MapFrom(src => Enum.Parse(typeof(AppointmentStatus), src.Status)));
	}
}

