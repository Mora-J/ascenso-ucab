"use client";

import React, { useCallback, useEffect, useRef, useState } from "react";
import { Search, ShieldCheck } from "lucide-react";
import { RoleLayout } from "@/components/layout/RoleLayout";
import { AuditTimeline } from "@/components/auditoria/AuditTimeline";
import { AlertBanner } from "@/components/ui/alert-banner";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { ApiError } from "@/lib/apiClient";
import { getHistorialAuditoria } from "@/lib/auditoriaApi";
import type { RegistroAuditoriaItem } from "@/lib/types";

const UUID_REGEX = /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i;
const EMPTY_UUID = "00000000-0000-0000-0000-000000000000";

function validatePostulacionUuid(raw: string): string | null {
  const trimmed = raw.trim();
  if (!trimmed) {
    return "Ingrese el identificador UUID de la postulación que desea auditar.";
  }
  if (!UUID_REGEX.test(trimmed) || trimmed === EMPTY_UUID) {
    return "El identificador ingresado no es un UUID válido (ejemplo: 3fa85f64-5717-452c-b3fc-2c963f66afa6).";
  }
  return null;
}

/**
 * Pantalla P-14 — Supervisión de Auditoría Inmutable (/direccion/auditoria).
 * Solo lectura para Dirección de la Fundación (RF-35-HU-2, RF-35-HU-3).
 */
export default function DireccionAuditoriaPage() {
  const [postulacionInput, setPostulacionInput] = useState("");
  const [validationError, setValidationError] = useState<string | null>(null);
  const [consultedId, setConsultedId] = useState<string | null>(null);
  const [registros, setRegistros] = useState<RegistroAuditoriaItem[]>([]);
  const [isLoading, setIsLoading] = useState(false);
  const [apiError, setApiError] = useState<ApiError | string | null>(null);
  const abortControllerRef = useRef<AbortController | null>(null);

  useEffect(() => {
    return () => {
      abortControllerRef.current?.abort();
    };
  }, []);

  const fetchHistorial = useCallback(async (postulacionId: string) => {
    abortControllerRef.current?.abort();
    const controller = new AbortController();
    abortControllerRef.current = controller;

    setIsLoading(true);
    setApiError(null);
    setConsultedId(postulacionId);

    try {
      const response = await getHistorialAuditoria(postulacionId, controller.signal);
      if (controller.signal.aborted) {
        return;
      }
      setRegistros(response.registros);
    } catch (err) {
      if (
        controller.signal.aborted ||
        (err instanceof Error && err.name === "AbortError")
      ) {
        return;
      }
      setRegistros([]);
      if (err instanceof ApiError) {
        setApiError(err);
      } else {
        setApiError("Ocurrió un error inesperado al consultar el historial de auditoría.");
      }
    } finally {
      if (abortControllerRef.current === controller && !controller.signal.aborted) {
        setIsLoading(false);
      }
    }
  }, []);

  const handleSubmit = async (event: React.FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    const errorMessage = validatePostulacionUuid(postulacionInput);
    if (errorMessage) {
      // Conserva intacto el texto ingresado para que el usuario pueda corregirlo (RNF-05).
      setValidationError(errorMessage);
      return;
    }

    setValidationError(null);
    await fetchHistorial(postulacionInput.trim());
  };

  const handleRetry = () => {
    if (consultedId) {
      void fetchHistorial(consultedId);
    }
  };

  return (
    <RoleLayout>
      <div className="mx-auto max-w-4xl space-y-6">
        <header className="flex flex-wrap items-start justify-between gap-4 rounded-lg border border-border bg-surface p-6 shadow-sm">
          <div className="space-y-1">
            <p className="text-xs font-semibold uppercase tracking-wide text-role-accent">
              Supervisión Institucional · RF-35
            </p>
            <h1 className="text-2xl font-bold text-foreground">
              Auditoría Inmutable de Decisiones
            </h1>
            <p className="text-sm text-muted-foreground">
              Consulte el recorrido cronológico completo de otorgamientos, rechazos, formalizaciones
              y vencimientos automáticos por expediente.
            </p>
          </div>
          <span className="inline-flex items-center gap-1.5 rounded-full bg-[var(--status-audit-bg)] px-3 py-1.5 text-xs font-semibold text-[var(--status-audit-fg)]">
            <ShieldCheck className="h-4 w-4" aria-hidden="true" />
            Registro Append-Only — Solo Lectura
          </span>
        </header>

        <Card>
          <CardHeader>
            <h2 className="text-base font-semibold text-foreground">
              Consultar historial por postulación
            </h2>
            <p className="text-xs text-muted-foreground">
              Ingrese el UUID de la postulación para visualizar su pista de auditoría inalterable.
            </p>
          </CardHeader>
          <CardContent>
            <form onSubmit={handleSubmit} noValidate className="space-y-3">
              <div className="flex flex-col gap-3 sm:flex-row">
                <div className="flex-1">
                  <label htmlFor="postulacion-id-input" className="sr-only">
                    Identificador UUID de la postulación
                  </label>
                  <Input
                    id="postulacion-id-input"
                    name="postulacionId"
                    type="text"
                    value={postulacionInput}
                    onChange={(e) => {
                      setPostulacionInput(e.target.value);
                      if (validationError) {
                        setValidationError(null);
                      }
                    }}
                    placeholder="Ej. 3fa85f64-5717-452c-b3fc-2c963f66afa6"
                    aria-invalid={validationError ? true : undefined}
                    autoComplete="off"
                    className="font-mono"
                  />
                </div>
                <Button type="submit" disabled={isLoading}>
                  <Search className="h-4 w-4" aria-hidden="true" />
                  {isLoading ? "Consultando..." : "Consultar historial"}
                </Button>
              </div>

              {validationError ? (
                <AlertBanner tone="danger" title="Formato de identificador inválido">
                  <p>{validationError}</p>
                </AlertBanner>
              ) : null}
            </form>
          </CardContent>
        </Card>

        {consultedId ? (
          <Card>
            <CardContent className="space-y-4 pt-6">
              <div className="flex flex-wrap items-center justify-between gap-2 border-b border-border pb-3 text-xs text-muted-foreground">
                <span>
                  Expediente consultado:{" "}
                  <code className="rounded bg-muted px-1.5 py-0.5 font-mono text-foreground">
                    {consultedId}
                  </code>
                </span>
                <span className="tabular-nums">
                  {isLoading
                    ? "Cargando..."
                    : `${registros.length} ${registros.length === 1 ? "decisión registrada" : "decisiones registradas"}`}
                </span>
              </div>

              <AuditTimeline
                registros={registros}
                isLoading={isLoading}
                error={apiError}
                onRetry={handleRetry}
              />
            </CardContent>
          </Card>
        ) : (
          <div className="rounded-lg border border-dashed border-border bg-surface px-6 py-10 text-center text-sm text-muted-foreground">
            Ingrese un identificador de postulación (UUID) arriba para consultar su historial
            cronológico de auditoría.
          </div>
        )}
      </div>
    </RoleLayout>
  );
}
