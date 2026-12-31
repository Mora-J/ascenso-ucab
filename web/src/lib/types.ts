/**
 * Tipos estrictos del Nivel A (ASCENSO).
 * Prohibido agregar estados del Nivel B o flujos de 2FA / lista de espera.
 */

export type RolUsuario =
  | "Postulante"
  | "CoordinadorDePrograma"
  | "Evaluador"
  | "AdministradorFinanciero"
  | "DireccionFundacion";

export type EstadoPostulacion =
  | "Recibida"
  | "EnVerificacion"
  | "NoElegible"
  | "EnEvaluacion"
  | "Otorgada"
  | "Rechazada";

export type EstadoBeca = "Otorgada" | "Activa";

export type EstadoOferta = "Vigente" | "Aceptada" | "Rechazada" | "Vencida";

export type EstadoCuota = "Pendiente" | "Pagado" | "FallidoDevuelto";

export type TipoDecisionAuditoria =
  | "Otorgamiento"
  | "RechazoNoSeleccion"
  | "AceptacionOferta"
  | "RechazoOferta"
  | "VencimientoAutomatico";

export type TipoActorAuditoria =
  | "CoordinadorDePrograma"
  | "Postulante"
  | "SistemaVencimientoAutomatico";

export interface RegistroAuditoriaItem {
  id: string;
  postulacionId: string;
  becaId: string | null;
  estudianteId: string;
  periodoAcademicoId: string;
  tipoDecision: TipoDecisionAuditoria;
  estadoAnterior: string;
  estadoNuevo: string;
  actorId: string | null;
  actorTipo: TipoActorAuditoria;
  actorEtiqueta: string;
  fechaHoraUtc: string;
  justificacion: string;
}

export interface HistorialAuditoriaResponse {
  postulacionId: string;
  inmutable: boolean;
  registros: RegistroAuditoriaItem[];
}

export interface AuthUser {
  id: string;
  fullName: string;
  email: string;
  role: RolUsuario;
}

export interface LoginResponse {
  accessToken: string;
  expiresAtUtc: string;
  user: AuthUser;
}

export interface ProblemDetails {
  type?: string;
  title?: string;
  status: number;
  detail?: string;
  instance?: string;
  code?: string;
  traceId?: string;
  errors?: Record<string, string[]>;
}

export interface DonanteSemilla {
  id: string;
  nombre: string;
  activo: boolean;
}

export interface CarreraElegibleSemilla {
  id: string;
  universidadId: string;
  nombre: string;
  matriculaReferenciaPeriodo: number;
}

export interface UniversidadAliadaSemilla {
  id: string;
  nombre: string;
  convenioActivo: boolean;
  carreras: CarreraElegibleSemilla[];
}

export interface PeriodoAcademicoSemilla {
  id: string;
  codigo: string;
  fechaInicio: string;
  fechaFin: string;
  esActual: boolean;
}

export interface EvaluadorSemilla {
  id: string;
  nombreCompleto: string;
  correo: string;
}

export interface CatalogosSemilla {
  periodoActual: PeriodoAcademicoSemilla | null;
  donantes: DonanteSemilla[];
  universidades: UniversidadAliadaSemilla[];
  evaluadores: EvaluadorSemilla[] | null;
}
