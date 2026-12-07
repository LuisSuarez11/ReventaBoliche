import { useState } from 'react';
import { entradasApi, eventosApi, publicacionesApi } from '../api/endpoints';
import { Alert, Badge, Input, Status } from '../components/ui';
import { fechaHora, money } from '../utils/format';
import { apiFieldErrors, first, positiveNumber, required } from '../utils/validators';
import { useLoad } from '../utils/useLoad';

export default function MisEntradas() {
  const entradas = useLoad(() => entradasApi.list());
  const eventos = useLoad(() => eventosApi.list());
  const [eventoId, setEventoId] = useState('');
  const [emitErr, setEmitErr] = useState('');
  const [msg, setMsg] = useState(null);
  const [publicando, setPublicando] = useState(null); // entrada en proceso de publicación
  const [precio, setPrecio] = useState('');
  const [precioErr, setPrecioErr] = useState('');

  const programados = eventos.data?.filter((e) => e.estado === 'Programado') ?? [];
  const eventoDe = (id) => eventos.data?.find((e) => e.id === id);

  const emitir = async (e) => {
    e.preventDefault();
    const err = eventoId ? '' : 'Selecciona un evento.';
    setEmitErr(err);
    if (err) return;
    try {
      await entradasApi.emitir(Number(eventoId));
      setMsg({ type: 'success', text: 'Entrada registrada.' });
      setEventoId('');
      entradas.reload();
    } catch (er) {
      setMsg({ type: 'error', text: er.message });
    }
  };

  const abrirPublicar = (ent) => {
    setPublicando(ent.id);
    setPrecio('');
    setPrecioErr('');
  };

  const publicar = async (ent) => {
    const ev = eventoDe(ent.eventoId);
    const max = ev ? ev.precioOriginal * 1.2 : null;
    const err = first(
      required(precio, 'El precio'),
      positiveNumber(precio, 'El precio'),
      max && Number(precio) > max ? `El precio no puede superar ${money(max)} (120 % del original).` : ''
    );
    setPrecioErr(err);
    if (err) return;
    try {
      await publicacionesApi.create(ent.id, Number(precio));
      setMsg({ type: 'success', text: 'Entrada publicada en reventa.' });
      setPublicando(null);
      entradas.reload();
    } catch (er) {
      setPrecioErr(apiFieldErrors(er).precioreventa || er.message);
    }
  };

  const anular = async (ent) => {
    if (!window.confirm('¿Anular esta entrada? Esta acción no se puede deshacer.')) return;
    try {
      await entradasApi.anular(ent.id);
      setMsg({ type: 'success', text: 'Entrada anulada.' });
      entradas.reload();
    } catch (er) {
      setMsg({ type: 'error', text: er.message });
    }
  };

  return (
    <>
      <h1>Mis entradas</h1>
      <Alert type={msg?.type} onClose={() => setMsg(null)}>{msg?.text}</Alert>

      <form className="card inline-form" onSubmit={emitir} noValidate>
        <h3>Registrar una entrada</h3>
        <div className="row">
          <div className={`field grow${emitErr ? ' has-error' : ''}`}>
            <label htmlFor="evento">Evento</label>
            <select id="evento" value={eventoId} onChange={(e) => setEventoId(e.target.value)} aria-invalid={!!emitErr}>
              <option value="">Selecciona un evento…</option>
              {programados.map((e) => (
                <option key={e.id} value={e.id}>{e.nombre} — {fechaHora(e.fecha)}</option>
              ))}
            </select>
            {emitErr && <small className="error" role="alert">{emitErr}</small>}
          </div>
          <button type="submit">Registrar</button>
        </div>
      </form>

      <Status loading={entradas.loading} error={entradas.error} onRetry={entradas.reload} empty={entradas.data?.length === 0} emptyText="Todavía no tienes entradas." />
      {entradas.data?.length > 0 && (
        <table>
          <thead>
            <tr><th>Evento</th><th>Código</th><th>Estado</th><th></th></tr>
          </thead>
          <tbody>
            {entradas.data.map((ent) => (
              <tr key={ent.id}>
                <td>{ent.evento}</td>
                <td><code>{ent.codigo}</code></td>
                <td><Badge>{ent.estado}</Badge></td>
                <td className="right">
                  {ent.estado === 'Valida' && publicando !== ent.id && (
                    <>
                      <button type="button" onClick={() => abrirPublicar(ent)}>Publicar</button>{' '}
                      <button type="button" className="danger" onClick={() => anular(ent)}>Anular</button>
                    </>
                  )}
                  {ent.estado === 'EnVenta' && (
                    <button type="button" className="danger" onClick={() => anular(ent)}>Anular</button>
                  )}
                  {publicando === ent.id && (
                    <div className="row end">
                      <Input label="Precio de reventa (Bs)" name={`precio-${ent.id}`} inputMode="decimal" value={precio} onChange={(e) => setPrecio(e.target.value)} error={precioErr} />
                      <button type="button" onClick={() => publicar(ent)}>Confirmar</button>
                      <button type="button" className="secondary" onClick={() => setPublicando(null)}>Cancelar</button>
                    </div>
                  )}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </>
  );
}
