using kolokwium.Exceptions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebApplication1.DTOs;
using WebApplication1.infrastructure;
using WebApplication1.Models;

namespace WebApplication1.Services;

public class PcService(DatabaseContext ctx) : IPcService {
    public async Task<IEnumerable<PcResponseDto>> GetAllAsync(CancellationToken cancellationToken) {
        return await ctx.PCs.Select(pc => new PcResponseDto(
            pc.Id,
            pc.Name,
            pc.Weight,
            pc.Warranty,
            pc.CreatedAt,
            pc.Stock
            )).ToListAsync(cancellationToken);
    }

    public async Task<PcDetailsResponseDto> GetByIdAsync(int id, CancellationToken cancellationToken) {
        return await ctx.PCs.Where(e => e.Id == id)
            .Select(pc => new PcDetailsResponseDto (
                pc.Id,
                pc.Name,
                pc.Weight,
                pc.Warranty,
                pc.CreatedAt,
                pc.Stock,
                pc.PCComponents.Select(pcc => new PcComponentResponseDto (
                    pcc.Amount,
                    new ComponentsResponseDto (
                        pcc.Component.Code,
                        pcc.Component.Description,
                        pcc.Component.Name,
                        new ComponentManufacturerResponseDto (
                            pcc.Component.ComponentManufacturer.Id,
                            pcc.Component.ComponentManufacturer.Abbreviation,
                            pcc.Component.ComponentManufacturer.FullName,
                            pcc.Component.ComponentManufacturer.FoundationDate
                        ),
                        new ComponentTypeResponseDto(
                            pcc.Component.ComponentType.Id,
                            pcc.Component.ComponentType.Abbreviation,
                            pcc.Component.ComponentType.Name
                            )
                    )
                )).ToList()
            )).FirstOrDefaultAsync(cancellationToken)
               ?? throw new NotFoundException($"Pc with id {id} not found");
    }

    public async Task<PcResponseDto> AddAsync(CreatePcRequestDto request, CancellationToken cancellationToken) {
        var pc = new Pc {
            Name = request.Name,
            Weight = request.Weight,
            Warranty = request.Warranty,
            CreatedAt = request.CreatedAt,
            Stock =  request.Stock
        };
        ctx.Add(pc);
        await ctx.SaveChangesAsync(cancellationToken);

        return new PcResponseDto(
            pc.Id,
            pc.Name,
            pc.Weight,
            pc.Warranty,
            pc.CreatedAt,
            pc.Stock);
    }

    public async Task UpdateAsync(int id, UpdatePcRequestDto request, CancellationToken cancellationToken) {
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