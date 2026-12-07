import { createContext, useCallback, useContext, useEffect, useMemo, useState } from 'react';
import { authApi } from '../api/endpoints';
import { setUnauthorizedHandler } from '../api/http';
import { clearSession, loadSession, saveSession } from './session';

const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [sesion, setSesion] = useState(() => loadSession());

  // Si la API responde 401 con un token, el cliente HTTP limpia la sesión y avisa aquí.
  useEffect(() => {
    setUnauthorizedHandler(() => setSesion(null));
  }, []);

  const login = useCallback(async (email, password) => {
    const s = await authApi.login(email, password);
    saveSession(s);
    setSesion(s);
    return s.usuario;
  }, []);

  const logout = useCallback(() => {
    clearSession();
    setSesion(null);
  }, []);

  const value = useMemo(
    () => ({
      user: sesion?.usuario ?? null,
      isAuthenticated: !!sesion,
      isAdmin: sesion?.usuario?.rol === 'Administrador',
      login,
      logout,
    }),
    [sesion, login, logout]
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error('useAuth debe usarse dentro de AuthProvider');
  return ctx;
}
