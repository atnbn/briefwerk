import { useEffect, useState } from "react";
import { getMessageSuggestion } from "../services/messageService";
import type { CaseFile } from "../types/CaseFile";

// Each keyed detail view owns one independent suggestion request.
export function useSuggestion(id: number) {
  const [suggestion, setSuggestion] = useState<CaseFile | null>();
  const [error, setError] = useState(false);
  useEffect(() => {
    const controller = new AbortController();
    const { signal } = controller;
    getMessageSuggestion(id, signal)
      .then(data => { if (!signal.aborted) setSuggestion(data.suggestedCase); })
      .catch(() => { if (!signal.aborted) setError(true); });
    return () => controller.abort();
  }, [id]);
  return { suggestion, error };
}
