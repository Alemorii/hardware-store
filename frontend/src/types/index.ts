export interface User {
  id: string;
  email: string;
  userName: string;
}

export interface Categoria {
  id: number;
  nombre: string;
  ordenPaso: number | null;
  maxCantidad: number;
}

export interface Marca {
  id: number;
  nombre: string;
}

export interface Producto {
  id: number;
  nombre: string;
  modelo: string | null;
  imagenUrl: string | null;
  precio: number;
  cantidad: number;
  categoriaId: number;
  categoriaNombre: string;
  marcaId: number;
  marcaNombre: string;
}

export interface ProductoDetalle extends Producto {
  specs: Record<string, string | number | boolean | null> | null;
}

export interface ProductoInput {
  nombre: string;
  modelo?: string;
  imagenUrl?: string;
  precio: number;
  cantidad: number;
  categoriaId: number;
  marcaId: number;
}

export interface CompatibilidadIssue {
  tipo: 'error' | 'warning';
  categoriaAfectada: string;
  mensaje: string;
}

export interface ValidacionArmado {
  esCompatible: boolean;
  potenciaEstimadaWatts: number;
  issues: CompatibilidadIssue[];
}

export interface ArmadoItem {
  productoId: number;
  productoNombre: string;
  modelo: string | null;
  imagenUrl: string | null;
  precio: number;
  cantidad: number;
  subtotal: number;
  categoriaId: number;
  categoriaNombre: string;
  ordenPaso: number | null;
  marcaNombre: string;
}

export interface Armado {
  id: number;
  nombre: string;
  userId: string | null;
  fechaCreacion: string;
  total: number;
  items: ArmadoItem[];
  validacion: ValidacionArmado;
}
