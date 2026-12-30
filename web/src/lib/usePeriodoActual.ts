"use client";

import { useEffect, useState } from "react";
import { apiClient } from "@/lib/apiClient";
import type { CatalogosSemilla } from "@/lib/types";

export interface PeriodoActualState {
  status: "idle" | "loading" | "ready" | "error";
  /** Código del periodo actual (RF-38) tal como lo devuelve la API; null si no hay periodo activo. */
  codigo: string | null;
}

/**
 * Obtiene el periodo académico actual desde GET /api/v1/catalogos/semilla (RF-38, dato semilla).
 * El frontend nunca fija el periodo: solo lo muestra.
 */
export function usePeriodoActual(enabled: boolean): PeriodoActualState {
  const [state, setState] = useState<PeriodoActualState>({ status: "idle", codigo: null });

  useEffect(() => {
    if (!enabled) {
      return;
    }

    let cancelled = false;
    setState({ status: "loading", codigo: null });

    apiClient
      .get<CatalogosSemilla>("/catalogos/semilla")
      .then((catalogos) => {
        if (!cancelled) {
          setState({ status: "ready", codigo: catalogos.periodoActual?.codigo ?? null });
        }
      })
      .catch(() => {
        if (!cancelled) {
          setState({ status: "error", codigo: null });
        }
      });

    return () => {
      cancelled = true;
    };
  }, [enabled]);

  return state;
}

/** Texto legible del periodo para cabeceras de la UI (sin valores fijos). */
export function describePeriodo(periodo: PeriodoActualState): string {
  switch (periodo.status) {
    case "ready":
      return periodo.codigo ?? "Sin periodo activo";
    case "error":
      return "No disponible";
    default:
      return "Cargando...";
  }
}
