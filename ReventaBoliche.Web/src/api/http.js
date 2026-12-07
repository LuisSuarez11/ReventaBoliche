import { getToken, clearSession } from '../auth/session';

// Cliente HTTP único: adjunta el JWT a las solicitudes protegidas y traduce los errores
// (ProblemDetails, 401/403/404, caída de red) a un ApiError con mensaje legible.
let onUnauthorized = () => {};
export function setUnauthorizedHandler(fn) {
  onUnauthorized = fn;
}

export class ApiError extends Error {
  constructor(status, title, detail, errors) {
    super(detail || title || 'Error desconocido');
    this.status = status;
    this.title = title;
    this.detail = detail;
    this.errors = errors || null;
  }
}

const MENSAJES = {
  400: 'La solicitud no es válida. Revisa los datos enviados.',
  401: 'Necesitas iniciar sesión.',
  403: 'No tienes permiso para realizar esta acción.',
  404: 'No se encontró el recurso solicitado.',
  409: 'La operación entra en conflicto con el estado actual.',
  500: 'Ocurrió un error interno en el servidor. Intenta de nuevo más tarde.',
};

export async function request(method, path, body, { auth = true } = {}) {
  const headers = { Accept: 'application/json' };
  if (body !== undefined) headers['Content-Type'] = 'application/json';
  const token = auth ? getToken() : null;
  if (token) headers.Authorization = `Bearer ${token}`;

  let res;
  try {
    res = await fetch(`/api${path}`, {
      method,
      headers,
      body: body !== undefined ? JSON.stringify(body) : undefined,
    });
  } catch {
    throw new ApiError(0, 'Sin conexión', 'No se pudo conectar con el servidor. Verifica que la API esté en ejecución.');
  }

  if (res.status === 204) return null;

  let data = null;
  const text = await res.text();
  if (text) {
    try {
      data = JSON.parse(text);
    } catch {
      data = null;
    }
  }

  if (res.ok) return data;

  if (res.status === 401 && token) {
    // El token venció o ya no es válido: se limpia la sesión y se vuelve al login.
    clearSession();
    onUnauthorized();
    throw new ApiError(401, 'Sesión expirada', 'Tu sesión expiró. Inicia sesión de nuevo.');
  }

  throw new ApiError(res.status, data?.title, data?.detail || MENSAJES[res.status] || `Error ${res.status}.`, data?.errors);
}

export const get = (path) => request('GET', path);
export const post = (path, body, opts) => request('POST', path, body ?? {}, opts);
export const put = (path, body) => request('PUT', path, body);
export const del = (path) => request('DELETE', path);
