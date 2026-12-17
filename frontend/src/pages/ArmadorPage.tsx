import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { api } from '../api/client';
import { ProductThumb } from '../components/ProductThumb';
import type { Armado, Categoria, ProductoDetalle } from '../types';

function formatSpecSummary(specs: ProductoDetalle['specs']): string[] {
  if (!specs) return [];
  const tags: string[] = [];
  if (specs.socket) tags.push(String(specs.socket));
  if (specs.nucleos) tags.push(`${specs.nucleos}C/${specs.hilos}T`);
  if (specs.frecuenciaBoostGhz) tags.push(`${specs.frecuenciaBoostGhz} GHz`);
  if (specs.tipoMemoria) tags.push(String(specs.tipoMemoria));
  if (specs.factorForma) tags.push(String(specs.factorForma));
  if (specs.slotsRam) tags.push(`${specs.slotsRam} slots`);
  if (specs.tipo && specs.capacidadGb) tags.push(`${specs.tipo} ${specs.capacidadGb}GB`);
  else if (specs.capacidadGb) tags.push(`${specs.capacidadGb} GB`);
  if (specs.frecuenciaMhz) tags.push(`${specs.frecuenciaMhz} MHz`);
  if (specs.vramGb) tags.push(`${specs.vramGb} GB VRAM`);
  if (specs.longitudMm) tags.push(`${specs.longitudMm} mm`);
  if (specs.tdpWatts) tags.push(`${specs.tdpWatts}W`);
  if (specs.potenciaWatts) tags.push(`${specs.potenciaWatts}W`);
  if (specs.certificacion) tags.push(String(specs.certificacion));
  if (specs.factorFormaMaximo) tags.push(`Hasta ${specs.factorFormaMaximo}`);
  if (specs.maxLongitudGpuMm) tags.push(`GPU ≤ ${specs.maxLongitudGpuMm} mm`);
  return tags.slice(0, 3);
}

