import { Link } from 'react-router-dom';

export function NotFoundPage() {
  return (
    <div className="max-w-lg mx-auto mt-12 bg-zinc-900 border border-zinc-800 p-8 text-center">
      <p className="font-mono text-xs text-red-400 uppercase tracking-widest">STATUS // 404</p>
      <h1 className="font-mono text-3xl font-bold text-zinc-100 mt-2">Ruta no encontrada</h1>
      <p className="text-sm text-zinc-400 mt-3">
        El módulo o dirección solicitada no existe en el sistema MakePC.
      </p>
      <Link
        to="/"
        className="inline-block mt-6 px-4 py-2 font-mono text-xs uppercase bg-emerald-500/20 border border-emerald-500 text-emerald-300 hover:bg-emerald-500/30"
      >
        &gt; Volver al catálogo
      </Link>
    </div>
  );
}
