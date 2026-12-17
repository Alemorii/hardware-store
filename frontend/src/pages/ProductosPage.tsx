import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { api } from '../api/client';
import { ProductThumb } from '../components/ProductThumb';
import { useAuth } from '../context/AuthContext';
import type { Categoria, Marca, Producto } from '../types';

export function ProductosPage() {
  const { user } = useAuth();
  const [productos, setProductos] = useState<Producto[]>([]);
  const [categorias, setCategorias] = useState<Categoria[]>([]);
  const [marcas, setMarcas] = useState<Marca[]>([]);

  const [categoriaId, setCategoriaId] = useState<string>('');
  const [marcaId, setMarcaId] = useState<string>('');
  const [busqueda, setBusqueda] = useState<string>('');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    Promise.all([api.categorias.getAll(), api.marcas.getAll()])
      .then(([cats, mks]) => {
        setCategorias(cats);
        setMarcas(mks);
      })
      .catch(() => {
        // Los filtros quedan vacíos si falla la carga inicial
      });
  }, []);

  useEffect(() => {
    let cancelled = false;
    setLoading(true);
    setError(null);

    api.productos
      .getAll({
        categoriaId: categoriaId ? Number(categoriaId) : undefined,
        marcaId: marcaId ? Number(marcaId) : undefined,
        busqueda: busqueda || undefined,
      })
      .then((data) => {
        if (!cancelled) setProductos(data);
      })
      .catch((err) => {
        if (!cancelled) setError(err instanceof Error ? err.message : 'Error al cargar productos.');
      })
      .finally(() => {
        if (!cancelled) setLoading(false);
      });

    return () => {
      cancelled = true;
    };
  }, [categoriaId, marcaId, busqueda]);

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-end justify-between gap-4 border-b border-zinc-800 pb-4">
        <div>
          <span className="text-xs font-mono text-purple-400 uppercase">// HARDWARE_INDEX</span>
          <h1 className="text-2xl font-mono font-bold text-zinc-100 mt-1">Catálogo de componentes</h1>
        </div>
        <div className="flex items-center gap-2">
          <Link
            to="/armador"
            className="px-3 py-2 text-xs font-mono uppercase bg-emerald-500/20 border border-emerald-500 text-emerald-300 hover:bg-emerald-500/30"
          >
            &gt; Ir al Armador
          </Link>
          {user && (
            <Link
              to="/productos/nuevo"
              className="px-3 py-2 text-xs font-mono uppercase border border-zinc-700 text-zinc-200 hover:border-emerald-500 hover:text-emerald-300"
            >
              + Nuevo producto
            </Link>
          )}
        </div>
      </div>

      {/* Filtros */}
      <div className="grid grid-cols-1 sm:grid-cols-3 gap-3 bg-zinc-900 border border-zinc-800 p-4">
        <input
          type="search"
          value={busqueda}
          onChange={(e) => setBusqueda(e.target.value)}
          placeholder="Buscar nombre o modelo..."
          className="px-3 py-2 bg-zinc-950 border border-zinc-700 text-sm text-zinc-100 focus:outline-none focus:border-emerald-500"
        />

        <select
          value={categoriaId}
          onChange={(e) => setCategoriaId(e.target.value)}
          className="px-3 py-2 bg-zinc-950 border border-zinc-700 text-sm text-zinc-100 focus:outline-none focus:border-emerald-500"
        >
          <option value="">Todas las categorías</option>
          {categorias.map((c) => (
            <option key={c.id} value={c.id}>
              {c.nombre}
            </option>
          ))}
        </select>

        <select
          value={marcaId}
          onChange={(e) => setMarcaId(e.target.value)}
          className="px-3 py-2 bg-zinc-950 border border-zinc-700 text-sm text-zinc-100 focus:outline-none focus:border-emerald-500"
        >
          <option value="">Todas las marcas</option>
          {marcas.map((m) => (
            <option key={m.id} value={m.id}>
              {m.nombre}
            </option>
          ))}
        </select>
      </div>

      {error && (
        <div role="alert" className="p-3 bg-red-500/10 border border-red-500/50 text-red-300 text-xs font-mono">
          [ERR] {error}
        </div>
      )}

      {loading ? (
        <div className="py-12 text-center font-mono text-sm text-emerald-400">
          [CARGANDO_COMPONENTES...]
        </div>
      ) : productos.length === 0 ? (
        <div className="p-8 bg-zinc-900 border border-zinc-800 text-center font-mono text-sm text-zinc-400">
          No se encontraron componentes con los filtros seleccionados.
        </div>
      ) : (
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4">
          {productos.map((p) => (
            <Link
              key={p.id}
              to={`/productos/${p.id}`}
              className="group bg-zinc-900 border border-zinc-800 p-4 flex flex-col justify-between gap-3 hover:border-emerald-500/60 transition-colors"
            >
              <div>
                <div className="flex items-start gap-3">
                  <ProductThumb
                    imagenUrl={p.imagenUrl}
                    nombre={p.nombre}
                    categoriaNombre={p.categoriaNombre}
                  />
                  <div className="min-w-0">
                    <div className="flex items-center gap-2 text-[11px] font-mono uppercase">
                      <span className="text-purple-400">{p.categoriaNombre}</span>
                      <span className="text-zinc-600">//</span>
                      <span className="text-zinc-500">{p.marcaNombre}</span>
                    </div>
                    <h2 className="font-mono font-semibold text-zinc-100 mt-1 group-hover:text-emerald-300 transition-colors">
                      {p.nombre}
                    </h2>
                    {p.modelo && (
                      <p className="text-xs font-mono text-zinc-500 mt-0.5 truncate">{p.modelo}</p>
                    )}
                  </div>
                </div>
              </div>

              <div className="flex items-center justify-between border-t border-zinc-800 pt-3">
                <span className="font-mono text-base font-bold text-emerald-400">
                  ${p.precio.toFixed(2)}
                </span>
                <span className="text-xs font-mono text-zinc-400 group-hover:text-emerald-300">
                  Ver specs &gt;
                </span>
              </div>
            </Link>
          ))}
        </div>
      )}
    </div>
  );
}
