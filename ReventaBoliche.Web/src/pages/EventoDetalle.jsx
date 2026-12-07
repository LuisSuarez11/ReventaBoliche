import { useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { eventosApi, publicacionesApi } from '../api/endpoints';
import { useAuth } from '../auth/AuthContext';
import { Alert, Badge, Status } from '../components/ui';
import { fechaHora, money } from '../utils/format';
import { useLoad } from '../utils/useLoad';

export default function EventoDetalle() {
  const { id } = useParams();
  const { user, isAdmin } = useAuth();
  const evento = useLoad(() => eventosApi.get(id), [id]);
  const pubs = useLoad(() => eventosApi.publicaciones(id), [id]);
  const [msg, setMsg] = useState(null);
  const [busyId, setBusyId] = useState(null);

  const comprar = async (p) => {
    if (!window.confirm(`¿Comprar la entrada por ${money(p.precioReventa)}?`)) return;
    setBusyId(p.id);
    setMsg(null);
    try {
      await publicacionesApi.comprar(p.id);
      setMsg({ type: 'success', text: 'Compra realizada. El código de tu entrada está en "Mis entradas".' });
      pubs.reload();
      evento.reload();
    } catch (e) {
      setMsg({ type: 'error', text: e.message });
    } finally {
      setBusyId(null);
    }
  };

  const activas = pubs.data?.filter((p) => p.estado === 'Activa') ?? [];

  return (
    <>
      <p><Link to="/eventos">← Volver a eventos</Link></p>
      <Status loading={evento.loading} error={evento.error} onRetry={evento.reload} />
      {evento.data && (
        <>
          <h1>{evento.data.nombre}</h1>
          <p className="muted">
            {evento.data.boliche} · {fechaHora(evento.data.fecha)} · Precio original {money(evento.data.precioOriginal)}{' '}
            <Badge>{evento.data.estado}</Badge>
          </p>
        </>
      )}
      <Alert type={msg?.type} onClose={() => setMsg(null)}>{msg?.text}</Alert>

      <h2>Entradas en reventa</h2>
      <Status loading={pubs.loading} error={pubs.error} onRetry={pubs.reload} empty={!pubs.error && activas.length === 0} emptyText="No hay entradas en venta para este evento." />
      {activas.length > 0 && (
        <table>
          <thead>
            <tr><th>Vendedor</th><th>Precio</th><th>Publicada</th><th></th></tr>
          </thead>
          <tbody>
            {activas.map((p) => (
              <tr key={p.id}>
                <td>{p.vendedor}</td>
                <td><strong>{money(p.precioReventa)}</strong></td>
                <td>{fechaHora(p.fechaAlta)}</td>
                <td className="right">
                  {isAdmin ? <span className="muted">—</span> : p.vendedorId === user.id ? (
                    <span className="muted">Tu publicación</span>
                  ) : (
                    <button type="button" disabled={busyId === p.id} onClick={() => comprar(p)}>
                      {busyId === p.id ? 'Comprando…' : 'Comprar'}
                    </button>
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
