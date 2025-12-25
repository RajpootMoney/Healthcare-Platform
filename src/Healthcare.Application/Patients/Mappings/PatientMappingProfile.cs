using AutoMapper;
using Healthcare.Application.Patients.DTOs;
using Healthcare.Domain.PatientContext.Entities;
using Healthcare.Application.Common.Mappings;

namespace Healthcare.Application.Patients.Mappings;

/// <summary>
/// AutoMapper profile for Patient entities.
/// 
/// SOLID Principles:
/// - Single Responsibility: Handles Patient entity mapping
/// </summary>
public class PatientMappingProfile : Profile
{
    public PatientMappingProfile()
    {
        CreateMap<Patient, PatientDto>()
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
            .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber != null ? src.PhoneNumber.Value : null))
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address != null ? src.Address.ToString() : null))
            .ForMember(dest => dest.Age, opt => opt.MapFrom(src => src.GetAge()));

        CreateMap<Allergy, AllergyDto>();
        CreateMap<Medication, MedicationDto>()
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive()));
    }
}

