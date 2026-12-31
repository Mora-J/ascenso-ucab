"use client";

import React from "react";
import { ArrowRight, Bot, Clock, FileText, Inbox, RefreshCw, ShieldCheck, User } from "lucide-react";
import type { ApiError } from "@/lib/apiClient";
import { formatCaracasDateTime } from "@/lib/formatters";
import type {
  RegistroAuditoriaItem,
  TipoActorAuditoria,
  TipoDecisionAuditoria,
} from "@/lib/types";
import { AlertBanner, ProblemAlert } from "@/components/ui/alert-banner";
import { Button } from "@/components/ui/button";

const DECISION_META: Record<
  TipoDecisionAuditoria,
  { label: string; badgeClass: string }
> = {
  Otorgamiento: {
    label: "Otorgamiento de beca",
    badgeClass: "bg-[var(--status-success-bg)] text-[var(--status-success-fg)]",
  },
  RechazoNoSeleccion: {
    label: "Rechazo (No seleccionado)",
    badgeClass: "bg-[var(--status-danger-bg)] text-[var(--status-danger-fg)]",
  },
  AceptacionOferta: {
    label: "Aceptación formal de oferta",
    badgeClass: "bg-[var(--status-success-bg)] text-[var(--status-success-fg)]",
  },
  RechazoOferta: {
    label: "Rechazo de oferta por postulante",
    badgeClass: "bg-[var(--status-warning-bg)] text-[var(--status-warning-fg)]",
  },
  VencimientoAutomatico: {
    label: "Vencimiento automático de oferta",
    badgeClass: "bg-[var(--status-readonly-bg)] text-[var(--status-readonly-fg)]",
  },
};

const ACTOR_TIPO_LABEL: Record<TipoActorAuditoria, string> = {
  CoordinadorDePrograma: "Coordinador de Programa",
  Postulante: "Postulante",
  SistemaVencimientoAutomatico: "Sistema (Vencimiento automático)",
};

const ESTADO_LABEL: Record<string, string> = {
  Recibida: "Recibida",
  EnVerificacion: "En verificación",
  NoElegible: "No elegible",
  EnEvaluacion: "En evaluación",
  Otorgada: "Otorgada",
  Rechazada: "Rechazada",
  Activa: "Activa",
  Vigente: "Vigente",
  Aceptada: "Aceptada",
  Vencida: "Vencida",
};

function formatEstado(estado: string): string {
  return ESTADO_LABEL[estado] ?? estado;
}

export interface AuditTimelineProps {
  registros: RegistroAuditoriaItem[];
  isLoading?: boolean;
  error?: ApiError | string | null;
  onRetry?: () => void;
  emptyMessage?: string;
}

/**
 * Línea de tiempo cronológica e inmutable de decisiones (RF-35-HU-2 / RF-35-HU-3).
 * Componente desacoplado reutilizable en P-14 (/direccion/auditoria) y P-07 (/coordinador/postulaciones/[id]).
 * Omite por diseño cualquier control de creación, edición o eliminación.
 */
