namespace WebApplication1.DTOs;

public record ComponentsResponseDto (
    string Code ,
    string? Name ,
    string? Description ,
    ComponentManufacturerResponseDto Manufacturer,
    ComponentTypeResponseDto Type
);