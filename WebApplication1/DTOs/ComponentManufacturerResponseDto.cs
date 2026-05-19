namespace WebApplication1.DTOs;

public record ComponentManufacturerResponseDto(
     int Id,
     string? Abbreviation,
     string? FullName,
     DateTime FoundationDate
);