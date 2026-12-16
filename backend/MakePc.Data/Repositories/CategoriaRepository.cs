using MakePc.Entities;
using Microsoft.EntityFrameworkCore;

namespace MakePc.Data.Repositories;

/// <summary>
/// Implementación con EF Core del repositorio de categorías.
/// </summary>
public class CategoriaRepository(AppDbContext context) : ICategoriaRepository
{
    public async Task<IReadOnlyList<Categoria>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await context.Categorias
            .AsNoTracking()
            .OrderBy(c => c.OrdenPaso ?? int.MaxValue)
            .ThenBy(c => c.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Categoria?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await context.Categorias
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await context.Categorias
            .AnyAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsByNameAsync(string nombre, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = nombre.Trim().ToLower();
        return await context.Categorias
            .AnyAsync(
                c => c.Nombre.ToLower() == normalized && (!excludeId.HasValue || c.Id != excludeId.Value),
                cancellationToken);
    }

    public async Task<bool> HasProductosAsync(int id, CancellationToken cancellationToken = default)
    {
        return await context.Productos
            .AnyAsync(p => p.CategoriaId == id, cancellationToken);
    }

    public async Task<Categoria> CreateAsync(Categoria categoria, CancellationToken cancellationToken = default)
    {
        context.Categorias.Add(categoria);
        await context.SaveChangesAsync(cancellationToken);
        return categoria;
    }

    public async Task<Categoria?> UpdateAsync(Categoria categoria, CancellationToken cancellationToken = default)
    {
        var existing = await context.Categorias.FindAsync([categoria.Id], cancellationToken);
        if (existing is null)
        {
            return null;
        }

        existing.Nombre = categoria.Nombre;
        await context.SaveChangesAsync(cancellationToken);
        return existing;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var existing = await context.Categorias.FindAsync([id], cancellationToken);
        if (existing is null)
        {
            return false;
        }

        context.Categorias.Remove(existing);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
