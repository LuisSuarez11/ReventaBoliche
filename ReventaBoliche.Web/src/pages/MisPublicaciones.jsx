import { useState } from 'react';
import { publicacionesApi } from '../api/endpoints';
import { useAuth } from '../auth/AuthContext';
import { Alert, Badge, Input, Status } from '../components/ui';
import { fechaHora, money } from '../utils/format';
import { apiFieldErrors, first, positiveNumber, required } from '../utils/validators';
import { useLoad } from '../utils/useLoad';

export default function MisPublicaciones() {
  const { user } = useAuth();
  const { data, error, loading, reload } = useLoad(async () =>
    (await publicacionesApi.list()).filter((p) => p.vendedorId === user.id)
  );
  const [editId, setEditId] = useState(null);
  const [precio, setPrecio] = useState('');
  const [precioErr, setPrecioErr] = useState('');
  const [msg, setMsg] = useState(null);

  const editar = (p) => {
    setEditId(p.id);
    setPrecio(String(p.precioReventa));
    setPrecioErr('');
  };

  const guardar = async (p) => {
    const max = p.precioOriginal * 1.2;
    const err = first(
      required(precio, 'El precio'),
      positiveNumber(precio, 'El precio'),
      Number(precio) > max ? `El precio no puede superar ${money(max)} (120 % del original).` : ''
    );
    setPrecioErr(err);
    if (err) return;
    try {
      await publicacionesApi.updatePrecio(p.id, Number(precio));
      setMsg({ type: 'success', text: 'Precio actualizado.' });
      setEditId(null);
      reload();
    } catch (e) {
      setPrecioErr(apiFieldErrors(e).precioreventa || e.message);
    }
  };

  const cancelar = async (p) => {
    if (!window.confirm('¿Cancelar esta publicación? La entrada volverá a estar disponible para ti.')) return;
    try {
      await publicacionesApi.cancel(p.id);
      setMsg({ type: 'success', text: 'Publicación cancelada.' });
      reload();
    } catch (e) {
      setMsg({ type: 'error', text: e.message });
    }
  };

  return (
    <>
      <h1>Mis publicaciones</h1>
      <p className="muted">Para publicar una entrada nueva ve a <strong>Mis entradas</strong>.</p>
      <Alert type={msg?.type} onClose={() => setMsg(null)}>{msg?.text}</Alert>
      <Status loading={loading} error={error} onRetry={reload} empty={data?.length === 0} emptyText="No tienes publicaciones." />
      {data?.length > 0 && (
        <table>
          <thead>
            <tr><th>Evento</th><th>Original</th><th>Precio de reventa</th><th>Estado</th><th>Publicada</th><th></th></tr>
          </thead>
          <tbody>
            {data.map((p) => (
              <tr key={p.id}>
                <td>{p.evento}</td>
                <td>{money(p.precioOriginal)}</td>
                <td>
                  {editId === p.id ? (
                    <Input label="Nuevo precio (Bs)" name={`p-${p.id}`} inputMode="decimal" value={precio} onChange={(e) => setPrecio(e.target.value)} error={precioErr} />
                  ) : (
                    <strong>{money(p.precioReventa)}</strong>
                  )}
                </td>
                <td><Badge>{p.estado}</Badge></td>
                <td>{fechaHora(p.fechaAlta)}</td>
                <td className="right">
                  {p.estado === 'Activa' && editId !== p.id && (
                    <>
                      <button type="button" onClick={() => editar(p)}>Editar precio</button>{' '}
                      <button type="button" className="danger" onClick={() => cancelar(p)}>Cancelar</button>
                    </>
                  )}
                  {editId === p.id && (
                    <>
                      <button type="button" onClick={() => guardar(p)}>Guardar</button>{' '}
                      <button type="button" className="secondary" onClick={() => setEditId(null)}>Descartar</button>
                    </>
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
