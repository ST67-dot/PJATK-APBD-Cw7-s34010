namespace WebApplication1.DTOs;

public record PCsResponseDto (
    int Id ,
    string? Name ,
    float Weight ,
    int Warranty ,
    DateTime CreatedAt,
    int Stock
);