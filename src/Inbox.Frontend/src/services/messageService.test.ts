import { describe, expect, it, vi } from "vitest";
import { getMessages, saveAssignment } from "./messageService";

function respond(status: number, body?: unknown, contentType = "application/json") {
  const response = new Response(body === undefined ? null : JSON.stringify(body), {
    status,
    headers: body === undefined ? {} : { "Content-Type": contentType },
  });
  const fetchMock = vi.fn().mockResolvedValue(response);
  vi.stubGlobal("fetch", fetchMock);
  return fetchMock;
}

describe("messageService", () => {
  it("ruft die API über den Vite-Proxy unter /api auf", async () => {
    const fetchMock = respond(200, []);

    await expect(getMessages()).resolves.toEqual([]);
    expect(fetchMock).toHaveBeenCalledWith("/api/messages", expect.anything());
  });

  it("sendet das Aktenzeichen als JSON", async () => {
    const fetchMock = respond(201, { messageId: 1, caseNumber: "DEMO-1042" });

    await saveAssignment(1, "POST", "DEMO-1042");

    const [url, options] = fetchMock.mock.calls[0];
    expect(url).toBe("/api/messages/1/assignment");
    expect(options).toMatchObject({ method: "POST", body: '{"caseNumber":"DEMO-1042"}' });
  });

  it("liefert null bei 204 No Content", async () => {
    respond(204);

    await expect(saveAssignment(1, "DELETE")).resolves.toBeNull();
  });

  it("zeigt die Fehlermeldung aus ProblemDetails", async () => {
    respond(
      404,
      { title: "Vorgang nicht gefunden", status: 404, detail: "Es gibt keinen Vorgang mit dem Aktenzeichen DEMO-9999." },
      "application/problem+json",
    );

    await expect(saveAssignment(1, "POST", "DEMO-9999")).rejects.toThrow(
      "Es gibt keinen Vorgang mit dem Aktenzeichen DEMO-9999.",
    );
  });

  it("empfiehlt bei 409 Conflict ein Neuladen", async () => {
    respond(
      409,
      { title: "Bereits zugeordnet", status: 409, detail: "Nachricht 1 ist bereits einem Vorgang zugeordnet." },
      "application/problem+json",
    );

    await expect(saveAssignment(1, "POST", "DEMO-1042")).rejects.toThrow(
      "Nachricht 1 ist bereits einem Vorgang zugeordnet. Bitte Daten neu laden.",
    );
  });

  it("fällt ohne ProblemDetails auf den HTTP-Status zurück", async () => {
    respond(502, "Bad Gateway", "text/plain");

    await expect(getMessages()).rejects.toThrow("Anfrage fehlgeschlagen (HTTP 502).");
  });
});
