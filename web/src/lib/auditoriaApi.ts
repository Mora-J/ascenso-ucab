import { apiClient } from "./apiClient";
import type { HistorialAuditoriaResponse } from "./types";

/**
 * Consulta estrictamente de solo lectura del historial de decisiones (RF-35-HU-2).
 * No existen operaciones de escritura, modificación ni borrado desde el cliente web (RF-35-HU-3).
 */
export function getHistorialAuditoria(
  postulacionId: string,
  signal?: AbortSignal
): Promise<HistorialAuditoriaResponse> {
  return apiClient.get<HistorialAuditoriaResponse>(
    `/postulaciones/${encodeURIComponent(postulacionId)}/auditoria`,
    { signal }
  );
}
