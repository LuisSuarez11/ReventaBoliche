import { get, post, put, del } from './http';

// Un objeto por recurso de la API. Las pantallas nunca llaman a fetch directamente.

export const authApi = {
  login: (email, password) => post('/auth/login', { email, password }, { auth: false }),
  register: (dto) => post('/usuarios', dto, { auth: false }),
};

export const bolichesApi = {
  list: () => get('/boliches'),
  create: (dto) => post('/boliches', dto),
  update: (id, dto) => put(`/boliches/${id}`, dto),
  remove: (id) => del(`/boliches/${id}`),
};

export const eventosApi = {
  list: () => get('/eventos'),
  get: (id) => get(`/eventos/${id}`),
  publicaciones: (id) => get(`/eventos/${id}/publicaciones`),
  create: (dto) => post('/eventos', dto),
  update: (id, dto) => put(`/eventos/${id}`, dto),
  remove: (id) => del(`/eventos/${id}`),
};

export const entradasApi = {
  list: () => get('/entradas'),
  emitir: (eventoId) => post('/entradas', { eventoId }),
  anular: (id) => del(`/entradas/${id}`),
  validar: (codigo) => put(`/entradas/validar/${encodeURIComponent(codigo)}`),
};

export const publicacionesApi = {
  list: () => get('/publicaciones'),
  create: (entradaId, precioReventa) => post('/publicaciones', { entradaId, precioReventa }),
  updatePrecio: (id, precioReventa) => put(`/publicaciones/${id}`, { precioReventa }),
  cancel: (id) => del(`/publicaciones/${id}`),
  comprar: (id) => put(`/publicaciones/${id}/comprar`),
};

export const transferenciasApi = {
  list: () => get('/transferencias'),
};

export const usuariosApi = {
  list: () => get('/usuarios'),
};
