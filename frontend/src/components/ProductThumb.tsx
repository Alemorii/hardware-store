const CATEGORY_TAGS: Record<string, string> = {
  Procesadores: 'CPU',
  'Placas de Video': 'GPU',
  'Memorias RAM': 'RAM',
  Almacenamiento: 'SSD',
  Motherboards: 'MOBO',
  Fuentes: 'PSU',
  Gabinetes: 'CASE',
  Periféricos: 'PERI',
};

export function ProductThumb({
  imagenUrl,
  nombre,
  categoriaNombre,
  className = 'w-14 h-14',
}: {
  imagenUrl: string | null;
  nombre: string;
  categoriaNombre: string;
  className?: string;
}) {
  if (imagenUrl) {
    return (
      <img
        src={imagenUrl}
        alt={nombre}
        className={`${className} shrink-0 object-contain bg-zinc-950 border border-zinc-800 p-1`}
      />
    );
  }

  const tag = CATEGORY_TAGS[categoriaNombre] ?? 'HW';
  return (
    <div
      className={`${className} shrink-0 bg-zinc-950 border border-zinc-800 flex items-center justify-center font-mono text-xs font-bold text-emerald-400`}
    >
      [{tag}]
    </div>
  );
}
