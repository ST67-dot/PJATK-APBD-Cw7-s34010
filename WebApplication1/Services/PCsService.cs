using kolokwium.Exceptions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebApplication1.DTOs;
using WebApplication1.infrastructure;
using WebApplication1.Models;

namespace WebApplication1.Services;

public class PCsService(DatabaseContext ctx) : IPCsService {
    public async Task<IEnumerable<PCsResponseDto>> GetAllAsync(CancellationToken cancellationToken) {
        return await ctx.PCs.Select(pc => new PCsResponseDto(
            pc.Id,
            pc.Name,
            pc.Weight,
            pc.Warranty,
            pc.CreatedAt,
            pc.Stock
            )).ToListAsync(cancellationToken);
    }

    public async Task<PCsDetailsResponseDto> GetByIdAsync(int id, CancellationToken cancellationToken) {
        return await ctx.PCs.Where(e => e.Id == id)
            .Select(pc => new PCsDetailsResponseDto (
                pc.Id,
                pc.Name,
                pc.Weight,
                pc.Warranty,
                pc.CreatedAt,
                pc.Stock,
                pc.PCComponents.Select(pcc => new PcComponentResponseDto (
                    pcc.Amount,
                    new ComponentsResponseDto (
                        pcc.Components.Code,
                        pcc.Components.Description,
                        pcc.Components.Name,
                        new ComponentsManufacturerResponseDto (
                            pcc.Components.ComponentManufacturers.Id,
                            pcc.Components.ComponentManufacturers.Abbreviation,
                            pcc.Components.ComponentManufacturers.FullName,
                            pcc.Components.ComponentManufacturers.FoundationDate
                        ),
                        new ComponentTypesResponseDto(
                            pcc.Components.ComponentTypes.Id,
                            pcc.Components.ComponentTypes.Abbreviation,
                            pcc.Components.ComponentTypes.Name
                            )
                    )
                )).ToList()
            )).FirstOrDefaultAsync(cancellationToken)
               ?? throw new NotFoundException($"Pc with id {id} not found");
    }

    public async Task<PCsResponseDto> AddAsync(CreatePCsRequestDto request, CancellationToken cancellationToken) {
        var pc = new PCs {
            Name = request.Name,
            Weight = request.Weight,
            Warranty = request.Warranty,
            CreatedAt = request.CreatedAt,
            Stock =  request.Stock
        };
        ctx.Add(pc);
        await ctx.SaveChangesAsync(cancellationToken);

        return new PCsResponseDto(
            pc.Id,
            pc.Name,
            pc.Weight,
            pc.Warranty,
            pc.CreatedAt,
            pc.Stock);
    }

    public async Task UpdateAsync(int id, UpdatePCsRequestDto request, CancellationToken cancellationToken) {
        int affectedRows = await ctx.PCs.Where(e => e.Id == id)
            .ExecuteUpdateAsync(setters => setters
                    .SetProperty(e => e.Name, request.Name)
                    .SetProperty(e => e.Weight, request.Weight)
                    .SetProperty(e => e.Warranty, request.Warranty)
                    .SetProperty(e => e.CreatedAt, request.CreatedAt)
                    .SetProperty(e => e.Stock, request.Stock),
                cancellationToken
            );
        if (affectedRows == 0)
        {
            throw new NotFoundException($"PC with id {id} not found");
        }
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken) {
        int affectedRows = await ctx.PCs.Where(e => e.Id == id)
            .ExecuteDeleteAsync(cancellationToken);
        
        if (affectedRows == 0) {
            throw new NotFoundException($"PC with id {id} not found");
        }
    }
}