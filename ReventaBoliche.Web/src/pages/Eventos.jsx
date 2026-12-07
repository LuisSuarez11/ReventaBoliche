import { Link } from 'react-router-dom';
import { eventosApi } from '../api/endpoints';
import { Badge, Status } from '../components/ui';
import { fechaHora, money } from '../utils/format';
import { useLoad } from '../utils/useLoad';

export default function Eventos() {
  const { data, error, loading, reload } = useLoad(() => eventosApi.list());

  return (
    <>
      <h1>Eventos</h1>
      <Status loading={loading} error={error} onRetry={reload} empty={data?.length === 0} emptyText="Aún no hay eventos." />
      <div className="grid">
        {data?.map((e) => (
          <article className="card" key={e.id}>
            <div className="row between">
              <h3>{e.nombre}</h3>
              <Badge>{e.estado}</Badge>
            </div>
            <p className="muted">{e.boliche} · {fechaHora(e.fecha)}</p>
            <p>Precio original: <strong>{money(e.precioOriginal)}</strong></p>
            <p>
              Publicaciones activas: <strong>{e.publicacionesActivas}</strong>
              {e.precioMinimoReventa != null && <> · desde <strong>{money(e.precioMinimoReventa)}</strong></>}
            </p>
            <Link className="button" to={`/eventos/${e.id}`}>Ver ofertas</Link>
          </article>
        ))}
      </div>
    </>
  );
}
