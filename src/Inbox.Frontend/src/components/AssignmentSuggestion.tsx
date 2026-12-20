import type { CaseFile } from "../types/CaseFile";

type Props = { suggestion: CaseFile | null; current: string | null; apply: () => void };

export function AssignmentSuggestion({ suggestion, current, apply }: Props) {
  if (!suggestion) return <p>Kein passendes Aktenzeichen im Text gefunden.</p>;
  return <section className="suggestion">
    <strong>✧ Vorschlag aus dem Nachrichtentext</strong>
    <p>{suggestion.number} · {suggestion.title}</p>
    {current === suggestion.number ? "Bereits zugeordnet" :
      <button onClick={apply}>{current ? "Zuordnung durch Vorschlag ersetzen" : "Vorschlag übernehmen"}</button>}
  </section>;
}
