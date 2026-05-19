using WebApplication1.DTOs;

namespace WebApplication1.Services;

public interface IPcService {
    Task<IEnumerable<PcResponseDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<PcDetailsResponseDto> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<PcResponseDto> AddAsync(CreatePcRequestDto request, CancellationToken cancellationToken);
    Task UpdateAsync(int id, UpdatePcRequestDto request, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}