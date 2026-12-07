import { useState } from 'react';
import { bolichesApi } from '../api/endpoints';
import { Alert, Input, Status } from '../components/ui';
import { apiFieldErrors, hasErrors, positiveInt, required } from '../utils/validators';
import { useLoad } from '../utils/useLoad';

const VACIO = { nombre: '', direccion: '', capacidad: '' };

export default function AdminBoliches() {
  const { data, error, loading, reload } = useLoad(() => bolichesApi.list());
  const [form, setForm] = useState(VACIO);
  const [editId, setEditId] = useState(null);
  const [errors, setErrors] = useState({});
  const [msg, setMsg] = useState(null);

  const set = (e) => setForm((f) => ({ ...f, [e.target.name]: e.target.value }));
  const limpiar = () => { setForm(VACIO); setEditId(null); setErrors({}); };

  const guardar = async (e) => {
    e.preventDefault();
    const errs = {
      nombre: required(form.nombre, 'El nombre'),
      direccion: required(form.direccion, 'La dirección'),
      capacidad: positiveInt(form.capacidad, 'La capacidad'),
    };
    setErrors(errs);
    if (hasErrors(errs)) return;
    const dto = { nombre: form.nombre.trim(), direccion: form.direccion.trim(), capacidad: Number(form.capacidad) };
    try {
      if (editId) await bolichesApi.update(editId, dto);
      else await bolichesApi.create(dto);
      setMsg({ type: 'success', text: editId ? 'Boliche actualizado.' : 'Boliche creado.' });
      limpiar();
      reload();
    } catch (er) {
      setErrors(apiFieldErrors(er));
      setMsg({ type: 'error', text: er.message });
    }
  };

  const editar = (b) => {
    setEditId(b.id);
    setForm({ nombre: b.nombre, direccion: b.direccion, capacidad: String(b.capacidad) });
    setErrors({});
  };

  const eliminar = async (b) => {
    if (!window.confirm(`¿Eliminar "${b.nombre}"?`)) return;
    try {
      await bolichesApi.remove(b.id);
      setMsg({ type: 'success', text: 'Boliche eliminado.' });
      reload();
    } catch (er) {
      setMsg({ type: 'error', text: er.message });
    }
  };

  return (
    <>
      <h1>Boliches</h1>
      <Alert type={msg?.type} onClose={() => setMsg(null)}>{msg?.text}</Alert>
      <form className="card" onSubmit={guardar} noValidate>
        <h3>{editId ? 'Editar boliche' : 'Nuevo boliche'}</h3>
        <div className="form-grid">
          <Input label="Nombre" name="nombre" value={form.nombre} onChange={set} error={errors.nombre} />
          <Input label="Dirección" name="direccion" value={form.direccion} onChange={set} error={errors.direccion} />
          <Input label="Capacidad" name="capacidad" inputMode="numeric" value={form.capacidad} onChange={set} error={errors.capacidad} />
        </div>
        <div className="row">
          <button type="submit">{editId ? 'Guardar cambios' : 'Crear boliche'}</button>
          {editId && <button type="button" className="secondary" onClick={limpiar}>Cancelar</button>}
        </div>
      </form>

      <Status loading={loading} error={error} onRetry={reload} empty={data?.length === 0} emptyText="No hay boliches." />
      {data?.length > 0 && (
        <table>
          <thead><tr><th>Nombre</th><th>Dirección</th><th>Capacidad</th><th></th></tr></thead>
          <tbody>
            {data.map((b) => (
              <tr key={b.id}>
                <td>{b.nombre}</td>
                <td>{b.direccion}</td>
                <td>{b.capacidad}</td>
                <td className="right">
                  <button type="button" onClick={() => editar(b)}>Editar</button>{' '}
                  <button type="button" className="danger" onClick={() => eliminar(b)}>Eliminar</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </>
  );
}
