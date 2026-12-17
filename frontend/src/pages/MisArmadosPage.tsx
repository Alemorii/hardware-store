import { useEffect, useState, type FormEvent } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { api } from '../api/client';
import type { Armado } from '../types';

export function MisArmadosPage() {
  const navigate = useNavigate();
  const [armados, setArmados] = useState<Armado[]>([]);
  const [nombre, setNombre] = useState('');
  const [loading, setLoading] = useState(true);
  const [creating, setCreating] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    api.armados
      .getAll()
      .then(setArmados)
      .catch((err) => setError(err instanceof Error ? err.message : 'Error al cargar tus armados.'))
      .finally(() => setLoading(false));
  }, []);

  const handleCreate = async (e: FormEvent) => {
    e.preventDefault();
    setError(null);
    const trimmed = nombre.trim() || 'Mi PC';
    if (trimmed.length < 2) {
      setError('El nombre del armado debe tener al menos 2 caracteres.');
      return;
    }

    setCreating(true);
    try {
      const created = await api.armados.create(trimmed);
      navigate(`/armador/${created.id}`);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'No se pudo crear el armado.');
      setCreating(false);
    }
  };

  const handleDelete = async (id: number, buildName: string) => {
    if (!window.confirm(`¿Eliminar el armado "${buildName}"?`)) return;
    try {
      await api.armados.delete(id);
      setArmados((prev) => prev.filter((a) => a.id !== id));
    } catch (err) {
      setError(err instanceof Error ? err.message : 'No se pudo eliminar el armado.');
    }
  };

  return (
    <div className="space-y-6">
      <div className="border-b border-zinc-800 pb-4">
        <span className="text-xs font-mono text-purple-400 uppercase">// BUILD_PROFILES</span>
        <h1 className="text-2xl font-mono font-bold text-zinc-100 mt-1">Mis armados de PC</h1>
      </div>

      {error && (
        <div role="alert" className="p-3 bg-red-500/10 border border-red-500/50 text-red-300 text-xs font-mono">
          [ERR] {error}
        </div>
      )}

      <form onSubmit={handleCreate} className="bg-zinc-900 border border-zinc-800 p-4 flex flex-wrap gap-3">
        <input
          type="text"
          maxLength={100}
          value={nombre}
          onChange={(e) => setNombre(e.target.value)}
          placeholder="Nombre del nuevo armado (ej: PC Gamer 2026)..."
          className="flex-1 min-w-[220px] px-3 py-2 bg-zinc-950 border border-zinc-700 text-sm text-zinc-100 focus:outline-none focus:border-emerald-500"
        />
        <button
          type="submit"
          disabled={creating}
          className="px-4 py-2 font-mono text-xs uppercase bg-emerald-500/20 border border-emerald-500 text-emerald-300 hover:bg-emerald-500/30 disabled:opacity-50 cursor-pointer"
        >
          {creating ? '[CREANDO...]' : '+ Nuevo armado'}
        </button>
      </form>

      {loading ? (
        <div className="py-12 text-center font-mono text-sm text-emerald-400">[CARGANDO_ARMADOS...]</div>
      ) : armados.length === 0 ? (
        <div className="p-8 bg-zinc-900 border border-zinc-800 text-center font-mono text-sm text-zinc-400">
          Todavía no creaste ningún armado. Creá uno arriba para empezar paso a paso.
        </div>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          {armados.map((a) => (
            <div key={a.id} className="bg-zinc-900 border border-zinc-800 p-5 flex flex-col justify-between gap-4">
              <div className="space-y-2">
                <div className="flex items-center justify-between gap-2">
                  <h2 className="font-mono font-bold text-lg text-zinc-100">{a.nombre}</h2>
                  <span
                    className={`px-2 py-0.5 text-[11px] font-mono uppercase border ${
                      a.validacion.esCompatible
                        ? 'border-emerald-500/50 bg-emerald-500/10 text-emerald-300'
                        : 'border-red-500/50 bg-red-500/10 text-red-300'
                    }`}
                  >
                    {a.validacion.esCompatible ? 'COMPATIBLE' : 'CON ERRORES'}
                  </span>
                </div>
                <p className="font-mono text-xs text-zinc-400">
                  {a.items.length} componente(s) · {a.validacion.potenciaEstimadaWatts}W est.
                </p>
                <p className="font-mono text-lg font-bold text-emerald-400">
                  ${a.total.toFixed(2)}
                </p>
              </div>

              <div className="flex items-center justify-between border-t border-zinc-800 pt-3">
                <Link
                  to={`/armador/${a.id}`}
                  className="px-3 py-1.5 text-xs font-mono uppercase bg-emerald-500/20 border border-emerald-500 text-emerald-300 hover:bg-emerald-500/30"
                >
                  &gt; Abrir armador
                </Link>
                <button
                  type="button"
                  onClick={() => handleDelete(a.id, a.nombre)}
                  className="px-3 py-1.5 text-xs font-mono uppercase border border-zinc-700 text-zinc-400 hover:border-red-500/60 hover:text-red-300 cursor-pointer"
                >
                  Eliminar
                </button>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
