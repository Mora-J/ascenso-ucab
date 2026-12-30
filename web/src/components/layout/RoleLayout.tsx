"use client";

import React, { useEffect } from "react";
import Link from "next/link";
import { usePathname, useRouter } from "next/navigation";
import { LogOut, Menu } from "lucide-react";
import { useState } from "react";
import { useAuth } from "@/lib/authContext";
import { getRoleHomePath, getRoleLabel } from "@/lib/formatters";
import type { RolUsuario } from "@/lib/types";
import { cn } from "@/lib/utils";
import { Button } from "@/components/ui/button";

export const PERIODO_ACTIVO = "2026-2";

interface NavItem {
  label: string;
  href: string;
}

/** Menú por rol (GUI 3.2). Ningún rol ve enlaces de otro perfil (RNF-07 / RNF-11). */
const NAV_BY_ROLE: Record<RolUsuario, NavItem[]> = {
  CoordinadorDePrograma: [
    { label: "Programas y Saldos", href: "/coordinador/programas" },
    { label: "Convocatoria", href: "/coordinador/convocatoria" },
    { label: "Comité", href: "/coordinador/comite" },
    { label: "Rúbrica", href: "/coordinador/rubrica" },
    { label: "Ranking y Otorgamiento", href: "/coordinador/ranking" },
    { label: "Expediente / Auditoría", href: "/coordinador/expediente" },
  ],
  Postulante: [
    { label: "Convocatorias Vigentes", href: "/postulante/convocatorias" },
    { label: "Mis Postulaciones", href: "/postulante/postulaciones" },
    { label: "Mi Beca y Pagos", href: "/postulante/beca" },
  ],
  Evaluador: [{ label: "Mis Casos Asignados", href: "/evaluador/casos" }],
  AdministradorFinanciero: [
    { label: "Programas y Saldos", href: "/finanzas/programas" },
    { label: "Desembolsos", href: "/finanzas/becas" },
  ],
  DireccionFundacion: [{ label: "Auditoría Inmutable", href: "/direccion/auditoria" }],
};

const ROLE_PREFIX: Record<RolUsuario, string> = {
  CoordinadorDePrograma: "/coordinador",
  Postulante: "/postulante",
  Evaluador: "/evaluador",
  AdministradorFinanciero: "/finanzas",
  DireccionFundacion: "/direccion",
};

export function RoleLayout({ children }: { children: React.ReactNode }) {
  const { user, isAuthenticated, isLoading, logout } = useAuth();
  const router = useRouter();
  const pathname = usePathname();
  const [collapsed, setCollapsed] = useState(false);

  useEffect(() => {
    if (!isLoading && !isAuthenticated) {
      router.replace("/login");
    }
  }, [isLoading, isAuthenticated, router]);

  if (isLoading || !user) {
    return (
      <div className="flex min-h-screen items-center justify-center text-sm text-muted-foreground">
        Cargando...
      </div>
    );
  }

  // Guard por prefijo de ruta: un rol no entra al workspace de otro.
  if (!pathname.startsWith(ROLE_PREFIX[user.role])) {
    return (
      <div className="flex min-h-screen flex-col items-center justify-center gap-3 p-6 text-center">
        <h1 className="text-xl font-semibold text-[var(--status-danger-fg)]">Acceso denegado</h1>
        <p className="text-sm text-muted-foreground">
          Tu perfil no tiene permiso para ver esta sección.
        </p>
        <Button onClick={() => router.replace(getRoleHomePath(user.role))}>Volver a mi espacio</Button>
      </div>
    );
  }

  const items = NAV_BY_ROLE[user.role];

  return (
    <div className="flex min-h-screen bg-canvas">
      <aside
        className={cn(
          "flex shrink-0 flex-col border-r border-border bg-surface transition-all",
          collapsed ? "w-16" : "w-64"
        )}
      >
        <div className="flex h-14 items-center gap-2 bg-brand-primary px-4 text-white">
          <button
            type="button"
            aria-label="Alternar menú lateral"
            onClick={() => setCollapsed((c) => !c)}
            className="rounded p-1 hover:bg-brand-hover focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-white"
          >
            <Menu className="h-5 w-5" />
          </button>
          {collapsed ? null : <span className="font-semibold">ASCENSO</span>}
        </div>
        <nav aria-label="Navegación principal" className={cn("flex-1 p-2", collapsed && "hidden")}>
          <ul className="space-y-1">
            {items.map((item) => {
              const active = pathname === item.href || pathname.startsWith(`${item.href}/`);
              return (
                <li key={item.href}>
                  <Link
                    href={item.href}
                    aria-current={active ? "page" : undefined}
                    className={cn(
                      "block rounded-md px-3 py-2 text-sm",
                      active
                        ? "bg-brand-subtle font-medium text-brand-primary"
                        : "text-foreground hover:bg-brand-subtle"
                    )}
                  >
                    {item.label}
                  </Link>
                </li>
              );
            })}
          </ul>
        </nav>
      </aside>

      <div className="flex min-w-0 flex-1 flex-col">
        <header className="flex h-14 items-center justify-between border-b border-border bg-surface px-6">
          <span className="text-sm text-muted-foreground">
            Periodo activo <strong className="tabular-nums text-foreground">{PERIODO_ACTIVO}</strong>
          </span>
          <div className="flex items-center gap-3">
            <div className="text-right text-sm leading-tight">
              <p className="font-medium">{user.fullName}</p>
              <p className="text-xs text-brand-primary">{getRoleLabel(user.role)}</p>
            </div>
            <Button variant="outline" onClick={logout} aria-label="Salir">
              <LogOut className="h-4 w-4" />
              Salir
            </Button>
          </div>
        </header>
        <main className="flex-1 p-6">{children}</main>
      </div>
    </div>
  );
}
