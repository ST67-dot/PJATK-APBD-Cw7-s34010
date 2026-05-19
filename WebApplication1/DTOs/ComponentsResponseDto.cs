namespace WebApplication1.DTOs;

public record ComponentsResponseDto (
    string Code ,
    string? Name ,
    string? Description ,
    ComponentsManufacturerResponseDto Manufacturer,
    ComponentTypesResponseDto Type
);