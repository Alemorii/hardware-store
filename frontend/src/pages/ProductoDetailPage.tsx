import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { api } from '../api/client';
import { useAuth } from '../context/AuthContext';
import type { ProductoDetalle } from '../types';

const SPEC_LABELS: Record<string, string> = {
  socket: 'Socket',
  nucleos: 'Núcleos',
  hilos: 'Hilos',
  frecuenciaBaseGhz: 'Frecuencia base (GHz)',
  frecuenciaBoostGhz: 'Frecuencia boost (GHz)',
  tdpWatts: 'TDP (W)',
  graficosIntegrados: 'Gráficos integrados',
  tipoMemoria: 'Tipo de memoria',
  factorForma: 'Factor de forma',
  slotsRam: 'Slots RAM',
  maxRamGb: 'RAM máxima (GB)',
  slotsM2: 'Slots M.2',
  chipset: 'Chipset',
  tipo: 'Tipo',
  capacidadGb: 'Capacidad (GB)',
  modulos: 'Módulos',
  frecuenciaMhz: 'Frecuencia (MHz)',
  latenciaCl: 'Latencia CL',
  vramGb: 'VRAM (GB)',
  longitudMm: 'Longitud (mm)',
  lecturaMbS: 'Lectura (MB/s)',
  escrituraMbS: 'Escritura (MB/s)',
  potenciaWatts: 'Potencia (W)',
  certificacion: 'Certificación',
  modular: 'Modular',
  factorFormaMaximo: 'Factor de forma máx.',
  maxLongitudGpuMm: 'Largo máx. GPU (mm)',
  incluyeVentiladores: 'Incluye ventiladores',
};

function formatSpecValue(value: string | number | boolean | null): string {
  if (value === null || value === undefined) return '—';
  if (typeof value === 'boolean') return value ? 'Sí' : 'No';
  return String(value);
}

export function ProductoDetailPage() {
  const { id } = useParams();
  const { user } = useAuth();
  const navigate = useNavigate();

  const [producto, setProducto] = useState<ProductoDetalle | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [deleting, setDeleting] = useState(false);

  useEffect(() => {
    const numericId = Number(id);
    if (!numericId) {
      setError('ID de producto inválido.');
      setLoading(false);
      return;
    }

    api.productos
      .getById(numericId)
      .then(setProducto)
      .catch((err) => setError(err instanceof Error ? err.message : 'No se pudo cargar el producto.'))
      .finally(() => setLoading(false));
  }, [id]);

  const handleDelete = async () => {
    if (!producto || !window.confirm(`¿Eliminar "${producto.nombre}"?`)) return;
    setDeleting(true);
    try {
      await api.productos.delete(producto.id);
      navigate('/productos');
    } catch (err) {
      setError(err instanceof Error ? err.message : 'No se pudo eliminar el producto.');
      setDeleting(false);
    }
  };

  if (loading) {
    return <div className="py-12 text-center font-mono text-sm text-emerald-400">[CARGANDO_FICHA...]</div>;
  }

  if (error || !producto) {
    return (
      <div className="max-w-lg mx-auto bg-zinc-900 border border-zinc-800 p-6 space-y-4">
        <p className="font-mono text-sm text-red-400">[ERR] {error ?? 'Producto no encontrado.'}</p>
        <Link to="/productos" className="inline-block font-mono text-xs text-emerald-400 hover:underline">
          &lt; Volver al catálogo
        </Link>
      </div>
    );
  }

  const specEntries = producto.specs ? Object.entries(producto.specs) : [];

  return (
    <div className="max-w-3xl mx-auto space-y-6">
      <Link to="/productos" className="inline-block font-mono text-xs text-zinc-400 hover:text-emerald-400">
        &lt; Volver al catálogo
      </Link>

      <div className="bg-zinc-900 border border-zinc-800 p-6 space-y-6">
        <div className="flex flex-wrap items-start justify-between gap-4 border-b border-zinc-800 pb-4">
          <div>
            <div className="flex items-center gap-3 text-xs font-mono uppercase">
              <span className="text-purple-400">{producto.categoriaNombre}</span>
              <span className="text-zinc-600">//</span>
              <span className="text-zinc-300">{producto.marcaNombre}</span>
            </div>
            <h1 className="text-2xl font-mono font-bold text-zinc-100 mt-1">{producto.nombre}</h1>
            {producto.modelo && (
              <p className="font-mono text-xs text-zinc-500 mt-1">MODELO: {producto.modelo}</p>
            )}
          </div>

          <div className="text-right">
            <span className="text-xs font-mono text-zinc-500 uppercase block">Precio</span>
            <span className="font-mono text-2xl font-bold text-emerald-400">
              ${producto.precio.toFixed(2)}
            </span>
            <span className="text-xs font-mono text-zinc-400 block mt-1">
              Stock: {producto.cantidad} u.
            </span>
          </div>
        </div>

        {producto.imagenUrl && (
          <img
            src={producto.imagenUrl}
            alt={producto.nombre}
            className="w-full max-h-64 object-contain bg-zinc-950 border border-zinc-800 p-2"
          />
        )}

        <div>
          <h2 className="font-mono text-xs text-purple-400 uppercase mb-3">
            // Especificaciones técnicas
          </h2>
          {specEntries.length === 0 ? (
            <p className="font-mono text-xs text-zinc-500">
              Este componente no posee especificaciones técnicas adicionales.
            </p>
          ) : (
            <dl className="grid grid-cols-1 sm:grid-cols-2 border-t border-l border-zinc-800">
              {specEntries.map(([key, val]) => (
                <div key={key} className="p-3 border-r border-b border-zinc-800 bg-zinc-950/60">
                  <dt className="text-[11px] font-mono text-zinc-500 uppercase">
                    {SPEC_LABELS[key] ?? key}
                  </dt>
                  <dd className="font-mono text-sm text-zinc-100 mt-0.5">
                    {formatSpecValue(val)}
                  </dd>
                </div>
              ))}
            </dl>
          )}
        </div>

        {user && (
          <div className="flex flex-wrap items-center justify-end gap-3 border-t border-zinc-800 pt-4">
            <Link
              to={`/productos/${producto.id}/editar`}
              className="px-4 py-2 text-xs font-mono uppercase border border-zinc-700 text-zinc-200 hover:border-emerald-500 hover:text-emerald-300"
            >
              Editar
            </Link>
            <button
              type="button"
              disabled={deleting}
              onClick={handleDelete}
              className="px-4 py-2 text-xs font-mono uppercase border border-red-500/50 text-red-300 hover:bg-red-500/15 disabled:opacity-50 cursor-pointer"
            >
              {deleting ? '[ELIMINANDO...]' : 'Eliminar'}
            </button>
          </div>
        )}
      </div>
    </div>
  );
}
