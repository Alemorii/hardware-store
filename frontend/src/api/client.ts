import type {
  Armado,
  Categoria,
  Marca,
  Producto,
  ProductoDetalle,
  ProductoInput,
  User,
  ValidacionArmado,
} from '../types';

const API_URL = (import.meta.env.VITE_API_URL || 'http://localhost:5177').replace(/\/$/, '');

async function request<T>(path: string, options: RequestInit = {}): Promise<T> {
  const res = await fetch(`${API_URL}${path}`, {
    ...options,
    credentials: 'include',
    headers: {
      'Content-Type': 'application/json',
      ...options.headers,
    },
  });

  if (!res.ok) {
    let message = `Error ${res.status}`;
    try {
      const data = await res.json();
      if (data?.detail) {
        message = data.detail;
      } else if (data?.title) {
        message = data.title;
      } else if (data?.errors) {
        message = Object.values<string[]>(data.errors).flat().join(' ');
      }
    } catch {
      // Sin cuerpo JSON
    }
    throw new Error(message);
  }

  if (res.status === 204) {
    return undefined as T;
  }

  return res.json() as Promise<T>;
}

export const api = {
  auth: {
    me: () => request<User>('/api/auth/me'),
    login: (email: string, password: string) =>
      request<User>('/api/auth/login', {
        method: 'POST',
        body: JSON.stringify({ email, password }),
      }),
    register: (email: string, password: string) =>
      request<User>('/api/auth/register', {
        method: 'POST',
        body: JSON.stringify({ email, password }),
      }),
    logout: () => request<void>('/api/auth/logout', { method: 'POST' }),
  },
  categorias: {
    getAll: () => request<Categoria[]>('/api/categorias'),
  },
  marcas: {
    getAll: () => request<Marca[]>('/api/marcas'),
  },
  productos: {
    getAll: (params?: { categoriaId?: number; marcaId?: number; busqueda?: string }) => {
      const qs = new URLSearchParams();
      if (params?.categoriaId) qs.set('categoriaId', String(params.categoriaId));
      if (params?.marcaId) qs.set('marcaId', String(params.marcaId));
      if (params?.busqueda?.trim()) qs.set('busqueda', params.busqueda.trim());
      const query = qs.toString();
      return request<Producto[]>(`/api/productos${query ? `?${query}` : ''}`);
    },
    getById: (id: number) => request<ProductoDetalle>(`/api/productos/${id}`),
    create: (data: ProductoInput) =>
      request<Producto>('/api/productos', { method: 'POST', body: JSON.stringify(data) }),
    update: (id: number, data: ProductoInput) =>
      request<Producto>(`/api/productos/${id}`, { method: 'PUT', body: JSON.stringify(data) }),
    delete: (id: number) => request<void>(`/api/productos/${id}`, { method: 'DELETE' }),
  },
  armados: {
    getAll: () => request<Armado[]>('/api/armados'),
    getById: (id: number) => request<Armado>(`/api/armados/${id}`),
    create: (nombre: string) =>
      request<Armado>('/api/armados', { method: 'POST', body: JSON.stringify({ nombre }) }),
    delete: (id: number) => request<void>(`/api/armados/${id}`, { method: 'DELETE' }),
    addOrUpdateItem: (armadoId: number, productoId: number, cantidad: number) =>
      request<Armado>(`/api/armados/${armadoId}/items`, {
        method: 'POST',
        body: JSON.stringify({ productoId, cantidad }),
      }),
    removeItem: (armadoId: number, productoId: number) =>
      request<Armado>(`/api/armados/${armadoId}/items/${productoId}`, { method: 'DELETE' }),
    getOpciones: (armadoId: number, categoriaId: number) =>
      request<ProductoDetalle[]>(`/api/armados/${armadoId}/opciones?categoriaId=${categoriaId}`),
    validar: (armadoId: number) => request<ValidacionArmado>(`/api/armados/${armadoId}/validacion`),
  },
};
