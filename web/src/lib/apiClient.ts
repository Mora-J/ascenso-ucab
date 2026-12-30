import type { ProblemDetails } from "./types";

const DEFAULT_API_URL = "http://localhost:5000/api/v1";

export function getApiBaseUrl(): string {
  const configured = process.env.NEXT_PUBLIC_API_URL;
  return (configured && configured.trim().length > 0 ? configured : DEFAULT_API_URL).replace(/\/+$/, "");
}

export class ApiError extends Error {
  public readonly status: number;
  public readonly title: string;
  public readonly detail: string;
  public readonly code?: string;
  public readonly traceId?: string;
  public readonly errors?: Record<string, string[]>;

  constructor(problem: ProblemDetails) {
    const detail = problem.detail ?? problem.title ?? "Error al comunicarse con el servidor.";
    super(detail);
    this.name = "ApiError";
    this.status = problem.status;
    this.title = problem.title ?? "Error";
    this.detail = detail;
    this.code = problem.code;
    this.traceId = problem.traceId;
    this.errors = problem.errors;
  }
}

type UnauthorizedHandler = () => void;

let unauthorizedHandler: UnauthorizedHandler | null = null;
let tokenProvider: (() => string | null) | null = null;

export function configureApiClient(options: {
  getToken: () => string | null;
  onUnauthorized?: UnauthorizedHandler;
}): void {
  tokenProvider = options.getToken;
  unauthorizedHandler = options.onUnauthorized ?? null;
}

export interface ApiRequestOptions {
  method?: "GET" | "POST" | "PUT" | "DELETE";
  body?: unknown;
  headers?: Record<string, string>;
  skipAuth?: boolean;
  skipUnauthorizedRedirect?: boolean;
  signal?: AbortSignal;
}

export async function apiRequest<T>(
  path: string,
  options: ApiRequestOptions = {}
): Promise<T> {
  const normalizedPath = path.startsWith("/") ? path : `/${path}`;
  const url = `${getApiBaseUrl()}${normalizedPath}`;

  const headers: Record<string, string> = {
    Accept: "application/json, application/problem+json",
    ...(options.headers ?? {}),
  };

  let body: BodyInit | undefined;
  if (options.body instanceof FormData) {
    body = options.body;
  } else if (options.body !== undefined) {
    headers["Content-Type"] = "application/json";
    body = JSON.stringify(options.body);
  }

  if (!options.skipAuth && tokenProvider) {
    const token = tokenProvider();
    if (token) {
      headers.Authorization = `Bearer ${token}`;
    }
  }

  let response: Response;
  try {
    response = await fetch(url, {
      method: options.method ?? "GET",
      headers,
      body,
      signal: options.signal,
    });
  } catch {
    throw new ApiError({
      status: 0,
      title: "Error de conexión",
      detail: "No se pudo conectar con el servidor de ASCENSO. Verifique que el backend esté en ejecución.",
      code: "NETWORK_ERROR",
    });
  }

  if (response.ok) {
    if (response.status === 204) {
      return undefined as T;
    }
    const contentType = response.headers.get("content-type") ?? "";
    if (contentType.includes("application/json")) {
      return (await response.json()) as T;
    }
    return undefined as T;
  }

  let problem: ProblemDetails = {
    status: response.status,
    title: "Error en la solicitud",
    detail: "No se pudo completar la operación solicitada.",
  };

  try {
    const parsed = (await response.json()) as Partial<ProblemDetails>;
    problem = {
      status: parsed.status ?? response.status,
      type: parsed.type,
      title: parsed.title ?? problem.title,
      detail: parsed.detail ?? problem.detail,
      instance: parsed.instance,
      code: parsed.code,
      traceId: parsed.traceId,
      errors: parsed.errors,
    };
  } catch {
    // Respuesta sin cuerpo JSON estructurado; se conserva fallback uniforme.
  }

  if (response.status === 401 && !options.skipUnauthorizedRedirect && unauthorizedHandler) {
    unauthorizedHandler();
  }

  throw new ApiError(problem);
}

export const apiClient = {
  get: <T>(path: string, options?: Omit<ApiRequestOptions, "method" | "body">) =>
    apiRequest<T>(path, { ...options, method: "GET" }),
  post: <T>(path: string, body?: unknown, options?: Omit<ApiRequestOptions, "method" | "body">) =>
    apiRequest<T>(path, { ...options, method: "POST", body }),
  put: <T>(path: string, body?: unknown, options?: Omit<ApiRequestOptions, "method" | "body">) =>
    apiRequest<T>(path, { ...options, method: "PUT", body }),
  delete: <T>(path: string, options?: Omit<ApiRequestOptions, "method" | "body">) =>
    apiRequest<T>(path, { ...options, method: "DELETE" }),
};
