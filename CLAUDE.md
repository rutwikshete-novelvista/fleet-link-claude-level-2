# CLAUDE.md — FleetLink (shared project standards)

**Every Claude Code session on this repository reads this file first.** It is the shared instruction
set that keeps generated code consistent across people, tracks and days. In Module 2.F you will grow
it into a full standards-enforcement instrument; today it already sets the baseline.

## What this project is

FleetLink — a fleet & field-service work-order system. The functional spec in
[`docs/FSD-FleetLink.md`](docs/FSD-FleetLink.md) is the **source of truth**. Read it before generating
anything. Do not invent entities, columns or rules that the FSD does not state; if something is
ambiguous, ask rather than assume.

## Confirmed decisions

Before generating schema, API, or UI code, read the **latest confirmed** artifacts below — not the
FSD's §3 entity draft directly — since a confirmed version may have amended it:

- [`day1/ADR-001-build-approach.md`](day1/ADR-001-build-approach.md) — build approach decision
- [`day1/entities-draft.md`](day1/entities-draft.md) — candidate entity list (draft until the architect
  and BA sign off; check its own status before trusting it as final)

If no confirmed entity list exists yet for a session, stop and ask rather than falling back to the
FSD's draft §3 unmodified.

### Open questions — ask, don't default

These are flagged but unresolved as of the current entity draft. Do not silently pick an answer by
generating code; stop and ask if a task touches one:

- **WorkOrderPart primary key** — composite key `(WorkOrderId, PartId)` vs. a surrogate `Id` (depends on
  whether a work order can have two separate lines for the same part).
- **User/Actor entity** — no `User`/`Actor` entity or audit trail is modeled; §9 defers auth beyond a
  stubbed actor. Confirm before adding one.
- **Stock ledger** — no `StockTransaction`/inventory movement entity exists; stock changes are a side
  effect of `WorkOrderPart` only. Confirm before adding one for reporting.

## Guardrails (non-negotiable)

- **Sandbox only.** In-memory / sample data only. **No real client data, no PII, no secrets, no
  connection strings** in code, comments, commits or prompts.
- All sample data (names, registrations, licences) is **fictional and clearly labelled**.
- Existing controls remain in force: peer review, branch discipline, SAST/DAST, pipelines. Generate
  code that fits inside that practice.

## How we work

- **Database-first for FleetLink.** The data model is designed deliberately from the FSD before the
  API is generated. See [`docs/build-sequence.md`](docs/build-sequence.md).
- **Human checkpoints are not skipped.** Claude drafts and accelerates; a human reviews and confirms at
  each step. Architecture decisions stay with the architect.
- **Branch per day.** See [`BRANCHING.md`](BRANCHING.md). Review every diff before committing.

## Conventions (both tracks)

- Layer the code: presentation (controllers/routes) → service (business rules) → repository/data.
  Keep business rules in the service layer, never in controllers/routes.
- Use DTOs at the API boundary; never expose internal models directly.
- Validate on the way in; return the FSD's status codes (`400` bad input, `404` missing, `409` rule
  violation, `201` created).
- Keep cross-cutting concerns — validation, error handling, logging — consistent and centralised, not
  copy-pasted per endpoint.
- Names match the FSD exactly (`WorkOrder`, `Depot`, `OdometerKm`, …) so both tracks and all people
  stay aligned.
- **Rule traceability.** Every business-rule method in the service layer must reference its FSD rule
  number in a comment or commit message (e.g. `// FSD rule 6 — critical SLA`). Do not implement a rule
  not listed in FSD §5, and do not split one FSD rule across multiple untraceable methods.
- **Track parity.** When generating a layer for one track, generate the equivalent for the other track
  in the same session, or explicitly flag that it's deferred. Entity names, enum values, and status
  codes must be identical across `dotnet/` and `javascript/`.

## Track-specific standards

- .NET: see [`dotnet/CLAUDE.md`](dotnet/CLAUDE.md)
- JavaScript: see [`javascript/CLAUDE.md`](javascript/CLAUDE.md)

## When you generate

1. Restate what you are about to build and which FSD rules it covers.
2. Generate the smallest reviewable slice — **one entity, one rule, or one endpoint per generation**,
   never a full layer in one shot (e.g. not "generate the whole service layer"). If a request implies
   more than one slice, generate the first and stop for review.
3. Show how to run/verify it.
4. Stop at the checkpoint for human review before moving on.
