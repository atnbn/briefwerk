import { useEffect, useState } from "react";
import { getCases, getMessages, saveAssignment } from "../services/messageService";
import type { Message } from "../types/Message";
import type { CaseFile } from "../types/CaseFile";

export function useMessages() {
  const [messages, setMessages] = useState<Message[]>([]);
  const [cases, setCases] = useState<CaseFile[] | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [saving, setSaving] = useState(false);
  const [notice, setNotice] = useState("");
  const [saveError, setSaveError] = useState("");

  useEffect(() => {
    const controller = new AbortController();
    const { signal } = controller;
    getMessages(signal)
      .then(data => { if (!signal.aborted) setMessages(data); })
      .catch(() => { if (!signal.aborted) setError("Posteingang nicht erreichbar."); })
      .finally(() => { if (!signal.aborted) setLoading(false); });
    getCases(signal)
      .then(data => { if (!signal.aborted) setCases(data); })
      .catch(() => { if (!signal.aborted) setCases([]); });
    return () => controller.abort();
  }, []);

  async function save(message: Message, next: string | null) {
    if (saving || next === message.caseNumber) return;
    if (!next && !window.confirm("Zuordnung entfernen? Nachricht und Vorgang bleiben erhalten.")) return;
    setSaving(true);
    setSaveError("");
    setNotice("");
    try {
      const method = !next ? "DELETE" : message.caseNumber ? "PATCH" : "POST";
      await saveAssignment(message.id, method, next ?? undefined);
      setMessages(items => items.map(item =>
        item.id === message.id ? { ...item, caseNumber: next } : item
      ));
      setNotice("Nachricht #" + message.id + (next ? " zugeordnet zu " + next + "." : " · Zuordnung entfernt."));
    } catch (e) {
      setSaveError("Nachricht #" + message.id + " · " + (e instanceof Error ? e.message : "Speichern fehlgeschlagen."));
    } finally {
      setSaving(false);
    }
  }

  return { messages, cases, loading, error, save, saving, notice, saveError };
}
