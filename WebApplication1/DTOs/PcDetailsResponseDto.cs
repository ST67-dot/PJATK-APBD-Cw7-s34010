namespace WebApplication1.DTOs;

public record PcDetailsResponseDto (
    int Id ,
    string? Name ,
    float Weight,
    int Warranty,
    DateTime CreatedAt,
    int Stock,
    IEnumerable<PcComponentResponseDto> Components 
);