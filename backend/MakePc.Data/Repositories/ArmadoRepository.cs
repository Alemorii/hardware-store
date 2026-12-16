using MakePc.Entities;
using Microsoft.EntityFrameworkCore;

namespace MakePc.Data.Repositories;

/// <summary>
/// Implementación con EF Core del repositorio de armados.
/// </summary>
public class ArmadoRepository(AppDbContext context) : IArmadoRepository
{
    public async Task<IReadOnlyList<Armado>> GetAllAsync(string? userId = null, CancellationToken cancellationToken = default)
    {
        var query = QueryWithRelations();

        if (!string.IsNullOrWhiteSpace(userId))
        {
            query = query.Where(a => a.UserId == userId);
        }

        return await query
            .OrderByDescending(a => a.FechaCreacion)
            .ThenByDescending(a => a.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Armado?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await QueryWithRelations()
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<Armado> CreateAsync(Armado armado, CancellationToken cancellationToken = default)
    {
        context.Armados.Add(armado);
        await context.SaveChangesAsync(cancellationToken);
        return armado;
    }

    public async Task<Armado?> UpdateNombreAsync(int id, string nombre, CancellationToken cancellationToken = default)
    {
        var existing = await context.Armados.FindAsync([id], cancellationToken);
        if (existing is null)
        {
            return null;
        }

        existing.Nombre = nombre;
        await context.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var existing = await context.Armados.FindAsync([id], cancellationToken);
        if (existing is null)
        {
            return false;
        }

        context.Armados.Remove(existing);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task AddOrUpdateItemAsync(int armadoId, int productoId, int cantidad, CancellationToken cancellationToken = default)
    {
        var existing = await context.ArmadosProductos
            .FindAsync([armadoId, productoId], cancellationToken);

        if (existing is null)
        {
            context.ArmadosProductos.Add(new ArmadoProducto
            {
                ArmadoId = armadoId,
                ProductoId = productoId,
                Cantidad = cantidad
            });
        }
        else
        {
            existing.Cantidad = cantidad;
        }

        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveItemsByCategoriaAsync(
        int armadoId,
        int categoriaId,
        int? exceptProductoId = null,
        CancellationToken cancellationToken = default)
    {
        var toRemove = await context.ArmadosProductos
            .Where(ap => ap.ArmadoId == armadoId
                && ap.Producto!.CategoriaId == categoriaId
                && (!exceptProductoId.HasValue || ap.ProductoId != exceptProductoId.Value))
            .ToListAsync(cancellationToken);

        if (toRemove.Count == 0)
        {
            return;
        }

        context.ArmadosProductos.RemoveRange(toRemove);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> RemoveItemAsync(int armadoId, int productoId, CancellationToken cancellationToken = default)
    {
        var existing = await context.ArmadosProductos
            .FindAsync([armadoId, productoId], cancellationToken);

        if (existing is null)
        {
            return false;
        }

        context.ArmadosProductos.Remove(existing);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private IQueryable<Armado> QueryWithRelations() => context.Armados
        .AsNoTracking()
        .Include(a => a.Items)
            .ThenInclude(i => i.Producto)
                .ThenInclude(p => p!.Categoria)
        .Include(a => a.Items)
            .ThenInclude(i => i.Producto)
                .ThenInclude(p => p!.Marca);
}
