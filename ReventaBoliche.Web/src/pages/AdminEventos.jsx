import { useState } from 'react';
import { bolichesApi, eventosApi } from '../api/endpoints';
import { Alert, Badge, Field, Input, Status } from '../components/ui';
import { fechaHora, fromInputLocal, money, toInputLocal } from '../utils/format';
import { apiFieldErrors, hasErrors, positiveNumber, required } from '../utils/validators';
import { useLoad } from '../utils/useLoad';

const VACIO = { bolicheId: '', nombre: '', fecha: '', precioOriginal: '' };

export default function AdminEventos() {
  const eventos = useLoad(() => eventosApi.list());
  const boliches = useLoad(() => bolichesApi.list());
  const [form, setForm] = useState(VACIO);
  const [editId, setEditId] = useState(null);
  const [errors, setErrors] = useState({});
  const [msg, setMsg] = useState(null);

  const set = (e) => setForm((f) => ({ ...f, [e.target.name]: e.target.value }));
  const limpiar = () => { setForm(VACIO); setEditId(null); setErrors({}); };

  const guardar = async (e) => {
    e.preventDefault();
    const errs = {
      bolicheId: form.bolicheId ? '' : 'Selecciona un boliche.',
      nombre: required(form.nombre, 'El nombre'),
      fecha: required(form.fecha, 'La fecha y hora'),
      precioOriginal: positiveNumber(form.precioOriginal, 'El precio original'),
    };
    setErrors(errs);
    if (hasErrors(errs)) return;
    const dto = {
      bolicheId: Number(form.bolicheId),
      nombre: form.nombre.trim(),
      fecha: fromInputLocal(form.fecha),
      precioOriginal: Number(form.precioOriginal),
    };
    try {
      if (editId) await eventosApi.update(editId, dto);
      else await eventosApi.create(dto);
      setMsg({ type: 'success', text: editId ? 'Evento actualizado.' : 'Evento creado.' });
      limpiar();
      eventos.reload();
    } catch (er) {
      setErrors(apiFieldErrors(er));
      setMsg({ type: 'error', text: er.message });
    }
  };

  const editar = (ev) => {
    setEditId(ev.id);
    setForm({ bolicheId: String(ev.bolicheId), nombre: ev.nombre, fecha: toInputLocal(ev.fecha), precioOriginal: String(ev.precioOriginal) });
    setErrors({});
  };

  const eliminar = async (ev) => {
    if (!window.confirm(`¿Eliminar el evento "${ev.nombre}"?`)) return;
    try {
      await eventosApi.remove(ev.id);
      setMsg({ type: 'success', text: 'Evento eliminado.' });
      eventos.reload();
    } catch (er) {
      setMsg({ type: 'error', text: er.message });
    }
  };

  return (
    <>
      <h1>Gestión de eventos</h1>
      <Alert type={msg?.type} onClose={() => setMsg(null)}>{msg?.text}</Alert>
      <form className="card" onSubmit={guardar} noValidate>
        <h3>{editId ? 'Editar evento' : 'Nuevo evento'}</h3>
        <div className="form-grid">
          <Field label="Boliche" name="bolicheId" error={errors.bolicheid || errors.bolicheId}>
            <select id="bolicheId" name="bolicheId" value={form.bolicheId} onChange={set}>
              <option value="">Selecciona…</option>
              {boliches.data?.map((b) => <option key={b.id} value={b.id}>{b.nombre}</option>)}
            </select>
          </Field>
          <Input label="Nombre" name="nombre" value={form.nombre} onChange={set} error={errors.nombre} />
          <Input label="Fecha y hora" name="fecha" type="datetime-local" value={form.fecha} onChange={set} error={errors.fecha} />
          <Input label="Precio original (Bs)" name="precioOriginal" inputMode="decimal" value={form.precioOriginal} onChange={set} error={errors.preciooriginal || errors.precioOriginal} />
        </div>
        <div className="row">
          <button type="submit">{editId ? 'Guardar cambios' : 'Crear evento'}</button>
          {editId && <button type="button" className="secondary" onClick={limpiar}>Cancelar</button>}
        </div>
      </form>

      <Status loading={eventos.loading} error={eventos.error} onRetry={eventos.reload} empty={eventos.data?.length === 0} emptyText="No hay eventos." />
      {eventos.data?.length > 0 && (
        <table>
          <thead><tr><th>Evento</th><th>Boliche</th><th>Fecha</th><th>Precio</th><th>Estado</th><th></th></tr></thead>
          <tbody>
            {eventos.data.map((ev) => (
              <tr key={ev.id}>
                <td>{ev.nombre}</td>
                <td>{ev.boliche}</td>
                <td>{fechaHora(ev.fecha)}</td>
                <td>{money(ev.precioOriginal)}</td>
                <td><Badge>{ev.estado}</Badge></td>
                <td className="right">
                  <button type="button" onClick={() => editar(ev)}>Editar</button>{' '}
                  <button type="button" className="danger" onClick={() => eliminar(ev)}>Eliminar</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </>
  );
}
