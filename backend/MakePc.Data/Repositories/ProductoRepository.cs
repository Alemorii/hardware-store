using MakePc.Entities;
using Microsoft.EntityFrameworkCore;

namespace MakePc.Data.Repositories;

/// <summary>
/// Implementación con EF Core del repositorio de productos.
/// </summary>
public class ProductoRepository(AppDbContext context) : IProductoRepository
{
    public async Task<IReadOnlyList<Producto>> GetAllAsync(int? categoriaId = null, CancellationToken cancellationToken = default)
    {
        var query = QueryWithRelations();

        if (categoriaId.HasValue)
        {
            query = query.Where(p => p.CategoriaId == categoriaId.Value);
        }

        return await query
            .OrderBy(p => p.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Producto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await QueryWithRelations()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<Producto> CreateAsync(Producto producto, CancellationToken cancellationToken = default)
    {
        context.Productos.Add(producto);
        await context.SaveChangesAsync(cancellationToken);
        await LoadRelationsAsync(producto, cancellationToken);
        return producto;
    }

    public async Task<Producto?> UpdateAsync(Producto producto, CancellationToken cancellationToken = default)
    {
        var existing = await context.Productos.FindAsync([producto.Id], cancellationToken);
        if (existing is null)
        {
            return null;
        }

        existing.Nombre = producto.Nombre;
        existing.Modelo = producto.Modelo;
        existing.ImagenUrl = producto.ImagenUrl;
        existing.Precio = producto.Precio;
        existing.Cantidad = producto.Cantidad;
        existing.CategoriaId = producto.CategoriaId;
        existing.MarcaId = producto.MarcaId;

        await context.SaveChangesAsync(cancellationToken);
        await LoadRelationsAsync(existing, cancellationToken);
        return existing;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var existing = await context.Productos.FindAsync([id], cancellationToken);
        if (existing is null)
        {
            return false;
        }

        context.Productos.Remove(existing);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private IQueryable<Producto> QueryWithRelations() => context.Productos
        .AsNoTracking()
        .Include(p => p.Categoria)
        .Include(p => p.Marca);

    private async Task LoadRelationsAsync(Producto producto, CancellationToken cancellationToken)
    {
        await context.Entry(producto).Reference(p => p.Categoria).LoadAsync(cancellationToken);
        await context.Entry(producto).Reference(p => p.Marca).LoadAsync(cancellationToken);
    }
}
