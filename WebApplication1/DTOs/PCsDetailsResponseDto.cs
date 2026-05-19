namespace WebApplication1.DTOs;

public record PCsDetailsResponseDto (
    int Id ,
    string? Name ,
    float Weight,
    int Warranty,
    DateTime CreatedAt,
    int Stock,
    IEnumerable<PcComponentResponseDto> Components 
);