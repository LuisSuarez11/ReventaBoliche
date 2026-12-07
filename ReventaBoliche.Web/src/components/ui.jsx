/** Campo de formulario con etiqueta y mensaje de error junto al campo. */
export function Field({ label, name, error, children, hint }) {
  return (
    <div className={`field${error ? ' has-error' : ''}`}>
      <label htmlFor={name}>{label}</label>
      {children}
      {hint && !error && <small className="hint">{hint}</small>}
      {error && (
        <small className="error" role="alert">
          {error}
        </small>
      )}
    </div>
  );
}

export function Input({ label, name, error, hint, ...props }) {
  return (
    <Field label={label} name={name} error={error} hint={hint}>
      <input id={name} name={name} aria-invalid={!!error} {...props} />
    </Field>
  );
}

export function Alert({ type = 'error', children, onClose }) {
  if (!children) return null;
  return (
    <div className={`alert ${type}`} role={type === 'error' ? 'alert' : 'status'}>
      <span>{children}</span>
      {onClose && (
        <button type="button" className="link" onClick={onClose} aria-label="Cerrar mensaje">
          ×
        </button>
      )}
    </div>
  );
}

/** Estado de carga / error / vacío de una consulta a la API. */
export function Status({ loading, error, onRetry, empty, emptyText = 'No hay datos para mostrar.' }) {
  if (loading) return <p className="muted">Cargando…</p>;
  if (error)
    return (
      <Alert>
        {error.message}{' '}
        {onRetry && (
          <button type="button" className="link" onClick={onRetry}>
            Reintentar
          </button>
        )}
      </Alert>
    );
  if (empty) return <p className="muted">{emptyText}</p>;
  return null;
}

export function Badge({ children }) {
  return <span className={`badge b-${String(children).toLowerCase()}`}>{children}</span>;
}
