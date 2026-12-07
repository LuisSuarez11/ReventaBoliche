// Sesión del usuario. El JWT vive solo en sessionStorage (se borra al cerrar la pestaña
// o al cerrar sesión) y nunca se muestra ni se escribe en la consola.
const KEY = 'reventa.session';

export function saveSession(sesion) {
  sessionStorage.setItem(KEY, JSON.stringify(sesion));
}

export function clearSession() {
  sessionStorage.removeItem(KEY);
}

export function loadSession() {
  try {
    const s = JSON.parse(sessionStorage.getItem(KEY));
    if (!s || !s.token) return null;
    if (new Date(s.expiraEn).getTime() <= Date.now()) {
      clearSession();
      return null;
    }
    return s;
  } catch {
    return null;
  }
}

export function getToken() {
  return loadSession()?.token ?? null;
}
