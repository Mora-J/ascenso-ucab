"use client";

import React, { createContext, useCallback, useContext, useEffect, useMemo, useState } from "react";
import { useRouter } from "next/navigation";
import { apiClient, configureApiClient } from "./apiClient";
import type { AuthUser, LoginResponse } from "./types";

const STORAGE_KEY = "ascenso_auth_session_v1";

interface StoredSession {
  accessToken: string;
  expiresAtUtc: string;
  user: AuthUser;
}

interface AuthContextValue {
  user: AuthUser | null;
  accessToken: string | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  sessionExpiredNotice: boolean;
  clearSessionExpiredNotice: () => void;
  login: (email: string, password: string) => Promise<LoginResponse>;
  logout: () => void;
}

const AuthContext = createContext<AuthContextValue | undefined>(undefined);

function readStoredSession(): StoredSession | null {
  if (typeof window === "undefined") {
    return null;
  }
  try {
    const raw = window.localStorage.getItem(STORAGE_KEY);
    if (!raw) {
      return null;
    }
    const parsed = JSON.parse(raw) as StoredSession;
    if (!parsed.accessToken || !parsed.user || !parsed.expiresAtUtc) {
      return null;
    }
    if (new Date(parsed.expiresAtUtc).getTime() <= Date.now()) {
      window.localStorage.removeItem(STORAGE_KEY);
      return null;
    }
    return parsed;
  } catch {
    return null;
  }
}

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const router = useRouter();
  const [session, setSession] = useState<StoredSession | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [sessionExpiredNotice, setSessionExpiredNotice] = useState(false);

  useEffect(() => {
    setSession(readStoredSession());
    setIsLoading(false);
  }, []);

  const handleUnauthorized = useCallback(() => {
    if (typeof window !== "undefined") {
      window.localStorage.removeItem(STORAGE_KEY);
    }
    setSession(null);
    setSessionExpiredNotice(true);
    router.push("/login");
  }, [router]);

  useEffect(() => {
    configureApiClient({
      getToken: () => session?.accessToken ?? readStoredSession()?.accessToken ?? null,
      onUnauthorized: handleUnauthorized,
    });
  }, [session, handleUnauthorized]);

  const login = useCallback(async (email: string, password: string): Promise<LoginResponse> => {
    const response = await apiClient.post<LoginResponse>(
      "/auth/login",
      { email, password },
      { skipAuth: true, skipUnauthorizedRedirect: true }
    );

    const newSession: StoredSession = {
      accessToken: response.accessToken,
      expiresAtUtc: response.expiresAtUtc,
      user: response.user,
    };

    if (typeof window !== "undefined") {
      window.localStorage.setItem(STORAGE_KEY, JSON.stringify(newSession));
    }

    setSession(newSession);
    setSessionExpiredNotice(false);
    return response;
  }, []);

  const logout = useCallback(() => {
    if (typeof window !== "undefined") {
      window.localStorage.removeItem(STORAGE_KEY);
    }
    setSession(null);
    setSessionExpiredNotice(false);
    router.push("/login");
  }, [router]);

  const clearSessionExpiredNotice = useCallback(() => {
    setSessionExpiredNotice(false);
  }, []);

  const value = useMemo<AuthContextValue>(
    () => ({
      user: session?.user ?? null,
      accessToken: session?.accessToken ?? null,
      isAuthenticated: Boolean(session?.accessToken && session?.user),
      isLoading,
      sessionExpiredNotice,
      clearSessionExpiredNotice,
      login,
      logout,
    }),
    [session, isLoading, sessionExpiredNotice, clearSessionExpiredNotice, login, logout]
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth(): AuthContextValue {
  const ctx = useContext(AuthContext);
  if (!ctx) {
    throw new Error("useAuth debe utilizarse dentro de AuthProvider.");
  }
  return ctx;
}
