"use client";

import { FormEvent, useEffect, useState } from "react";
import { useRouter } from "next/navigation";
import { Eye, EyeOff } from "lucide-react";
import { ApiError } from "@/lib/apiClient";
import { useAuth } from "@/lib/authContext";
import { getRoleHomePath } from "@/lib/formatters";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { AlertBanner, ProblemAlert } from "@/components/ui/alert-banner";
import { PERIODO_ACTIVO } from "@/components/layout/RoleLayout";

const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

/** P-01 — Inicio de sesión (JWT simple, sin 2FA, sin registro público). */
export default function LoginPage() {
  const { login, user, isAuthenticated, isLoading, sessionExpiredNotice, clearSessionExpiredNotice } =
    useAuth();
  const router = useRouter();
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [showPassword, setShowPassword] = useState(false);
  const [submitting, setSubmitting] = useState(false);
  const [formatError, setFormatError] = useState<string | null>(null);
  const [error, setError] = useState<ApiError | null>(null);

  // Si ya existe JWT válido, redirige al workspace del rol.
  useEffect(() => {
    if (!isLoading && isAuthenticated && user) {
      router.replace(getRoleHomePath(user.role));
    }
  }, [isLoading, isAuthenticated, user, router]);

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setError(null);
    clearSessionExpiredNotice();

    if (!EMAIL_PATTERN.test(email.trim())) {
      setFormatError("Ingresa un correo con formato válido.");
      return;
    }
    if (password.length === 0) {
      setFormatError("La contraseña no puede estar vacía.");
      return;
    }
    setFormatError(null);

    setSubmitting(true);
    try {
      const response = await login(email.trim(), password);
      router.replace(getRoleHomePath(response.user.role));
    } catch (e) {
      // Se conserva el correo ingresado; nunca se limpian los campos.
      setError(e instanceof ApiError ? e : null);
      if (!(e instanceof ApiError)) {
        setFormatError("Ocurrió un error inesperado. Intenta nuevamente.");
      }
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <main className="flex min-h-screen items-center justify-center bg-canvas p-4">
      <Card className="w-full max-w-[420px]">
        <CardHeader>
          <CardTitle>Fundación Ascenso</CardTitle>
          <p className="text-sm text-muted-foreground">Periodo {PERIODO_ACTIVO}</p>
        </CardHeader>
        <CardContent>
          <form onSubmit={handleSubmit} noValidate className="space-y-4">
            {sessionExpiredNotice ? <AlertBanner tone="info">Tu sesión ha expirado</AlertBanner> : null}
            {error?.status === 401 ? (
              <AlertBanner tone="danger">Correo o contraseña incorrectos</AlertBanner>
            ) : error ? (
              <ProblemAlert error={error} />
            ) : null}
            {formatError ? <AlertBanner tone="danger">{formatError}</AlertBanner> : null}

            <div className="space-y-1">
              <label htmlFor="email" className="text-sm font-medium">
                Correo
              </label>
              <Input
                id="email"
                type="email"
                autoComplete="username"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                disabled={submitting}
              />
            </div>

            <div className="space-y-1">
              <label htmlFor="password" className="text-sm font-medium">
                Contraseña
              </label>
              <div className="relative">
                <Input
                  id="password"
                  type={showPassword ? "text" : "password"}
                  autoComplete="current-password"
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                  disabled={submitting}
                  className="pr-10"
                />
                <button
                  type="button"
                  aria-label={showPassword ? "Ocultar contraseña" : "Mostrar contraseña"}
                  onClick={() => setShowPassword((v) => !v)}
                  className="absolute inset-y-0 right-0 flex w-10 items-center justify-center text-muted-foreground hover:text-foreground"
                >
                  {showPassword ? <EyeOff className="h-4 w-4" /> : <Eye className="h-4 w-4" />}
                </button>
              </div>
            </div>

            <Button type="submit" className="w-full" disabled={submitting}>
              {submitting ? "Ingresando..." : "Iniciar Sesión"}
            </Button>
          </form>
          <p className="mt-4 text-xs text-muted-foreground">
            Acceso con cuentas precargadas por la Fundación. No existe registro público.
          </p>
        </CardContent>
      </Card>
    </main>
  );
}
