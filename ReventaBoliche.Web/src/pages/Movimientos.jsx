import { transferenciasApi } from '../api/endpoints';
import { useAuth } from '../auth/AuthContext';
import { Status } from '../components/ui';
import { fechaHora, money } from '../utils/format';
import { useLoad } from '../utils/useLoad';

export default function Movimientos() {
  const { user } = useAuth();
  const { data, error, loading, reload } = useLoad(() => transferenciasApi.list());

  return (
    <>
      <h1>Compras y ventas</h1>
      <Status loading={loading} error={error} onRetry={reload} empty={data?.length === 0} emptyText="Todavía no tienes movimientos." />
      {data?.length > 0 && (
        <table>
          <thead>
            <tr><th>Fecha</th><th>Evento</th><th>Tipo</th><th>Contraparte</th><th>Precio</th><th>Código nuevo</th></tr>
          </thead>
          <tbody>
            {data.map((t) => {
              const compra = t.compradorId === user.id;
              return (
                <tr key={t.id}>
                  <td>{fechaHora(t.fecha)}</td>
                  <td>{t.evento}</td>
                  <td>{compra ? 'Compra' : 'Venta'}</td>
                  <td>{compra ? t.vendedor : t.comprador}</td>
                  <td>{money(t.precioFinal)}</td>
                  <td>{t.codigoNuevo ? <code>{t.codigoNuevo}</code> : <span className="muted">—</span>}</td>
                </tr>
              );
            })}
          </tbody>
        </table>
      )}
    </>
  );
}
