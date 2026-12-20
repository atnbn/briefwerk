import { useState } from "react";
import { MessageList } from "../components/MessageList";
import { MessageDetail } from "../components/MessageDetail";
import { useMessages } from "../hooks/useMessages";

export function InboxPage() {
  const { messages, loading, error } = useMessages();
  const [id, select] = useState<number | null>(null);
  const [query, search] = useState("");
  const visible = messages.filter(m => m.text.toLowerCase().includes(query.trim().toLowerCase()));
  const index = Math.max(0, visible.findIndex(m => m.id === id));
  const active = visible[index];

  return <>
    <header><div><i>✉</i> Briefwerk <small>Demo</small></div></header>
    <main>
      <h1>Posteingang</h1>
      {loading ? <p>Nachrichten werden geladen …</p> : error ?
        <p role="alert">Posteingang nicht erreichbar. <button onClick={() => location.reload()}>Erneut versuchen</button></p> :
        <div className="split">
          <aside>
            <h2>Nachrichten <small>{visible.length}</small></h2>
            <input type="search" aria-label="Nachrichten durchsuchen" placeholder="Nachrichten durchsuchen …"
              value={query} onChange={e => {search(e.target.value); select(null);}} />
            <MessageList messages={visible} selectedMessageId={active?.id ?? null} onSelect={select} />
          </aside>
          <article>
            {active ? <>
              <nav aria-label="Nachricht wechseln">
                <strong>Nachricht #{active.id}</strong>
                <span>{index + 1} von {visible.length}</span>
                <button aria-label="Vorherige Nachricht" disabled={!index} onClick={() => select(visible[index-1].id)}>←</button>
                <button aria-label="Nächste Nachricht" disabled={index === visible.length-1} onClick={() => select(visible[index+1].id)}>→</button>
              </nav>
              <MessageDetail key={active.id} message={active} />
            </> : <p>{query ? "Keine Treffer. Versuche einen anderen Suchbegriff." : "Keine Nachrichten vorhanden."}</p>}
          </article>
        </div>}
    </main>
  </>;
}
