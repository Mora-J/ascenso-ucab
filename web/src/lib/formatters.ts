import type { RolUsuario } from "./types";

const usdFormatter = new Intl.NumberFormat("en-US", {
  style: "currency",
  currency: "USD",
  minimumFractionDigits: 2,
  maximumFractionDigits: 2,
});

const caracasDateTimeFormatter = new Intl.DateTimeFormat("es-VE", {
  timeZone: "America/Caracas",
  day: "2-digit",
  month: "2-digit",
  year: "numeric",
  hour: "2-digit",
  minute: "2-digit",
  hour12: true,
});

export function formatUsd(amount: number): string {
  return usdFormatter.format(amount);
}

export function formatCaracasDateTime(isoUtc: string): string {
  const date = new Date(isoUtc);
  if (Number.isNaN(date.getTime())) {
    return isoUtc;
  }
  return `${caracasDateTimeFormatter.format(date)} VET`;
}

export function getRoleHomePath(role: RolUsuario): string {
  switch (role) {
    case "CoordinadorDePrograma":
      return "/coordinador/programas";
    case "Postulante":
      return "/postulante/convocatorias";
    case "Evaluador":
      return "/evaluador/casos";
    case "AdministradorFinanciero":
      return "/finanzas/programas";
    case "DireccionFundacion":
      return "/direccion/auditoria";
  }
}

export function getRoleLabel(role: RolUsuario): string {
  switch (role) {
    case "CoordinadorDePrograma":
      return "Coordinador de Programa";
    case "Postulante":
      return "Postulante / Becario";
    case "Evaluador":
      return "Comité Evaluador";
    case "AdministradorFinanciero":
      return "Administrador Financiero";
    case "DireccionFundacion":
      return "Dirección de la Fundación";
  }
}