export function ArmadorPage() {
  const { id } = useParams();
  const armadoId = Number(id);

  const [armado, setArmado] = useState<Armado | null>(null);
  const [pasos, setPasos] = useState<Categoria[]>([]);
  const [stepIndex, setStepIndex] = useState(0);
  const [opciones, setOpciones] = useState<ProductoDetalle[]>([]);
  const [cantidades, setCantidades] = useState<Record<number, number>>({});

  const [loading, setLoading] = useState(true);
  const [loadingOpciones, setLoadingOpciones] = useState(false);
  const [busyProductoId, setBusyProductoId] = useState<number | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!armadoId) {
      setError('ID de armado inválido.');
      setLoading(false);
      return;
    }

    Promise.all([api.armados.getById(armadoId), api.categorias.getAll()])
      .then(([build, cats]) => {
        setArmado(build);
        const ordenadas = cats
          .filter((c) => c.ordenPaso !== null)
          .sort((a, b) => (a.ordenPaso ?? 99) - (b.ordenPaso ?? 99));
        setPasos(ordenadas);
      })
      .catch((err) => setError(err instanceof Error ? err.message : 'No se pudo cargar el armado.'))
      .finally(() => setLoading(false));
  }, [armadoId]);

  const pasoActual = pasos[stepIndex];

  useEffect(() => {
    if (!armadoId || !pasoActual) return;
    let cancelled = false;
    setLoadingOpciones(true);

    api.armados
      .getOpciones(armadoId, pasoActual.id)
      .then((data) => {
        if (!cancelled) setOpciones(data);
      })
      .catch((err) => {
        if (!cancelled) setError(err instanceof Error ? err.message : 'Error al cargar opciones compatibles.');
      })
      .finally(() => {
        if (!cancelled) setLoadingOpciones(false);
      });

    return () => {
      cancelled = true;
    };
  }, [armadoId, pasoActual, armado?.items]);

  const handleSelectProducto = async (productoId: number) => {
    if (!armadoId || !pasoActual) return;
    const cantidad = pasoActual.maxCantidad > 1 ? cantidades[productoId] ?? 1 : 1;

    setBusyProductoId(productoId);
    setError(null);
    try {
      const updated = await api.armados.addOrUpdateItem(armadoId, productoId, cantidad);
      setArmado(updated);
      if (pasoActual.maxCantidad === 1 && stepIndex < pasos.length - 1) {
        setStepIndex((i) => i + 1);
      }
    } catch (err) {
      setError(err instanceof Error ? err.message : 'No se pudo agregar el componente.');
    } finally {
      setBusyProductoId(null);
    }
  };

  const handleRemoveItem = async (productoId: number) => {
    if (!armadoId) return;
    setError(null);
    try {
      const updated = await api.armados.removeItem(armadoId, productoId);
      setArmado(updated);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'No se pudo quitar el componente.');
    }
  };

  if (loading) {
    return <div className="py-12 text-center font-mono text-sm text-emerald-400">[INICIALIZANDO_ARMADOR...]</div>;
  }

  if (!armado) {
    return (
      <div className="max-w-lg mx-auto bg-zinc-900 border border-zinc-800 p-6 space-y-4">
        <p className="font-mono text-sm text-red-400">[ERR] {error ?? 'Armado no encontrado.'}</p>
        <Link to="/armador" className="inline-block font-mono text-xs text-emerald-400 hover:underline">
          &lt; Volver a mis armados
        </Link>
      </div>
    );
  }

  const selectedIds = new Set(armado.items.map((i) => i.productoId));

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-center justify-between gap-3 border-b border-zinc-800 pb-4">
        <div>
          <Link to="/armador" className="font-mono text-xs text-zinc-400 hover:text-emerald-400">
            &lt; Mis armados
          </Link>
          <h1 className="text-2xl font-mono font-bold text-zinc-100 mt-1">{armado.nombre}</h1>
        </div>
        <div className="font-mono text-xs text-purple-400 uppercase">
          // PASO {stepIndex + 1} DE {pasos.length}
        </div>
      </div>

      {/* Stepper */}
      <nav aria-label="Pasos del armado" className="grid grid-cols-2 sm:grid-cols-4 lg:grid-cols-7 gap-2">
        {pasos.map((paso, idx) => {
          const active = idx === stepIndex;
          const tieneItem = armado.items.some((i) => i.categoriaId === paso.id);
          return (
            <button
              key={paso.id}
              type="button"
              onClick={() => setStepIndex(idx)}
              className={`px-2.5 py-2 text-left font-mono text-xs border transition-colors cursor-pointer ${
                active
                  ? 'border-emerald-500 bg-emerald-500/20 text-emerald-300'
                  : tieneItem
                    ? 'border-emerald-500/40 bg-zinc-900 text-zinc-200 hover:border-emerald-500'
                    : 'border-zinc-800 bg-zinc-900 text-zinc-400 hover:border-zinc-700'
              }`}
            >
              <span className="block text-[10px] text-zinc-500">0{idx + 1}</span>
              <span className="truncate block">{paso.nombre}</span>
            </button>
          );
        })}
      </nav>

      {error && (
        <div role="alert" className="p-3 bg-red-500/10 border border-red-500/50 text-red-300 text-xs font-mono">
          [ERR] {error}
        </div>
      )}

      {/* Layout 2 columnas: Opciones compatibles + Resumen */}
      <div className="grid grid-cols-1 lg:grid-cols-12 gap-6 items-start">
        <section className="lg:col-span-8 space-y-4">
          <div className="bg-zinc-900 border border-zinc-800 p-4 flex flex-wrap items-center justify-between gap-2">
            <div>
              <h2 className="font-mono text-lg font-bold text-zinc-100">
                Elegí {pasoActual?.nombre}
              </h2>
              <p className="text-xs font-mono text-zinc-400">
                Mostrando solo componentes compatibles con tu selección actual.
              </p>
            </div>
            {pasoActual && pasoActual.maxCantidad > 1 && (
              <span className="px-2 py-1 text-[11px] font-mono bg-purple-500/15 border border-purple-500/40 text-purple-300">
                MÁX. {pasoActual.maxCantidad} UNIDADES
              </span>
            )}
          </div>

          {loadingOpciones ? (
            <div className="py-12 text-center font-mono text-sm text-emerald-400">
              [FILTRANDO_COMPATIBLES...]
            </div>
          ) : opciones.length === 0 ? (
            <div className="p-6 bg-zinc-900 border border-zinc-800 font-mono text-sm text-zinc-400">
              No hay opciones compatibles para esta categoría con los componentes actuales.
            </div>
          ) : (
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              {opciones.map((op) => {
                const isSelected = selectedIds.has(op.id);
                const qty = cantidades[op.id] ?? 1;
                return (
                  <div
                    key={op.id}
                    className={`bg-zinc-900 border p-4 flex flex-col justify-between gap-4 ${
                      isSelected ? 'border-emerald-500' : 'border-zinc-800'
                    }`}
                  >
                    <div className="flex items-start gap-3">
                      <ProductThumb
                        imagenUrl={op.imagenUrl}
                        nombre={op.nombre}
                        categoriaNombre={op.categoriaNombre}
                      />
                      <div className="min-w-0">
                        <span className="text-[11px] font-mono text-zinc-500 uppercase">
                          {op.marcaNombre}
                        </span>
                        <h3 className="font-mono font-semibold text-zinc-100 text-sm">{op.nombre}</h3>
                        {formatSpecSummary(op.specs).length > 0 && (
                          <div className="flex flex-wrap gap-1 mt-1.5 mb-1">
                            {formatSpecSummary(op.specs).map((tag) => (
                              <span
                                key={tag}
                                className="px-1.5 py-0.5 text-[10px] font-mono bg-zinc-950 border border-zinc-800 text-zinc-300"
                              >
                                {tag}
                              </span>
                            ))}
                          </div>
                        )}
                        <Link
                          to={`/productos/${op.id}`}
                          target="_blank"
                          rel="noopener noreferrer"
                          className="text-[11px] font-mono text-emerald-400 hover:underline"
                        >
                          Ver specs &gt;
                        </Link>
                      </div>
                    </div>

                    <div className="flex items-center justify-between gap-2 border-t border-zinc-800 pt-3">
                      <span className="font-mono font-bold text-emerald-400">${op.precio.toFixed(2)}</span>

                      <div className="flex items-center gap-2">
                        {pasoActual && pasoActual.maxCantidad > 1 && (
                          <select
                            aria-label="Cantidad"
                            value={qty}
                            onChange={(e) =>
                              setCantidades((prev) => ({ ...prev, [op.id]: Number(e.target.value) }))
                            }
                            className="px-2 py-1 bg-zinc-950 border border-zinc-700 text-xs font-mono text-zinc-100"
                          >
                            {Array.from({ length: pasoActual.maxCantidad }, (_, n) => n + 1).map((n) => (
                              <option key={n} value={n}>
                                x{n}
                              </option>
                            ))}
                          </select>
                        )}
                        <button
                          type="button"
                          disabled={busyProductoId === op.id}
                          onClick={() => handleSelectProducto(op.id)}
                          className="px-3 py-1.5 text-xs font-mono uppercase bg-emerald-500/20 border border-emerald-500 text-emerald-300 hover:bg-emerald-500/30 disabled:opacity-50 cursor-pointer"
                        >
                          {busyProductoId === op.id ? '...' : isSelected ? 'Actualizar' : 'Seleccionar'}
                        </button>
                      </div>
                    </div>
                  </div>
                );
              })}
            </div>
          )}

          <div className="flex items-center justify-between pt-2">
            <button
              type="button"
              disabled={stepIndex === 0}
              onClick={() => setStepIndex((i) => i - 1)}
              className="px-4 py-2 text-xs font-mono uppercase border border-zinc-700 text-zinc-300 disabled:opacity-40 cursor-pointer"
            >
              &lt; Anterior
            </button>
            {stepIndex < pasos.length - 1 ? (
              <button
                type="button"
                onClick={() => setStepIndex((i) => i + 1)}
                className="px-4 py-2 text-xs font-mono uppercase border border-zinc-700 text-zinc-300 hover:border-emerald-500 hover:text-emerald-300 cursor-pointer"
              >
                Siguiente &gt;
              </button>
            ) : (
              <Link
                to="/armador"
                className="px-4 py-2 text-xs font-mono uppercase bg-emerald-500/20 border border-emerald-500 text-emerald-300 hover:bg-emerald-500/30"
              >
                &gt; Finalizar armado
              </Link>
            )}
          </div>
        </section>

        {/* Columna derecha: Resumen de PC armada */}
        <aside className="lg:col-span-4 bg-zinc-900 border border-zinc-800 p-5 space-y-4">
          <div className="flex items-center justify-between border-b border-zinc-800 pb-3">
            <h2 className="font-mono font-bold text-zinc-100">TU PC ARMADA</h2>
            <span
              className={`px-2 py-0.5 text-[11px] font-mono uppercase border ${
                armado.validacion.esCompatible
                  ? 'border-emerald-500/50 bg-emerald-500/10 text-emerald-300'
                  : 'border-red-500/50 bg-red-500/10 text-red-300'
              }`}
            >
              {armado.validacion.esCompatible ? 'COMPATIBLE' : 'INCOMPATIBLE'}
            </span>
          </div>

          <div className="p-3 bg-zinc-950 border border-zinc-800 flex items-center justify-between font-mono text-xs">
            <span className="text-zinc-400">Consumo estimado</span>
            <span className="text-purple-400 font-bold">{armado.validacion.potenciaEstimadaWatts} W</span>
          </div>

          {armado.validacion.issues.length > 0 && (
            <ul className="space-y-2">
              {armado.validacion.issues.map((issue, idx) => (
                <li
                  key={idx}
                  className={`p-2.5 text-xs font-mono border ${
                    issue.tipo === 'error'
                      ? 'bg-red-500/10 border-red-500/50 text-red-300'
                      : 'bg-amber-500/10 border-amber-500/50 text-amber-300'
                  }`}
                >
                  [{issue.tipo === 'error' ? 'ERR' : 'WARN'}] {issue.mensaje}
                </li>
              ))}
            </ul>
          )}

          {armado.items.length === 0 ? (
            <p className="font-mono text-xs text-zinc-500 py-4 text-center">
              Aún no seleccionaste componentes.
            </p>
          ) : (
            <ul className="divide-y divide-zinc-800">
              {armado.items.map((item) => (
                <li key={item.productoId} className="py-2.5 flex items-start justify-between gap-2">
                  <div className="min-w-0">
                    <span className="block text-[10px] font-mono text-purple-400 uppercase">
                      {item.categoriaNombre}
                    </span>
                    <span className="block font-mono text-xs text-zinc-100 truncate">
                      {item.cantidad > 1 ? `${item.cantidad}x ` : ''}
                      {item.productoNombre}
                    </span>
                    <span className="font-mono text-xs text-emerald-400">
                      ${item.subtotal.toFixed(2)}
                    </span>
                  </div>
                  <button
                    type="button"
                    onClick={() => handleRemoveItem(item.productoId)}
                    className="text-[11px] font-mono text-zinc-500 hover:text-red-400 cursor-pointer shrink-0"
                  >
                    [x]
                  </button>
                </li>
              ))}
            </ul>
          )}

          <div className="border-t border-zinc-800 pt-3 flex items-baseline justify-between font-mono">
            <span className="text-sm text-zinc-300 uppercase">Total</span>
            <span className="text-2xl font-bold text-emerald-400">${armado.total.toFixed(2)}</span>
          </div>
        </aside>
      </div>
    </div>
  );
}
