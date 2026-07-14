# Candidate Entity List — FleetLink (Draft for Architect/BA Confirmation)

Source: `docs/FSD-FleetLink.md` §3–5. This is a draft per FSD line 39: *"a draft for the architect to
confirm."* Not a final design — no schema/migrations generated from this yet.

---

### 1. Depot
| Attribute | Type | Notes |
|---|---|---|
| `Id` | Guid/uuid | PK |
| `Code` | string | unique, e.g. `DEP-LDN` |
| `Name` | string | |
| `City` | string | |

**Relationships:** Depot 1—* Vehicle; Depot 1—* Driver

---

### 2. Vehicle
| Attribute | Type | Notes |
|---|---|---|
| `Id` | Guid/uuid | PK |
| `Registration` | string | unique |
| `Make`, `Model`, `Year` | string, string, int | |
| `DepotId` | FK → Depot | required, exactly one depot |
| `OdometerKm` | int | ≥ 0, monotonic (rule 12) |
| `Status` | enum | `Active`, `InMaintenance`, `Retired` |

**Relationships:** Vehicle *—1 Depot; Vehicle 1—* WorkOrder

---

### 3. Driver
| Attribute | Type | Notes |
|---|---|---|
| `Id` | Guid/uuid | PK |
| `Name` | string | |
| `LicenceNumber` | string | unique |
| `DepotId` | FK → Depot | |
| `Status` | enum | `Active`, `Inactive` |

**Relationships:** Driver *—1 Depot; Driver 1—* WorkOrder (optional assignment, `AssignedDriverId`
nullable)

---

### 4. Part
| Attribute | Type | Notes |
|---|---|---|
| `Id` | Guid/uuid | PK |
| `PartNumber` | string | unique |
| `Name` | string | |
| `UnitCost` | decimal | ≥ 0 |
| `QuantityInStock` | int | ≥ 0, decremented on WorkOrderPart save (rule 8) |

**Relationships:** Part 1—* WorkOrderPart

---

### 5. WorkOrder
| Attribute | Type | Notes |
|---|---|---|
| `Id` | Guid/uuid | PK |
| `VehicleId` | FK → Vehicle | required |
| `Title`, `Description` | string, string | |
| `Type` | enum | `Scheduled`, `Inspection`, `Breakdown` |
| `Priority` | enum | `Low`, `Medium`, `High`, `Critical` |
| `Status` | enum | `Open`, `InProgress`, `OnHold`, `Completed`, `Cancelled` — state machine (rule 10) |
| `OpenedDate`, `DueDate`, `CompletedDate` | date, date, date? | `CompletedDate` nullable until Completed |
| `AssignedDriverId` | FK → Driver, nullable | required at completion unless `Type = Inspection` (rule 9) |
| `LabourCost` | decimal | ≥ 0 |
| `PartsCost` (derived) | decimal | Σ(WorkOrderPart.Quantity × Part.UnitCost) |
| `TotalCost` (derived) | decimal | LabourCost + PartsCost; frozen on completion (rule 11) |

**Relationships:** WorkOrder *—1 Vehicle; WorkOrder *—1 Driver (optional); WorkOrder 1—* WorkOrderPart

---

### 6. WorkOrderPart (line item / associative entity)
| Attribute | Type | Notes |
|---|---|---|
| `WorkOrderId` | FK → WorkOrder | composite PK candidate |
| `PartId` | FK → Part | composite PK candidate |
| `Quantity` | int | ≥ 1 |

**Relationships:** resolves WorkOrder *—* Part

---

## Flagged: things inferred beyond the literal FSD text

1. **WorkOrderPart's own `Id`/PK shape.** The FSD lists only `WorkOrderId`, `PartId`, `Quantity` — no
   `Id`. Assumed a composite key `(WorkOrderId, PartId)`, but the FSD doesn't state whether a work
   order can have **two separate lines for the same part** (e.g. added at different times). If yes, a
   composite PK is wrong and it needs its own surrogate `Id`. **Needs architect decision.**
2. **`DepotId` nullability on Vehicle/Driver.** The FSD says "a vehicle belongs to exactly one depot" —
   treated `DepotId` as required (non-nullable) on both Vehicle and Driver. Not explicitly restated for
   Driver, but relationship section (§4) implies the same 1—* pattern.
3. **No explicit primary/foreign key data types stated for the enums** — assumed these are stored as
   enums/lookup values, not free text. The FSD writes them as `(enum)` so this is low-risk, but whether
   they become a DB-level enum type, a check constraint, or a lookup table is an implementation choice
   not specified.
4. **Uniqueness enforcement** (`Code`, `Registration`, `LicenceNumber`, `PartNumber`) — FSD states
   "unique" in prose; carried that into the model as unique constraints, which seems safe but is
   technically an inference about DB enforcement vs. just business-rule uniqueness.
5. **Audit/timestamp columns** (`CreatedAt`, `UpdatedAt`, etc.) — **not in the FSD at all**. Not added,
   per instruction not to invent columns. Flagging in case the architect wants them as standard
   practice.

## Entities unsure about

- **No separate `User`/`Actor` entity.** §2 names four actors (Fleet Coordinator, Depot Manager,
  Maintenance Reviewer, System), but §9 explicitly puts auth/authorisation out of scope beyond "a
  stubbed actor." No User/Actor entity or audit trail of who performed each action has been modeled,
  since the FSD gives no attributes for one. Confirm this is deliberately deferred, not missed.
- **No explicit `Stock Transaction`/`Inventory Movement` entity**, even though rule 8 describes stock
  decrementing behavior. The FSD models this purely as a side effect of `WorkOrderPart` rather than a
  first-class ledger entity. If reporting later needs a stock movement history, this may need to be
  added — but nothing in the FSD asks for it today, so it was left out.
- **WorkOrderPart as a pure join table vs. an entity with its own identity** — see flag #1 above; this
  affects whether it's modeled as a many-to-many resolver or a first-class transactional record.

---

*Draft only — for architect/BA confirmation before Module 2.C proceeds to actual data model
generation.*
