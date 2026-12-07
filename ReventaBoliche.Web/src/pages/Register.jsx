import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { authApi } from '../api/endpoints';
import { Alert, Input } from '../components/ui';
import { adult, apiFieldErrors, email as isEmail, first, hasErrors, minLength, required } from '../utils/validators';

export default function Register() {
  const navigate = useNavigate();
  const [form, setForm] = useState({ nombre: '', email: '', dni: '', fechaNac: '', password: '', confirmar: '' });
  const [errors, setErrors] = useState({});
  const [apiError, setApiError] = useState('');
  const [busy, setBusy] = useState(false);

  const set = (e) => setForm((f) => ({ ...f, [e.target.name]: e.target.value }));

  const submit = async (e) => {
    e.preventDefault();
    const errs = {
      nombre: required(form.nombre, 'El nombre'),
      email: first(required(form.email, 'El correo'), isEmail(form.email)),
      dni: first(required(form.dni, 'El DNI'), /^\d{5,15}$/.test(form.dni.trim()) ? '' : 'El DNI debe tener solo números (5 a 15 dígitos).'),
      fechaNac: adult(form.fechaNac),
      password: first(required(form.password, 'La contraseña'), minLength(form.password, 8, 'La contraseña')),
      confirmar: form.confirmar === form.password ? '' : 'Las contraseñas no coinciden.',
    };
    setErrors(errs);
    setApiError('');
    if (hasErrors(errs)) return;

    setBusy(true);
    try {
      await authApi.register({
        nombre: form.nombre.trim(),
        email: form.email.trim(),
        dni: form.dni.trim(),
        fechaNac: form.fechaNac,
        password: form.password,
      });
      navigate('/login', { replace: true });
    } catch (err) {
      const fe = apiFieldErrors(err);
      if (Object.keys(fe).length) setErrors(fe);
      setApiError(err.message);
    } finally {
      setBusy(false);
    }
  };

  return (
    <div className="auth-page">
      <form className="card narrow" onSubmit={submit} noValidate>
        <h1>Crear cuenta</h1>
        <Alert>{apiError}</Alert>
        <Input label="Nombre completo" name="nombre" value={form.nombre} onChange={set} error={errors.nombre} />
        <Input label="Correo" name="email" type="email" value={form.email} onChange={set} error={errors.email} />
        <Input label="DNI" name="dni" inputMode="numeric" value={form.dni} onChange={set} error={errors.dni} />
        <Input label="Fecha de nacimiento" name="fechaNac" type="date" value={form.fechaNac} onChange={set} error={errors.fechanac || errors.fechaNac} hint="Debes ser mayor de 18 años." />
        <Input label="Contraseña" name="password" type="password" autoComplete="new-password" value={form.password} onChange={set} error={errors.password} hint="Mínimo 8 caracteres." />
        <Input label="Repetir contraseña" name="confirmar" type="password" autoComplete="new-password" value={form.confirmar} onChange={set} error={errors.confirmar} />
        <button type="submit" disabled={busy}>{busy ? 'Creando…' : 'Registrarme'}</button>
        <p className="muted center">¿Ya tienes cuenta? <Link to="/login">Inicia sesión</Link></p>
      </form>
    </div>
  );
}
