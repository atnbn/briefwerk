import { useState } from "react";
import type { Message } from "../types/Message";
import type { CaseFile } from "../types/CaseFile";
import { useSuggestion } from "../hooks/useSuggestion";
import { AssignmentSuggestion } from "./AssignmentSuggestion";

type Props = {
  message: Message;
  cases: CaseFile[] | null;
  saving: boolean;
  save: (message: Message, next: string | null) => Promise<void>;
};

export function MessageDetail({message, cases, saving, save}: Props) {
  const { suggestion, error } = useSuggestion(message.id);
  const [choice, choose] = useState("");
  const current = message.caseNumber;
  const title = cases?.find(c => c.number === current)?.title;
  function submit(next: string | null) {
    choose("");
    void save(message, next);
  }
  return <>
    <p className="letter">{message.text}</p>
    <h2>Vorgangszuordnung</h2>
    <fieldset disabled={saving} aria-label="Vorgang verwalten">
      <div className="row">
        {current ? <>
          <strong className="status">✓ {current}{title && " · " + title}</strong>
          <button onClick={() => submit(null)}>Zuordnung entfernen</button>
        </> : <span>Offen · Noch kein Vorgang zugeordnet</span>}
      </div>
      {error ? <p role="alert">Vorschlag konnte nicht geladen werden.</p> :
        suggestion === undefined ? <p>Vorschlag wird gesucht …</p> :
        <AssignmentSuggestion suggestion={suggestion} current={current}
          apply={() => { if (suggestion) submit(suggestion.number); }} />}
      {!cases ? <p>Vorgänge werden geladen …</p> : !cases.length ?
        <p>Keine Vorgänge verfügbar. <button onClick={() => location.reload()}>Neu laden</button></p> : <>
          <label htmlFor="case">Vorgang manuell auswählen</label>
          <div className="row">
            <select id="case" value={choice} onChange={e => choose(e.target.value)}>
              <option value="">Aktenzeichen wählen …</option>
              {cases.map(c => <option key={c.number} disabled={current === c.number} value={c.number}>
                {c.number} · {c.title}
              </option>)}
            </select>
            <button className="primary" disabled={!choice} onClick={() => submit(choice)}>{current ? "Ändern" : "Zuordnen"}</button>
          </div>
        </>}
    </fieldset>
  </>;
}