export function AuditTimeline({
  registros,
  isLoading = false,
  error = null,
  onRetry,
  emptyMessage = "Aún no existen decisiones registradas para este estudiante.",
}: AuditTimelineProps) {
  return (
    <section aria-label="Historial de decisiones de auditoría" className="space-y-4">
      <div className="flex flex-wrap items-center justify-between gap-2">
        <div className="flex items-center gap-2">
          <FileText className="h-4 w-4 text-[var(--status-audit-fg)]" aria-hidden="true" />
          <h2 className="text-base font-semibold text-foreground">
            Historial cronológico de decisiones
          </h2>
        </div>
        <span className="inline-flex items-center gap-1.5 rounded-full bg-[var(--status-audit-bg)] px-3 py-1 text-xs font-medium text-[var(--status-audit-fg)]">
          <ShieldCheck className="h-3.5 w-3.5" aria-hidden="true" />
          Registro Append-Only — Solo Lectura
        </span>
      </div>

      {isLoading ? (
        <div aria-busy="true" aria-label="Cargando historial de auditoría" className="space-y-3">
          {[0, 1, 2].map((index) => (
            <div
              key={index}
              className="animate-pulse rounded-lg border border-border bg-surface p-4"
            >
              <div className="mb-3 flex items-center justify-between gap-4">
                <div className="h-5 w-44 rounded bg-muted" />
                <div className="h-4 w-36 rounded bg-muted" />
              </div>
              <div className="mb-2 h-4 w-64 rounded bg-muted" />
              <div className="h-12 w-full rounded bg-muted" />
            </div>
          ))}
        </div>
      ) : error ? (
        <div className="space-y-3">
          {typeof error === "string" ? (
            <AlertBanner tone="danger" title="No se pudo cargar la auditoría">
              <p>{error}</p>
            </AlertBanner>
          ) : (
            <ProblemAlert error={error} />
          )}
          {onRetry ? (
            <div>
              <Button type="button" variant="outline" onClick={onRetry}>
                <RefreshCw className="h-4 w-4" aria-hidden="true" />
                Reintentar
              </Button>
            </div>
          ) : null}
        </div>
      ) : registros.length === 0 ? (
        <div
          role="status"
          className="flex flex-col items-center justify-center gap-2 rounded-lg border border-dashed border-border bg-surface px-6 py-10 text-center"
        >
          <Inbox className="h-8 w-8 text-muted-foreground" aria-hidden="true" />
          <p className="text-sm font-medium text-foreground">{emptyMessage}</p>
          <p className="max-w-md text-xs text-muted-foreground">
            Cada otorgamiento, rechazo, aceptación, rechazo de oferta o vencimiento automático
            quedará sellado cronológicamente en esta línea de tiempo.
          </p>
        </div>
      ) : (
        <ol className="relative space-y-4 border-l-2 border-[var(--status-audit-bg)] pl-6">
          {registros.map((item, idx) => {
            const decisionMeta = DECISION_META[item.tipoDecision] ?? {
              label: item.tipoDecision,
              badgeClass: "bg-[var(--status-readonly-bg)] text-[var(--status-readonly-fg)]",
            };
            const isSystemActor = item.actorTipo === "SistemaVencimientoAutomatico";

            return (
              <li
                key={item.id}
                className="relative rounded-lg border border-border bg-surface p-4 shadow-sm"
              >
                <span
                  aria-hidden="true"
                  className="absolute -left-[31px] top-5 flex h-4 w-4 items-center justify-center rounded-full border-2 border-[var(--status-audit-fg)] bg-surface text-[10px] font-bold text-[var(--status-audit-fg)]"
                >
                  {idx + 1}
                </span>

                <div className="flex flex-wrap items-start justify-between gap-2">
                  <div className="flex flex-wrap items-center gap-2">
                    <span
                      className={`inline-flex items-center rounded-full px-2.5 py-0.5 text-xs font-semibold ${decisionMeta.badgeClass}`}
                    >
                      {decisionMeta.label}
                    </span>
                    <span className="inline-flex items-center gap-1 rounded bg-muted px-2 py-0.5 text-xs font-medium text-foreground">
                      <span>{formatEstado(item.estadoAnterior)}</span>
                      <ArrowRight className="h-3 w-3 text-muted-foreground" aria-hidden="true" />
                      <span>{formatEstado(item.estadoNuevo)}</span>
                    </span>
                  </div>

                  <time
                    dateTime={item.fechaHoraUtc}
                    className="inline-flex items-center gap-1 text-xs font-medium tabular-nums text-muted-foreground"
                  >
                    <Clock className="h-3.5 w-3.5" aria-hidden="true" />
                    {formatCaracasDateTime(item.fechaHoraUtc)}
                  </time>
                </div>

                <div className="mt-3 flex flex-wrap items-center gap-x-4 gap-y-1 text-xs text-muted-foreground">
                  <span className="inline-flex items-center gap-1.5 font-medium text-foreground">
                    {isSystemActor ? (
                      <Bot className="h-3.5 w-3.5 text-[var(--status-audit-fg)]" aria-hidden="true" />
                    ) : (
                      <User className="h-3.5 w-3.5 text-[var(--status-audit-fg)]" aria-hidden="true" />
                    )}
                    {item.actorEtiqueta}
                  </span>
                  <span className="rounded bg-[var(--status-readonly-bg)] px-2 py-0.5 text-[var(--status-readonly-fg)]">
                    {ACTOR_TIPO_LABEL[item.actorTipo] ?? item.actorTipo}
                  </span>
                  {item.becaId ? (
                    <span className="font-mono text-[11px] text-muted-foreground">
                      Beca: {item.becaId}
                    </span>
                  ) : null}
                </div>

                <div className="mt-3 rounded-md bg-canvas px-3 py-2.5 text-sm text-foreground">
                  <p className="mb-1 text-[11px] font-semibold uppercase tracking-wide text-muted-foreground">
                    Justificación registrada
                  </p>
                  <p className="whitespace-pre-wrap break-words leading-relaxed">
                    {item.justificacion}
                  </p>
                </div>
              </li>
            );
          })}
        </ol>
      )}
    </section>
  );
}
