import { useState } from "react";
import type { Message } from "../types/Message";
import { useAssignment } from "../hooks/useAssignment";
import { AssignmentSuggestion } from "./AssignmentSuggestion";

export function MessageDetail({message}: {message: Message}) {
  const {detail, saving, error, notice, save} = useAssignment(message.id);
  const [choice, choose] = useState("");
  const current = detail?.current;
  const title = detail?.cases.find(c => c.number === current)?.title;
  function submit(next: string | null) {
    choose("");
    void save(next);
  }
  return <>
    <p className="letter">{message.text}</p>
    <h2>Vorgangszuordnung</h2>
    {error && <p role="alert">{error} <button onClick={() => location.reload()}>Neu laden</button></p>}
    {!detail && !error && <p>Vorgänge werden geladen …</p>}
    {detail && <fieldset disabled={saving} aria-label="Vorgang verwalten">
      <div className="row">
        {current ? <>
          <strong className="status">✓ {current} · {title}</strong>
          <button onClick={() => submit(null)}>Zuordnung entfernen</button>
        </> : <span>Offen · Noch kein Vorgang zugeordnet</span>}
      </div>
      <AssignmentSuggestion suggestion={detail.suggestion} current={detail.current}
        apply={() => {if (detail.suggestion) submit(detail.suggestion.number);}} />
      <label htmlFor="case">Vorgang manuell auswählen</label>
      <div className="row">
        <select id="case" value={choice} onChange={e => choose(e.target.value)}>
          <option value="">Aktenzeichen wählen …</option>
          {detail.cases.map(c => <option key={c.number} disabled={current === c.number} value={c.number}>
            {c.number} · {c.title}
          </option>)}
        </select>
        <button className="primary" disabled={!choice} onClick={() => submit(choice)}>{current ? "Ändern" : "Zuordnen"}</button>
      </div>
      <div role="status">{saving ? "Wird gespeichert …" : notice}</div>
    </fieldset>}
  </>;
}
