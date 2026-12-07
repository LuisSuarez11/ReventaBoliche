import { usuariosApi } from '../api/endpoints';
import { Badge, Status } from '../components/ui';
import { useLoad } from '../utils/useLoad';

export default function AdminUsuarios() {
  const { data, error, loading, reload } = useLoad(() => usuariosApi.list());
  return (
    <>
      <h1>Usuarios</h1>
      <Status loading={loading} error={error} onRetry={reload} empty={data?.length === 0} emptyText="No hay usuarios." />
      {data?.length > 0 && (
        <table>
          <thead><tr><th>Nombre</th><th>Correo</th><th>DNI</th><th>Nacimiento</th><th>Rol</th></tr></thead>
          <tbody>
            {data.map((u) => (
              <tr key={u.id}>
                <td>{u.nombre}</td><td>{u.email}</td><td>{u.dni}</td><td>{u.fechaNac}</td><td><Badge>{u.rol}</Badge></td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </>
  );
}
