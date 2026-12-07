export const money = (n) => (n == null ? '—' : `Bs ${Number(n).toFixed(2)}`);

// La API devuelve fechas UTC sin sufijo "Z"; se interpretan como UTC y se muestran en hora local.
const toDate = (s) => new Date(/Z|[+-]\d\d:\d\d$/.test(s) ? s : `${s}Z`);

export const fechaHora = (s) =>
  toDate(s).toLocaleString('es-BO', { dateStyle: 'medium', timeStyle: 'short' });

/** Valor para <input type="datetime-local"> en hora local. */
export const toInputLocal = (s) => {
  const d = toDate(s);
  const pad = (n) => String(n).padStart(2, '0');
  return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}T${pad(d.getHours())}:${pad(d.getMinutes())}`;
};

export const fromInputLocal = (v) => new Date(v).toISOString();
