import { NavLink, Outlet, useNavigate } from 'react-router-dom';
import { useAuth } from '../auth/AuthContext';

export default function Layout() {
  const { user, isAdmin, logout } = useAuth();
  const navigate = useNavigate();

  const salir = () => {
    logout();
    navigate('/login', { replace: true });
  };

  return (
    <>
      <header className="topbar">
        <div className="brand">ReventaBoliche</div>
        <nav>
          <NavLink to="/eventos">Eventos</NavLink>
          {!isAdmin && (
            <>
              <NavLink to="/mis-entradas">Mis entradas</NavLink>
              <NavLink to="/mis-publicaciones">Mis publicaciones</NavLink>
              <NavLink to="/movimientos">Compras y ventas</NavLink>
            </>
          )}
          {isAdmin && (
            <>
              <NavLink to="/admin/boliches">Boliches</NavLink>
              <NavLink to="/admin/eventos">Gestión de eventos</NavLink>
              <NavLink to="/admin/usuarios">Usuarios</NavLink>
              <NavLink to="/admin/puerta">Validar en puerta</NavLink>
            </>
          )}
        </nav>
        <div className="session">
          <span>
            {user.nombre} · <span className={`role r-${user.rol.toLowerCase()}`}>{user.rol}</span>
          </span>
          <button type="button" className="secondary" onClick={salir}>
            Cerrar sesión
          </button>
        </div>
      </header>
      <main className="container">
        <Outlet />
      </main>
    </>
  );
}
