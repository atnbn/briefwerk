import { useState } from "react";
import { MessageList } from "../components/MessageList";
import { MessageDetail } from "../components/MessageDetail";
import { useMessages } from "../hooks/useMessages";

const filters = ["Alle", "Offen", "Zugeordnet"] as const;

export function InboxPage() {
  const { messages, cases, loading, error, save, saving, notice, saveError } = useMessages();
  const [id, select] = useState<number | null>(null);
  const [query, search] = useState("");
  const [filter, setFilter] = useState<typeof filters[number]>("Alle");
  const term = query.trim().toLowerCase();
  const visible = messages.filter(m => {
    const matches = m.text.toLowerCase().includes(term) || m.caseNumber?.toLowerCase().includes(term);
    return matches && (filter === "Alle" || (filter === "Offen") === (m.caseNumber === null));
  });
  const index = Math.max(0, visible.findIndex(m => m.id === id));
  const active = visible[index];

  return <>
    <header><div><i>✉</i> Briefwerk <small>Demo</small></div></header>
    <main>
      <h1>Posteingang</h1>
      {loading ? <p>Nachrichten werden geladen …</p> : error ?
        <p role="alert">{error} <button onClick={() => location.reload()}>Erneut versuchen</button></p> :
        <div className="split">
          <aside>
            <h2>Nachrichten <small>{visible.length} / {messages.length}</small></h2>
            <input type="search" aria-label="Nachrichten durchsuchen" placeholder="Text oder Aktenzeichen …"
              value={query} onChange={e => {search(e.target.value); select(null);}} />
            <div className="filters" role="group" aria-label="Zuordnungsstatus">
              {filters.map(f => <button key={f} aria-pressed={filter === f}
                onClick={() => {setFilter(f); select(null);}}>{f}</button>)}
            </div>
            <MessageList messages={visible} selectedMessageId={active?.id ?? null} onSelect={select} />
          </aside>
          <article>
            <div role="status">{saving ? "Wird gespeichert …" : notice}</div>
            {saveError && <p role="alert">{saveError} <button onClick={() => location.reload()}>Neu laden</button></p>}
            {active ? <>
              <nav aria-label="Nachricht wechseln">
                <strong>Nachricht #{active.id}</strong>
                <span>{index + 1} von {visible.length}</span>
                <button aria-label="Vorherige Nachricht" disabled={!index} onClick={() => select(visible[index-1].id)}>←</button>
                <button aria-label="Nächste Nachricht" disabled={index === visible.length-1} onClick={() => select(visible[index+1].id)}>→</button>
              </nav>
              <MessageDetail key={active.id} message={active} cases={cases} saving={saving} save={save} />
            </> : <p>{messages.length ? "Keine Treffer. Ändere die Suche oder den Filter." : "Keine Nachrichten vorhanden."}</p>}
          </article>
        </div>}
    </main>
  </>;
}
