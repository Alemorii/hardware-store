import { useEffect, useState, type FormEvent } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { api } from '../api/client';
import type { Categoria, Marca } from '../types';

export function ProductoFormPage() {
  const { id } = useParams();
  const isEditing = Boolean(id);
  const navigate = useNavigate();

  const [categorias, setCategorias] = useState<Categoria[]>([]);
  const [marcas, setMarcas] = useState<Marca[]>([]);

  const [nombre, setNombre] = useState('');
  const [modelo, setModelo] = useState('');
  const [imagenUrl, setImagenUrl] = useState('');
  const [precio, setPrecio] = useState('');
  const [cantidad, setCantidad] = useState('10');
  const [categoriaId, setCategoriaId] = useState('');
  const [marcaId, setMarcaId] = useState('');

  const [loading, setLoading] = useState(true);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const load = async () => {
      try {
        const [cats, mks] = await Promise.all([api.categorias.getAll(), api.marcas.getAll()]);
        setCategorias(cats);
        setMarcas(mks);

        if (isEditing && id) {
          const prod = await api.productos.getById(Number(id));
          setNombre(prod.nombre);
          setModelo(prod.modelo ?? '');
          setImagenUrl(prod.imagenUrl ?? '');
          setPrecio(String(prod.precio));
          setCantidad(String(prod.cantidad));
          setCategoriaId(String(prod.categoriaId));
          setMarcaId(String(prod.marcaId));
        } else {
          if (cats.length > 0) setCategoriaId(String(cats[cats.length - 1].id));
          if (mks.length > 0) setMarcaId(String(mks[0].id));
        }
      } catch (err) {
        setError(err instanceof Error ? err.message : 'Error al cargar datos del formulario.');
      } finally {
        setLoading(false);
      }
    };
    load();
  }, [id, isEditing]);

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setError(null);

    const parsedPrecio = Number(precio);
    if (!nombre.trim() || nombre.trim().length < 2) {
      setError('El nombre debe tener al menos 2 caracteres.');
      return;
    }
    if (!parsedPrecio || parsedPrecio <= 0) {
      setError('El precio debe ser mayor a 0.');
      return;
    }

    const payload = {
      nombre: nombre.trim(),
      modelo: modelo.trim() || undefined,
      imagenUrl: imagenUrl.trim() || undefined,
      precio: parsedPrecio,
      cantidad: Number(cantidad) || 0,
      categoriaId: Number(categoriaId),
      marcaId: Number(marcaId),
    };

    setSubmitting(true);
    try {
      if (isEditing && id) {
        const updated = await api.productos.update(Number(id), payload);
        navigate(`/productos/${updated.id}`);
      } else {
        const created = await api.productos.create(payload);
        navigate(`/productos/${created.id}`);
      }
    } catch (err) {
      setError(err instanceof Error ? err.message : 'No se pudo guardar el producto.');
    } finally {
      setSubmitting(false);
    }
  };

  if (loading) {
    return <div className="py-12 text-center font-mono text-sm text-emerald-400">[CARGANDO_FORMULARIO...]</div>;
  }

  return (
    <div className="max-w-xl mx-auto space-y-4">
      <Link to="/productos" className="inline-block font-mono text-xs text-zinc-400 hover:text-emerald-400">
        &lt; Volver al catálogo
      </Link>

      <div className="bg-zinc-900 border border-zinc-800 p-6">
        <div className="mb-5 border-b border-zinc-800 pb-3">
          <span className="text-xs font-mono text-purple-400 uppercase">
            // {isEditing ? 'EDIT_PRODUCT' : 'NEW_PRODUCT'}
          </span>
          <h1 className="text-xl font-mono font-bold text-zinc-100 mt-1">
            {isEditing ? 'Editar producto' : 'Nuevo producto'}
          </h1>
        </div>

        {error && (
          <div role="alert" className="mb-4 p-3 bg-red-500/10 border border-red-500/50 text-red-300 text-xs font-mono">
            [ERR] {error}
          </div>
        )}

        <form onSubmit={handleSubmit} className="space-y-4">
          <div>
            <label htmlFor="prod-nombre" className="block text-xs font-mono text-zinc-400 uppercase mb-1">
              Nombre *
            </label>
            <input
              id="prod-nombre"
              type="text"
              required
              minLength={2}
              maxLength={150}
              value={nombre}
              onChange={(e) => setNombre(e.target.value)}
              className="w-full px-3 py-2 bg-zinc-950 border border-zinc-700 text-sm text-zinc-100 focus:outline-none focus:border-emerald-500"
            />
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <div>
              <label htmlFor="prod-cat" className="block text-xs font-mono text-zinc-400 uppercase mb-1">
                Categoría *
              </label>
              <select
                id="prod-cat"
                required
                value={categoriaId}
                onChange={(e) => setCategoriaId(e.target.value)}
                className="w-full px-3 py-2 bg-zinc-950 border border-zinc-700 text-sm text-zinc-100 focus:outline-none focus:border-emerald-500"
              >
                {categorias.map((c) => (
                  <option key={c.id} value={c.id}>
                    {c.nombre}
                  </option>
                ))}
              </select>
            </div>

            <div>
              <label htmlFor="prod-marca" className="block text-xs font-mono text-zinc-400 uppercase mb-1">
                Marca *
              </label>
              <select
                id="prod-marca"
                required
                value={marcaId}
                onChange={(e) => setMarcaId(e.target.value)}
                className="w-full px-3 py-2 bg-zinc-950 border border-zinc-700 text-sm text-zinc-100 focus:outline-none focus:border-emerald-500"
              >
                {marcas.map((m) => (
                  <option key={m.id} value={m.id}>
                    {m.nombre}
                  </option>
                ))}
              </select>
            </div>
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <div>
              <label htmlFor="prod-precio" className="block text-xs font-mono text-zinc-400 uppercase mb-1">
                Precio (USD) *
              </label>
              <input
                id="prod-precio"
                type="number"
                step="0.01"
                min="0.01"
                required
                value={precio}
                onChange={(e) => setPrecio(e.target.value)}
                className="w-full px-3 py-2 bg-zinc-950 border border-zinc-700 text-sm text-zinc-100 focus:outline-none focus:border-emerald-500"
              />
            </div>

            <div>
              <label htmlFor="prod-cant" className="block text-xs font-mono text-zinc-400 uppercase mb-1">
                Stock
              </label>
              <input
                id="prod-cant"
                type="number"
                min="0"
                required
                value={cantidad}
                onChange={(e) => setCantidad(e.target.value)}
                className="w-full px-3 py-2 bg-zinc-950 border border-zinc-700 text-sm text-zinc-100 focus:outline-none focus:border-emerald-500"
              />
            </div>
          </div>

          <div>
            <label htmlFor="prod-modelo" className="block text-xs font-mono text-zinc-400 uppercase mb-1">
              Modelo
            </label>
            <input
              id="prod-modelo"
              type="text"
              maxLength={100}
              value={modelo}
              onChange={(e) => setModelo(e.target.value)}
              className="w-full px-3 py-2 bg-zinc-950 border border-zinc-700 text-sm text-zinc-100 focus:outline-none focus:border-emerald-500"
            />
          </div>

          <div>
            <label htmlFor="prod-img" className="block text-xs font-mono text-zinc-400 uppercase mb-1">
              URL de imagen
            </label>
            <input
              id="prod-img"
              type="url"
              maxLength={500}
              value={imagenUrl}
              onChange={(e) => setImagenUrl(e.target.value)}
              placeholder="https://..."
              className="w-full px-3 py-2 bg-zinc-950 border border-zinc-700 text-sm text-zinc-100 focus:outline-none focus:border-emerald-500"
            />
          </div>

          <button
            type="submit"
            disabled={submitting}
            className="w-full py-2.5 px-4 font-mono text-sm uppercase bg-emerald-500/20 border border-emerald-500 text-emerald-300 hover:bg-emerald-500/30 disabled:opacity-50 disabled:cursor-not-allowed cursor-pointer"
          >
            {submitting ? '[GUARDANDO...]' : isEditing ? '> Guardar cambios' : '> Crear producto'}
          </button>
        </form>
      </div>
    </div>
  );
}
