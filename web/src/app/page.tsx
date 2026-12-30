"use client";

import { useEffect } from "react";
import { useRouter } from "next/navigation";
import { useAuth } from "@/lib/authContext";
import { getRoleHomePath } from "@/lib/formatters";

/** Punto de entrada: redirige al login o al workspace inicial del rol (GUI 3.2). */
export default function HomePage() {
  const { user, isAuthenticated, isLoading } = useAuth();
  const router = useRouter();

  useEffect(() => {
    if (isLoading) return;
    router.replace(isAuthenticated && user ? getRoleHomePath(user.role) : "/login");
  }, [isLoading, isAuthenticated, user, router]);

  return (
    <div className="flex min-h-screen items-center justify-center text-sm text-muted-foreground">
      Cargando...
    </div>
  );
}
