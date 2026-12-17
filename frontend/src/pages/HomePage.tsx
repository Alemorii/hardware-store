import { Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export function HomePage() {
  const { user } = useAuth();

  return (
    <div className="space-y-10 py-4">
      <section className="bg-zinc-900 border border-zinc-800 p-6 sm:p-10 space-y-6">
        <div className="space-y-2">
          <span className="text-xs font-mono text-purple-400 uppercase tracking-wider">
            // SYSTEM_INIT · PC_BUILDER_v1.0
          </span>
          <h1 className="text-3xl sm:text-4xl font-mono font-bold text-zinc-100">
            MakePC,Arma tu PC sin errores
          </h1>
          <p className="text-sm sm:text-base text-zinc-400 max-w-2xl">
            Elegí cada componente paso a paso desde el procesador hasta el gabinete. Validamos socket,
            memoria RAM, tamaño de placa de video y consumo eléctrico en tiempo real.
          </p>
        </div>

        <div className="flex flex-wrap items-center gap-3">
          <Link
            to="/armador"
            className="px-5 py-2.5 text-xs font-mono uppercase bg-emerald-500/20 border border-emerald-500 text-emerald-300 hover:bg-emerald-500/30 transition-colors"
          >
            &gt; {user ? 'Ir a mis armados' : 'Comenzar armado'}
          </Link>
          <Link
            to="/productos"
            className="px-5 py-2.5 text-xs font-mono uppercase border border-zinc-700 text-zinc-200 hover:border-emerald-500 hover:text-emerald-300 transition-colors"
          >
            Explorar catálogo
          </Link>
          {!user && (
            <Link
              to="/login"
              className="px-4 py-2.5 text-xs font-mono uppercase text-zinc-400 hover:text-purple-300 transition-colors"
            >
              Iniciar sesión
            </Link>
          )}
        </div>
      </section>

      <section className="grid grid-cols-1 md:grid-cols-3 gap-4">
        <div className="bg-zinc-900 border border-zinc-800 p-5 space-y-2">
          <span className="font-mono text-xs text-emerald-400">[01] PASO_A_PASO</span>
          <h2 className="font-mono font-semibold text-zinc-100">7 etapas guiadas</h2>
          <p className="text-xs text-zinc-400">
            Desde CPU y Motherboard hasta Fuente y Gabinete, filtrando opciones válidas en cada paso.
          </p>
        </div>

        <div className="bg-zinc-900 border border-zinc-800 p-5 space-y-2">
          <span className="font-mono text-xs text-purple-400">[02] VALIDACIÓN_REAL</span>
          <h2 className="font-mono font-semibold text-zinc-100">Motor de compatibilidad</h2>
          <p className="text-xs text-zinc-400">
            Detecta conflictos de socket, DDR4/DDR5, largo de GPU, factor de forma y margen de watts.
          </p>
        </div>

        <div className="bg-zinc-900 border border-zinc-800 p-5 space-y-2">
          <span className="font-mono text-xs text-emerald-400">[03] CATÁLOGO_TPT</span>
          <h2 className="font-mono font-semibold text-zinc-100">Fichas técnicas tipadas</h2>
          <p className="text-xs text-zinc-400">
            Consultá núcleos, frecuencias, VRAM, slots M.2 y certificación de cada componente.
          </p>
        </div>
      </section>
    </div>
  );
}
