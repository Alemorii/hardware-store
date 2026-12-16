using MakePc.Entities;
using Microsoft.EntityFrameworkCore;

namespace MakePc.Data.Repositories;

/// <summary>
/// Implementación con EF Core del repositorio de marcas.
/// </summary>
public class MarcaRepository(AppDbContext context) : IMarcaRepository
{
    public async Task<IReadOnlyList<Marca>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await context.Marcas
            .AsNoTracking()
            .OrderBy(m => m.Nombre)
            .ToListAsync(cancellationToken);
    }

    public async Task<Marca?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await context.Marcas
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await context.Marcas
            .AnyAsync(m => m.Id == id, cancellationToken);
    }
}
