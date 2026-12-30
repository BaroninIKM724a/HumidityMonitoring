using AutoMapper;
using HumidityMonitoring.Application.DTOs;
using HumidityMonitoring.Domain.Entities;

namespace HumidityMonitoring.Application.Mapping;

public class HumidityMappingProfile : Profile
{
    public HumidityMappingProfile()
    {
        CreateMap<HumidityMeasurement, HumidityMeasurementDto>();

        CreateMap<HumidityMeasurementDto, HumidityMeasurement>()
            .ForMember(
                destination => destination.HumidityDevice,
                options => options.Ignore());

        CreateMap<HumidityDevice, HumidityDeviceDto>();

        CreateMap<HumidityDeviceDto, HumidityDevice>()
            .ForMember(
                destination => destination.Measurements,
                options => options.Ignore());

        CreateMap<CreateHumidityDeviceRequestDto, HumidityDevice>()
            .ForMember(
                destination => destination.Id,
                options => options.Ignore())
            .ForMember(
                destination => destination.CreatedDate,
                options => options.Ignore())
            .ForMember(
                destination => destination.Measurements,
                options => options.Ignore());

        CreateMap<UpdateHumidityDeviceRequestDto, HumidityDevice>()
            .ForMember(
                destination => destination.Id,
                options => options.Ignore())
            .ForMember(
                destination => destination.CreatedDate,
                options => options.Ignore())
            .ForMember(
                destination => destination.Measurements,
                options => options.Ignore());
    }
}



