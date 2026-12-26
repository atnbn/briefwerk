// Fehlerformat der API nach RFC 9457 (application/problem+json)
export interface ProblemDetails {
  type?: string;
  title?: string;
  status?: number;
  detail?: string;
}
