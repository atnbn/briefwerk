import { render, screen, within } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { InboxPage } from "./InboxPage";
import * as api from "../services/messageService";
import type { Message } from "../types/Message";

vi.mock("../services/messageService");

const messages: Message[] = [
  { id: 1, text: "Mein Aktenzeichen ist DEMO-1042.", caseNumber: null },
  { id: 2, text: "Bitte rufen Sie mich zurück.", caseNumber: null },
  { id: 4, text: "Zu DEMO-3102 benötige ich mehr Zeit.", caseNumber: "DEMO-3102" },
];

const cases = [
  { number: "DEMO-1042", title: "Zahlungsanfrage" },
  { number: "DEMO-2057", title: "Bitte um Rückruf" },
  { number: "DEMO-3102", title: "Fristverlängerung" },
];

beforeEach(() => {
  vi.mocked(api.getMessages).mockResolvedValue(messages);
  vi.mocked(api.getCases).mockResolvedValue(cases);
  vi.mocked(api.getMessageSuggestion).mockImplementation(async id => ({
    messageId: id,
    suggestedCase: id === 1 ? cases[0] : null,
  }));
  vi.mocked(api.saveAssignment).mockResolvedValue(null);
});

async function renderInbox() {
  render(<InboxPage />);
  return screen.findByRole("list");
}

describe("InboxPage", () => {
  it("zeigt alle Nachrichten mit ihrem Zuordnungsstatus", async () => {
    const list = await renderInbox();

    expect(within(list).getAllByRole("listitem")).toHaveLength(3);
    expect(within(list).getByText("Zugeordnet · DEMO-3102")).toBeInTheDocument();
    expect(screen.getByText("3 / 3")).toBeInTheDocument();
  });

  it("filtert nach offenen und zugeordneten Nachrichten", async () => {
    const user = userEvent.setup();
    const list = await renderInbox();

    await user.click(screen.getByRole("button", { name: "Offen" }));
    expect(within(list).getAllByRole("listitem")).toHaveLength(2);
    expect(screen.getByText("2 / 3")).toBeInTheDocument();

    await user.click(screen.getByRole("button", { name: "Zugeordnet" }));
    expect(within(list).getAllByRole("listitem")).toHaveLength(1);
  });

  it("durchsucht Text und gespeichertes Aktenzeichen", async () => {
    const user = userEvent.setup();
    const list = await renderInbox();

    await user.type(screen.getByRole("searchbox"), "demo-3102");

    expect(within(list).getAllByRole("listitem")).toHaveLength(1);
    expect(within(list).getByText(/Nachricht #4/)).toBeInTheDocument();
  });

  it("übernimmt den Vorschlag und aktualisiert den Status", async () => {
    const user = userEvent.setup();
    const list = await renderInbox();

    await user.click(await screen.findByRole("button", { name: "Vorschlag übernehmen" }));

    expect(api.saveAssignment).toHaveBeenCalledWith(1, "POST", "DEMO-1042");
    expect(await screen.findByText("Nachricht #1 zugeordnet zu DEMO-1042.")).toBeInTheDocument();
    expect(within(list).getByText("Zugeordnet · DEMO-1042")).toBeInTheDocument();
  });

  it("zeigt die Fehlermeldung der API, wenn das Speichern scheitert", async () => {
    vi.mocked(api.saveAssignment).mockRejectedValue(
      new Error("Nachricht 1 ist bereits einem Vorgang zugeordnet. Bitte Daten neu laden."),
    );
    const user = userEvent.setup();
    const list = await renderInbox();

    await user.click(await screen.findByRole("button", { name: "Vorschlag übernehmen" }));

    expect(await screen.findByRole("alert")).toHaveTextContent("bereits einem Vorgang zugeordnet");
    expect(within(list).queryByText("Zugeordnet · DEMO-1042")).not.toBeInTheDocument();
  });

  it("meldet, wenn der Posteingang nicht erreichbar ist", async () => {
    vi.mocked(api.getMessages).mockRejectedValue(new Error("offline"));

    render(<InboxPage />);

    expect(await screen.findByRole("alert")).toHaveTextContent("Posteingang nicht erreichbar.");
  });
});
