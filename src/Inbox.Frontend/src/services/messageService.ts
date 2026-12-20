import type { Message } from "../types/Message";
import type { CaseFile } from "../types/CaseFile";
import type { MessageAssignment } from "../types/MessageAssignment";
import type { SuggestionResponse } from "../types/SuggestionResponse";

async function request(path: string, options: RequestInit, optional = false) {
  const res = await fetch('/api' + path, options);
  if (optional && res.status === 404) return null;
  if (res.status === 409) throw new Error("Bereits zugeordnet. Bitte Daten neu laden.");
  if (!res.ok) throw new Error("Anfrage fehlgeschlagen (HTTP " + res.status + ").");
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
export function getAssignment(id: number, signal: AbortSignal): Promise<MessageAssignment | null> {
  return request('/messages/' + id + '/assignment', { signal }, true);
}
export function saveAssignment(id: number, method: 'POST' | 'PATCH' | 'DELETE', caseNumber?: string) {
  return request('/messages/' + id + '/assignment', {
    method,
    headers: caseNumber ? { 'Content-Type': 'application/json' } : {},
    body: caseNumber ? JSON.stringify({ caseNumber }) : undefined,
  });
}
