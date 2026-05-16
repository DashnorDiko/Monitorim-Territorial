import { createContext, useContext, useMemo, useState } from "react";
import type { ReactNode } from "react";
import type { LoginResponse } from "../types";

interface AuthContextValue {
  auth: LoginResponse | null;
  setAuth: (payload: LoginResponse | null) => void;
}

const AuthContext = createContext<AuthContextValue | undefined>(undefined);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [auth, setAuth] = useState<LoginResponse | null>(null);
  const value = useMemo(() => ({ auth, setAuth }), [auth]);
  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error("useAuth duhet përdorur brenda AuthProvider.");
  }
  return context;
}
