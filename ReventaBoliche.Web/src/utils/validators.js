// Reglas de validación de formularios. Cada regla devuelve un mensaje o '' si es válida.
export const required = (v, nombre = 'Este campo') =>
  v === undefined || v === null || String(v).trim() === '' ? `Ingresa ${nombre.toLowerCase()}.` : '';

export const email = (v) =>
  /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(String(v).trim()) ? '' : 'Ingresa un correo válido (ej. nombre@correo.com).';

export const minLength = (v, n, nombre = 'Este campo') =>
  String(v).length >= n ? '' : `${nombre} debe tener al menos ${n} caracteres.`;

export const positiveNumber = (v, nombre = 'El valor') => {
  const n = Number(v);
  return Number.isFinite(n) && n > 0 ? '' : `${nombre} debe ser un número mayor que 0.`;
};

export const positiveInt = (v, nombre = 'El valor') => {
  const n = Number(v);
  return Number.isInteger(n) && n > 0 ? '' : `${nombre} debe ser un entero mayor que 0.`;
};

export const adult = (fecha) => {
  if (!fecha) return 'La fecha de nacimiento es obligatoria.';
  const nac = new Date(fecha + 'T00:00:00');
  const limite = new Date();
  limite.setFullYear(limite.getFullYear() - 18);
  return nac <= limite ? '' : 'Debes ser mayor de 18 años.';
};

/** Primer mensaje de error de un conjunto de reglas: first(required(v), email(v)) */
export const first = (...msgs) => msgs.find((m) => m) || '';

export const hasErrors = (errs) => Object.values(errs).some(Boolean);

/** Convierte los errores de ValidationProblemDetails de la API a { campoEnMinusculas: mensaje }. */
export function apiFieldErrors(err) {
  const out = {};
  if (err?.errors) {
    for (const [k, v] of Object.entries(err.errors)) out[k.toLowerCase()] = Array.isArray(v) ? v[0] : String(v);
  }
  return out;
}
