import test from "node:test";
import assert from "node:assert/strict";

const base = "http://127.0.0.1:5138";
const assignment = "/messages/2/assignment";
const first = "DEMO-1042";
const second = "DEMO-2057";

async function send(path, method = "GET", caseNumber) {
  return fetch(base + path, {
    method,
    signal: AbortSignal.timeout(10000),
    headers: caseNumber === undefined ? {} : { "Content-Type": "application/json" },
    body: caseNumber === undefined ? undefined : JSON.stringify({ caseNumber }),
  });
}

// Prüft den Status und liefert den JSON-Körper. Jeder Fehler muss ProblemDetails sein.
async function request(path, status = 200, method = "GET", caseNumber) {
  const response = await send(path, method, caseNumber);
  const body = await response.text();
  assert.equal(response.status, status, method + " " + path + " " + body);
  if (status === 204) return assert.equal(body, "");
  if (status >= 400) {
    assert.match(response.headers.get("content-type"), /application\/problem\+json/, method + " " + path);
    const problem = JSON.parse(body);
    assert.equal(problem.status, status);
    assert.ok(problem.title, method + " " + path + " ohne title");
    return problem;
  }
  return JSON.parse(body);
}

test("Seed data and assignment status agree", async () => {
  const messages = await request("/messages");
  assert.equal(messages.length, 18);
  assert.equal(await request("/messages/count"), messages.length);
  assert.equal((await request("/cases")).length, 18);
  assert.equal(messages.filter(m => m.caseNumber).length, 7);
  assert.equal(messages.find(m => m.id === 4).caseNumber, "DEMO-3102");
  assert.equal((await request("/messages/4")).caseNumber, "DEMO-3102");
});

test("Suggestions distinguish missing messages, unknown references and matches", async () => {
  assert.equal((await request("/messages/1/suggestion")).suggestedCase.number, first);
  for (const id of [2, 17]) {
    assert.deepEqual(await request("/messages/" + id + "/suggestion"), { messageId: id, suggestedCase: null });
  }
  await request("/messages/9999/suggestion", 404);
  assert.equal((await request("/cases/match?messageText=Bezug%20DEMO-1042")).number, first);
  await request("/cases/match?messageText=Hallo", 404);
  await request("/cases/DEMO-9999", 404);
});

test("Invalid requests never create an assignment", async () => {
  await request(assignment, 404);
  for (const method of ["POST", "PATCH"]) {
    await request(assignment, 400, method, " ");
    await request(assignment, 404, method, "DEMO-9999");
    await request("/messages/9999/assignment", 404, method, first);
  }
  await request("/messages/9999/assignment", 404, "DELETE");
  await request(assignment, 404, "PATCH", first);
  await request(assignment, 404);
});

test("Errors explain what is missing", async () => {
  assert.equal((await request("/messages/9999", 404)).title, "Nachricht nicht gefunden");
  assert.equal((await request("/cases/DEMO-9999", 404)).title, "Vorgang nicht gefunden");
  assert.equal((await request(assignment, 404)).title, "Zuordnung nicht gefunden");
  assert.equal((await request(assignment, 404, "POST", "DEMO-9999")).title, "Vorgang nicht gefunden");
  assert.equal((await request(assignment, 400, "PATCH", " ")).title, "Aktenzeichen fehlt");
  await request("/gibt-es-nicht", 404);
});

test("Assignment lifecycle, conflict, failed update and idempotent deletion", async t => {
  await request(assignment, 404);
  const response = await send(assignment, "POST", first);
  t.after(() => request(assignment, 204, "DELETE"));
  assert.equal(response.status, 201);
  assert.match(response.headers.get("location"), /\/messages\/2\/assignment$/i);
  const created = await response.json();
  assert.deepEqual(created, { messageId: 2, caseNumber: first });
  await request(assignment, 409, "POST", second);
  await request(assignment, 404, "PATCH", "DEMO-9999");
  assert.deepEqual(await request(assignment), created);
  await request(assignment, 204, "PATCH", second);
  assert.equal((await request(assignment)).caseNumber, second);
  assert.equal((await request("/messages")).find(m => m.id === 2).caseNumber, second);
  await request(assignment, 204, "DELETE");
  await request(assignment, 204, "DELETE");
  await request(assignment, 404);
  assert.equal((await request("/messages/2")).caseNumber, null);
  assert.equal((await request("/cases/" + second)).number, second);
});
