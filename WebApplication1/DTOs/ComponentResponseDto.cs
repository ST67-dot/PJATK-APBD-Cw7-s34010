namespace WebApplication1.DTOs;

public record ComponentResponseDto (
    string Code ,
    string? Name ,
    string? Description ,
    ComponentManufacturerResponseDto Manufacturer,
    ComponentTypeResponseDto Type
);