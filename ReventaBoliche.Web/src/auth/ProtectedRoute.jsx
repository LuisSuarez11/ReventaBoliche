import { Navigate, Outlet, useLocation } from 'react-router-dom';
import { useAuth } from './AuthContext';

/** Bloquea las vistas protegidas: sin sesión va al login; con rol insuficiente muestra "acceso denegado". */
export default function ProtectedRoute({ roles }) {
  const { isAuthenticated, user } = useAuth();
  const location = useLocation();

  if (!isAuthenticated) return <Navigate to="/login" replace state={{ from: location.pathname }} />;

  if (roles && !roles.includes(user.rol)) {
    return (
      <div className="card narrow">
        <h2>Acceso denegado</h2>
        <p>Tu rol (<strong>{user.rol}</strong>) no tiene permiso para ver esta sección.</p>
      </div>
    );
  }
  return <Outlet />;
}
