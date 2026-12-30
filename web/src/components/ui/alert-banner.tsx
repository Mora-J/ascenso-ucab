import * as React from "react";
import { cn } from "@/lib/utils";
import type { ApiError } from "@/lib/apiClient";

export type AlertTone = "info" | "danger" | "conflict" | "warning";

const tones: Record<AlertTone, string> = {
  info: "bg-[var(--status-info-bg)] text-[var(--status-info-fg)]",
  danger: "bg-[var(--status-danger-bg)] text-[var(--status-danger-fg)]",
  conflict: "bg-[var(--status-conflict-bg)] text-[var(--status-conflict-fg)]",
  warning: "bg-[var(--status-warning-bg)] text-[var(--status-warning-fg)]",
};

export interface AlertBannerProps extends React.HTMLAttributes<HTMLDivElement> {
  tone?: AlertTone;
  title?: string;
}

export function AlertBanner({ tone = "info", title, className, children, ...props }: AlertBannerProps) {
  return (
    <div
      role={tone === "info" ? "status" : "alert"}
      className={cn("rounded-md border border-current/20 px-4 py-3 text-sm", tones[tone], className)}
      {...props}
    >
      {title ? <p className="font-semibold">{title}</p> : null}
      <div>{children}</div>
    </div>
  );
}

/** Tono estándar GUI 3.3: 409 → naranja (conflicto xmin); resto → rojo. */
export function toneForStatus(status: number): AlertTone {
  return status === 409 ? "conflict" : "danger";
}

/** Presenta `detail` y `errors` por campo de un ProblemDetails (RFC 7807). */
export function ProblemAlert({ error }: { error: ApiError }) {
  const fieldErrors = Object.entries(error.errors ?? {});
  return (
    <AlertBanner tone={toneForStatus(error.status)} title={error.title}>
      <p>{error.detail}</p>
      {fieldErrors.length > 0 ? (
        <ul className="mt-1 list-disc pl-5">
          {fieldErrors.map(([field, messages]) => (
            <li key={field}>
              <span className="font-medium">{field}:</span> {messages.join(" ")}
            </li>
          ))}
        </ul>
      ) : null}
    </AlertBanner>
  );
}
