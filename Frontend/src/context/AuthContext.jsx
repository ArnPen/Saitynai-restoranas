import {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useMemo,
  useState,
} from "react";
import { api, session } from "../api/api";

const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [user, setUser] = useState(() => session.get()?.user ?? null);

  useEffect(() => {
    const onLogout = () => setUser(null);
    window.addEventListener("auth:logout", onLogout);
    return () => window.removeEventListener("auth:logout", onLogout);
  }, []);

  const start = useCallback((data) => {
    session.set(data);
    setUser(data.user);
  }, []);

  const login = useCallback(
    async (credentials) => start(await api.login(credentials)),
    [start],
  );
  const register = useCallback(
    async (details) => start(await api.register(details)),
    [start],
  );

  const logout = useCallback(async () => {
    const refreshToken = session.get()?.refreshToken;
    session.clear();
    setUser(null);
    if (refreshToken) await api.logout(refreshToken).catch(() => {});
  }, []);

  const value = useMemo(
    () => ({ user, isAdmin: user?.role === "Admin", login, register, logout }),
    [user, login, register, logout],
  );
  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export const useAuth = () => useContext(AuthContext);
