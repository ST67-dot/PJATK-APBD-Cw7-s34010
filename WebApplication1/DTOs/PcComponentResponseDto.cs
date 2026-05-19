namespace WebApplication1.DTOs;

public record PcComponentResponseDto(
    int Amount,
    ComponentsResponseDto Component);