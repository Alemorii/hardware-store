using MakePc.DAL.Data;
using MakePc.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace MakePc.DAL.Repositories;

/// <summary>
/// Implementación con EF Core del repositorio de productos.
/// </summary>
public class ProductoRepository(AppDbContext context) : IProductoRepository
{
    public async Task<IReadOnlyList<Producto>> GetAllAsync(int? categoriaId = null, CancellationToken cancellationToken = default)
    {
        var query = context.Productos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .AsQueryable();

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
        return await context.Productos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<Producto> CreateAsync(Producto producto, CancellationToken cancellationToken = default)
    {
        context.Productos.Add(producto);
        await context.SaveChangesAsync(cancellationToken);
        await context.Entry(producto).Reference(p => p.Categoria).LoadAsync(cancellationToken);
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
        existing.Precio = producto.Precio;
        existing.Cantidad = producto.Cantidad;
        existing.CategoriaId = producto.CategoriaId;

        await context.SaveChangesAsync(cancellationToken);
        await context.Entry(existing).Reference(p => p.Categoria).LoadAsync(cancellationToken);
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
}
