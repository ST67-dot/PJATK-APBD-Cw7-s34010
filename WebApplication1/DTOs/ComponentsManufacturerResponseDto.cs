namespace WebApplication1.DTOs;

public record ComponentsManufacturerResponseDto(
     int Id,
     string? Abbreviation,
     string? FullName,
     DateTime FoundationDate
);