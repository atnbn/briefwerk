import type { Message } from "../types/Message";
import type { CaseFile } from "../types/CaseFile";
import type { SuggestionResponse } from "../types/SuggestionResponse";
import type { ProblemDetails } from "../types/ProblemDetails";

// Liest die Fehlermeldung aus der ProblemDetails-Antwort der API.
async function errorMessage(res: Response) {
  const fallback = "Anfrage fehlgeschlagen (HTTP " + res.status + ").";
  if (!res.headers.get("Content-Type")?.includes("application/problem+json")) return fallback;
  const problem: ProblemDetails = await res.json().catch(() => ({}));
  const text = problem.detail ?? problem.title ?? fallback;
  return res.status === 409 ? text + " Bitte Daten neu laden." : text;
}

async function request(path: string, options: RequestInit) {
  const res = await fetch('/api' + path, options);
  if (!res.ok) throw new Error(await errorMessage(res));
  return res.status === 204 ? null : res.json();
}

export function getMessages(signal?: AbortSignal): Promise<Message[]> {
  return request('/messages', { signal });
}
export function getCases(signal: AbortSignal): Promise<CaseFile[]> {
  return request('/cases', { signal });
}
export function getMessageSuggestion(id: number, signal: AbortSignal): Promise<SuggestionResponse> {
  return request('/messages/' + id + '/suggestion', { signal });
}
export function saveAssignment(id: number, method: 'POST' | 'PATCH' | 'DELETE', caseNumber?: string) {
  return request('/messages/' + id + '/assignment', {
    method,
    headers: caseNumber ? { 'Content-Type': 'application/json' } : {},
    body: caseNumber ? JSON.stringify({ caseNumber }) : undefined,
  });
}
