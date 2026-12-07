import { useState } from 'react';
import { Link, useLocation, useNavigate } from 'react-router-dom';
import { useAuth } from '../auth/AuthContext';
import { Alert, Input } from '../components/ui';
import { email as isEmail, first, hasErrors, required } from '../utils/validators';

export default function Login() {
  const { login } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();
  const [form, setForm] = useState({ email: '', password: '' });
  const [errors, setErrors] = useState({});
  const [apiError, setApiError] = useState('');
  const [busy, setBusy] = useState(false);

  const set = (e) => setForm((f) => ({ ...f, [e.target.name]: e.target.value }));

  const submit = async (e) => {
    e.preventDefault();
    const errs = {
      email: first(required(form.email, 'El correo'), isEmail(form.email)),
      password: required(form.password, 'La contraseña'),
    };
    setErrors(errs);
    setApiError('');
    if (hasErrors(errs)) return;

    setBusy(true);
    try {
      await login(form.email.trim(), form.password);
      navigate(location.state?.from || '/eventos', { replace: true });
    } catch (err) {
      setApiError(err.message);
    } finally {
      setBusy(false);
    }
  };

  return (
    <div className="auth-page">
      <form className="card narrow" onSubmit={submit} noValidate>
        <h1>ReventaBoliche</h1>
        <p className="muted">Inicia sesión para comprar y vender entradas.</p>
        <Alert>{apiError}</Alert>
        <Input label="Correo" name="email" type="email" autoComplete="username" value={form.email} onChange={set} error={errors.email} />
        <Input label="Contraseña" name="password" type="password" autoComplete="current-password" value={form.password} onChange={set} error={errors.password} />
        <button type="submit" disabled={busy}>{busy ? 'Ingresando…' : 'Iniciar sesión'}</button>
        <p className="muted center">¿No tienes cuenta? <Link to="/registro">Regístrate</Link></p>
      </form>
    </div>
  );
}
