import { Navigate, Route, Routes } from 'react-router-dom';
import { useAuth } from './auth/AuthContext';
import ProtectedRoute from './auth/ProtectedRoute';
import Layout from './components/Layout';
import Login from './pages/Login';
import Register from './pages/Register';
import Eventos from './pages/Eventos';
import EventoDetalle from './pages/EventoDetalle';
import MisEntradas from './pages/MisEntradas';
import MisPublicaciones from './pages/MisPublicaciones';
import Movimientos from './pages/Movimientos';
import AdminBoliches from './pages/AdminBoliches';
import AdminEventos from './pages/AdminEventos';
import AdminUsuarios from './pages/AdminUsuarios';
import AdminPuerta from './pages/AdminPuerta';

export default function App() {
  const { isAuthenticated } = useAuth();

  return (
    <Routes>
      <Route path="/login" element={isAuthenticated ? <Navigate to="/eventos" replace /> : <Login />} />
      <Route path="/registro" element={isAuthenticated ? <Navigate to="/eventos" replace /> : <Register />} />

      {/* Vistas protegidas: requieren sesión */}
      <Route element={<ProtectedRoute />}>
        <Route element={<Layout />}>
          <Route path="/eventos" element={<Eventos />} />
          <Route path="/eventos/:id" element={<EventoDetalle />} />

          {/* Solo estudiantes */}
          <Route element={<ProtectedRoute roles={['Estudiante']} />}>
            <Route path="/mis-entradas" element={<MisEntradas />} />
            <Route path="/mis-publicaciones" element={<MisPublicaciones />} />
            <Route path="/movimientos" element={<Movimientos />} />
          </Route>

          {/* Solo administradores */}
          <Route element={<ProtectedRoute roles={['Administrador']} />}>
            <Route path="/admin/boliches" element={<AdminBoliches />} />
            <Route path="/admin/eventos" element={<AdminEventos />} />
            <Route path="/admin/usuarios" element={<AdminUsuarios />} />
            <Route path="/admin/puerta" element={<AdminPuerta />} />
          </Route>
        </Route>
      </Route>

      <Route path="*" element={<Navigate to={isAuthenticated ? '/eventos' : '/login'} replace />} />
    </Routes>
  );
}
