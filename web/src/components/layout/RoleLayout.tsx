"use client";

import React, { useEffect } from "react";
import Link from "next/link";
import { usePathname, useRouter } from "next/navigation";
import { LogOut, Menu } from "lucide-react";
import { useState } from "react";
import { useAuth } from "@/lib/authContext";
import { getRoleHomePath, getRoleLabel } from "@/lib/formatters";
import { describePeriodo, usePeriodoActual } from "@/lib/usePeriodoActual";
import type { RolUsuario } from "@/lib/types";
import { cn } from "@/lib/utils";
import { Button } from "@/components/ui/button";

interface NavItem {
  label: string;
  href: string;
}

/**
 * Menú lateral por rol (GUI 3.2). Solo contiene rutas de entrada reales y navegables sin parámetros.
 * Las pantallas con `[id]` (P-03..P-07, P-09, P-10, P-13) se alcanzan desde su pantalla de entrada
 * (programas, convocatorias, casos, becas) y nunca se enlazan con ids inventados.
 * Ningún rol ve enlaces de otro perfil (RNF-07 / RNF-11).
 */
function buildNavItems(role: RolUsuario, miBecaId?: string | null): NavItem[] {
  switch (role) {
    case "CoordinadorDePrograma":
      return [{ label: "Programas y Saldos", href: "/coordinador/programas" }];
    case "Postulante": {
      const items: NavItem[] = [
        { label: "Convocatorias Vigentes", href: "/postulante/convocatorias" },
      ];
      // P-10 solo es visible si el postulante posee oferta/beca activa (GUI 3.2).
      if (miBecaId) {
        items.push({
          label: "Mi Beca y Pagos",
          href: `/postulante/mi-beca/${encodeURIComponent(miBecaId)}`,
        });
      }
      return items;
    }
    case "Evaluador":
      return [{ label: "Mis Casos Asignados", href: "/evaluador/casos" }];
    case "AdministradorFinanciero":
      return [{ label: "Programas y Saldos", href: "/finanzas/programas" }];
    case "DireccionFundacion":
      return [{ label: "Auditoría Inmutable", href: "/direccion/auditoria" }];
  }
}

const ROLE_PREFIX: Record<RolUsuario, string> = {
  CoordinadorDePrograma: "/coordinador",
  Postulante: "/postulante",
  Evaluador: "/evaluador",
  AdministradorFinanciero: "/finanzas",
  DireccionFundacion: "/direccion",
};

/** Coincidencia exacta o por segmento: "/evaluador" y "/evaluador/casos" sí; "/evaluadorX" no. */
export function isUnderPrefix(pathname: string, prefix: string): boolean {
  return pathname === prefix || pathname.startsWith(`${prefix}/`);
}

interface RoleLayoutProps {
  children: React.ReactNode;
  /** Id de la beca/oferta vigente del postulante; sin él, "Mi Beca y Pagos" permanece oculto. */
  miBecaId?: string | null;
}

export function RoleLayout({ children, miBecaId = null }: RoleLayoutProps) {
  const { user, isAuthenticated, isLoading, logout } = useAuth();
  const router = useRouter();
  const pathname = usePathname();
  const [collapsed, setCollapsed] = useState(false);
  const periodo = usePeriodoActual(isAuthenticated && !!user);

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
  if (!isUnderPrefix(pathname, ROLE_PREFIX[user.role])) {
    return (
      <div
        data-role={user.role}
        className="flex min-h-screen flex-col items-center justify-center gap-3 p-6 text-center"
      >
        <h1 className="text-xl font-semibold text-[var(--status-danger-fg)]">Acceso denegado</h1>
        <p className="text-sm text-muted-foreground">
          Tu perfil no tiene permiso para ver esta sección.
        </p>
        <Button onClick={() => router.replace(getRoleHomePath(user.role))}>Volver a mi espacio</Button>
      </div>
    );
  }

  const items = buildNavItems(user.role, miBecaId);

  return (
    <div data-role={user.role} className="flex min-h-screen bg-canvas">
      <aside
        className={cn(
          "flex shrink-0 flex-col border-r border-border bg-surface transition-all",
          collapsed ? "w-16" : "w-64"
        )}
      >
        <div className="flex h-14 items-center gap-2 bg-role-accent px-4 text-white">
          <button
            type="button"
            aria-label="Alternar menú lateral"
            onClick={() => setCollapsed((c) => !c)}
            className="rounded p-1 hover:bg-black/15 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-white"
          >
            <Menu className="h-5 w-5" />
          </button>
          {collapsed ? null : <span className="font-semibold">ASCENSO</span>}
        </div>
        <nav aria-label="Navegación principal" className={cn("flex-1 p-2", collapsed && "hidden")}>
          <ul className="space-y-1">
            {items.map((item) => {
              const active = isUnderPrefix(pathname, item.href);
              return (
                <li key={item.href}>
                  <Link
                    href={item.href}
                    aria-current={active ? "page" : undefined}
                    className={cn(
                      "block rounded-md px-3 py-2 text-sm",
                      active
                        ? "bg-role-subtle font-medium text-role-accent"
                        : "text-foreground hover:bg-role-subtle"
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
            Periodo activo{" "}
            <strong className="tabular-nums text-foreground">{describePeriodo(periodo)}</strong>
          </span>
          <div className="flex items-center gap-3">
            <div className="text-right text-sm leading-tight">
              <p className="font-medium">{user.fullName}</p>
              <p className="text-xs text-role-accent">{getRoleLabel(user.role)}</p>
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
