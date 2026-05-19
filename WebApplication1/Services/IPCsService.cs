using WebApplication1.DTOs;

namespace WebApplication1.Services;

public interface IPCsService {
    Task<IEnumerable<PCsResponseDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<PCsDetailsResponseDto> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<PCsResponseDto> AddAsync(CreatePCsRequestDto request, CancellationToken cancellationToken);
    Task UpdateAsync(int id, UpdatePCsRequestDto request, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}