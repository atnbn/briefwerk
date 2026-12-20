import { useEffect, useState } from "react";
import { getCases, getAssignment, getMessageSuggestion, saveAssignment } from "../services/messageService";
import type { CaseFile } from "../types/CaseFile";

type Detail = { cases: CaseFile[]; current: string | null; suggestion: CaseFile | null };

// MessageDetail is keyed by message ID. Each selection owns its request and state.
export function useAssignment(id: number) {
  const [detail, setDetail] = useState<Detail | null>(null);
  const [error, setError] = useState("");
  const [saving, setSaving] = useState(false);
  const [notice, setNotice] = useState("");

  useEffect(() => {
    const controller = new AbortController();
    const { signal } = controller;
    Promise.all([getCases(signal), getAssignment(id, signal), getMessageSuggestion(id, signal)])
      .then(([cases, assignment, suggestion]) => {
        if (!signal.aborted) setDetail({
          cases, current: assignment?.caseNumber ?? null, suggestion: suggestion.suggestCase
        });
      })
      .catch(() => {
        if (!signal.aborted) setError("Vorgänge konnten nicht geladen werden.");
      });
    return () => controller.abort();
  }, [id]);

  async function save(next: string | null) {
    if (!detail || saving || next === detail.current) return;
    if (!next && !window.confirm("Zuordnung entfernen? Nachricht und Vorgang bleiben erhalten.")) return;
    setSaving(true);
    setError("");
    setNotice("");
    try {
      await saveAssignment(id, !next ? "DELETE" : detail.current ? "PATCH" : "POST", next ?? undefined);
      setDetail({ ...detail, current: next });
      setNotice(next ? "Zuordnung gespeichert." : "Zuordnung entfernt.");
    } catch (e) {
      setError(e instanceof Error ? e.message : "Speichern fehlgeschlagen.");
    } finally {
      setSaving(false);
    }
  }
  return { detail, saving, error, notice, save };
}
