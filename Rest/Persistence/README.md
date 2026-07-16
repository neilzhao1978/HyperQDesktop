# Persistence

A .NET Framework 4.0 data-access library (decompiled from `Persistence.dll`) for
the HyperQ ECG/stress-analysis products by B.S.P. Ltd. It persists a fixed set of
medical/ECG domain objects two ways:

- **XML** — self-describing element-per-object files (used by the Rest app's
  `StoreTests` to write the `_bsp` test files).
- **MySQL database** — one table per entity, with large numeric arrays offloaded
  to external "reference" blob files.

It is a hand-rolled mini-ORM: no external ORM, no attributes — mapping is declared
imperatively per entity and objects are (de)serialized through a string-keyed
`Hashtable` of values.

---

## Architecture

Every domain entity `Foo` exists as **three independent classes** in three
namespaces, bound only by matching field-name strings (not by inheritance or
references between them):

| Role | Namespace | Base class | Holds |
|---|---|---|---|
| **Domain object** `Foo` | `Persistence.DataObj` | `BaseDataObject` | the actual data (typed properties) |
| **DB adapter** `DBFoo` | `Persistence.DataObj.DB` | `DBDataObject` | table name + column map (`DBField` list); SQL engine |
| **XML adapter** `XmlFoo` | `Persistence.DataObj.Xml` | `XmlDataObject` | xml tag + element map; XML writer |

Two singleton **facades** drive everything and locate the adapters by reflection
(`<ns>.DB.DBFoo`, `<ns>.Xml.XmlFoo`), caching them:

- **`XmlLayer`** — object ⇄ `XmlWriter`/`XmlReader`.
- **`PersistenceLayer`** — object ⇄ MySQL (insert/update/delete/select/schema).

The adapter is a **stateless converter**, not a wrapper: the plain `DataObj` is
the sole data holder; `DBFoo`/`XmlFoo` are metadata + serialization strategies
that operate *on* a plain object via its `_keys`/`_values` bags.

```
        Persistence.DataObj.PatientInfo   (data)
                     │  _keys / _values (Hashtable)
        ┌────────────┴─────────────┐
   XmlPatientInfo              DBPatientInfo         (mapping only)
   (XmlDataObject)             (DBDataObject)
        │                           │
   XmlLayer  ──file──         PersistenceLayer ──MySQL──  + ReferenceAccess (blobs)
```

---

## Core classes

### `BaseDataObject` (abstract) — root of every entity
Universal identity/management fields present on all entities: `UniqueID` (`Guid`,
primary key), `ID`, `Created`, `Modified`, `Deleted`, `IsNew`. Backed by two bags:
`_keys` (column names) and `_values` (name → value `Hashtable`).

- Active-record helpers (delegate to the singletons): `bool Update()`,
  `bool Update(DBDataTransaction)`, `bool Delete()`, `bool Delete(DBDataTransaction)`,
  `bool Export(XmlWriter)`.
- `ArrayList GetKeys()` / `Hashtable GetValues()` — lazily call the overridable
  `UpdateKeys()` / `UpdateValues()`.
- A subclass **must** implement `abstract BaseDataObject CreateInstance()` (blank
  factory) and should override:
  - `UpdateKeys()` — add its field names to `_keys`.
  - `UpdateValues()` — push its typed properties into `_values`.
  - `UpdateProperties()` — pull `_values` back into its typed properties (skips
    `DBNull.Value`).

`TestBased : BaseDataObject` is an intermediate base adding a `TestID` foreign key;
all per-test data entities derive from it (with `DBTestBased` / `XmlTestBased`
counterparts).

### XML persistence
**`XmlLayer`** (singleton, `GetInstance()`; never touches the filesystem — the
caller owns the `XmlWriter`/`XmlReader`):
- `bool Export(BaseDataObject obj, XmlWriter w)` — resolves `XmlFoo` and calls its
  `WriteObject`.
- `bool ReadObject(XmlReader r, out BaseDataObject obj)` — reads the element's
  `type` attribute (the fully-qualified domain type, e.g.
  `Persistence.DataObj.PatientInfo`), instantiates it, fills `_values` from the
  child `<Field .../>` elements via `ParseString`, then calls `UpdateProperties()`.

**`XmlDataObject`** (base of `XmlFoo`): holds `_xmlTag`, `_typename`, and a
`List<DBField> _parameters` declared in the overridden `UpdateParameters()`.
`WriteObject`/`AppendObject` walk the parameters and emit one `<Field>` element per
value.

### DB persistence
**`PersistenceLayer`** (singleton, `GetInstance()`):
- `void Init()` — builds the blob store (`LocalReferenceAccess` for localhost,
  else `ServerReferenceAccess`).
- `bool Update(obj)` — **upsert**: `Insert` when `obj.IsNew`, else `UPDATE`.
  `bool Delete(obj)`; both have `DBDataTransaction` overloads.
- Query helpers (resolve `DBFoo` by `Type`):
  - `Find(Type, out ArrayList)` — all rows.
  - `Find(Type, string guid)` — by `UniqueId`.
  - `Find(Type, string field, object value)` and array/criteria overloads.
  - `Find(Type, SelectCriteria, out ArrayList)` — general form (loads blob refs).
  - `LightFind(...)` — same but skips loading blob arrays (metadata only, faster).
  - `CalcVal(Type, SelectCriteria, SelectFunc, out ArrayList)` — aggregate/scalar.
- `bool DeleteTest(string testID, DBDataTransaction)` — cascade-delete every
  `TestBased` row for a test across all classes in `ClassNameList`.
- `bool UpdateDatabaseSchema(ClassNameList)` — create/alter tables & indexes from
  each `DBFoo.GetFields()`.
- `CreateConnection()` / `CreateCommand()`; `ConnectionString`, `RefAccess`.

**`DBDataObject`** (base of `DBFoo`): the SQL engine. Holds `TableName` and
`List<DBField> _parameters`. `Insert`/`Update`/`Delete` build & run commands;
`Select(SelectCriteria, template, out ArrayList[, withReferences])` runs
`SELECT * FROM table <criteria>` and hydrates one object per row
(`CreateInstance()` → fill `_values` → `UpdateProperties()`). Reference fields are
offloaded to blob files via `RefAccess` and only their reference string is stored
in the column (with a sibling `<field>_ref` column).

**Providers** (`DatabaseProvider` abstract base):
- `MySqlConnectionNetDbProvider` — the one used (MySql.Data). Connection template:
  `server=IP;user id=root; password=…; database=DB;Min Pool Size=3; charset=utf8`.
- `MySqlOleDbProvider` — unused OLE DB alternative.

### Query building
- **`SelectCriteria`** — builds the `WHERE` / `ORDER BY` clause.
  - `enum Joins { none, and, or }`,
    `enum Operators { Equal, NotEqual, GreaterThan, LessThan, GreaterEqualThan, LessEqualThan, SortByDesc, SortByAsce }`.
  - `AddCriteria(field, op)` (value-less: null-check / sort),
    `AddCriteria(field, op, value)` (auto-`AND`),
    `AddCriteria(Joins, field, op, value)` (explicit join).
  - `ToString()` emits the SQL fragment; strings/`Guid` quoted, `DateTime`
    formatted, sort ops → `order by … asc/desc`.
- **`SelectFunc`** (abstract, `GetClause()`) — the projection for aggregate selects
  (e.g. `COUNT(*)`, `MAX(x)`). See `Persistence.SelectFuncType.SelectMax`.
- **`DBField`** — a column descriptor: `DBField(name, dbtype, isReference,
  indexKey, primaryKey, append, SaveType[, length])`.
  `enum SaveType { None, Float, Int, Double, Short }`. `IsReference == true` marks a
  large numeric array stored out-of-line as a blob.

### Transactions — `DBDataTransaction`
Batches `IDbCommand`s for atomic commit. `AddCommand(cmd, objRefs)` queues a command
plus obsolete blob references to purge on success; `Commit()` runs all commands in
one transaction (rolls back → throws `TransactionFailed`), then removes stale blobs.

### Reference (blob) storage — `ReferenceAccess`
Stores large numeric arrays outside the relational columns:
`SaveItem` / `LoadItem` / `UpdateItem` / `RemoveReference`.
- `LocalReferenceAccess` — raw little-endian binary files on local disk
  (`ReferenceFileNameGenerator` shards them into a numeric directory tree; filenames
  `<table>_<column>_<guid>.dat`). Uses `unsafe`/`Marshal.Copy` + `ByteArrayPool`.
- `ServerReferenceAccess` — blobs via MySQL stored functions
  (`blob_to_file` / `file_to_blob` / `remove_file`).
- Optional AES-CBC encryption gated behind the `ENCRYPT_REFERENCES` compile symbol
  (off in the shipped build).

### Helpers
- `ClassNameList` — `List<string> ClassList` of all persistable
  `Persistence.DataObj.*` type names (drives schema creation & cascade delete).
- `SaveLocalization` — `SAVED_CULTURE = en-GB` for stable, culture-invariant
  number/date formatting on save.
- `ByteArrayPool` — reusable byte-buffer pool for blob marshaling.

---

## Entity model

Every entity below has all three variants (`Foo` / `DBFoo` / `XmlFoo`) **except
`LeadResult`**, which has a plain object + `XmlLeadResult` but **no `DBLeadResult`**
— it is XML-only (a small value object nested in another entity's export).

**Patient / clinic / staff** (reference data, `BaseDataObject`)
- `PatientInfo` — demographics: `Id`, `FirstName`, `LastName`, `BirthDate`,
  `IsMale`, `Weight`, `Height`, `MedicalHistory`.
- `PhysicianInfo` — physician (`Id`, `Name`).
- `TechnicianInfo` — technician (`Id`, `Name`).
- `ClinicInfo` — clinic name/address + referring physician.
- `SiteInfo` — installation site (`SiteName`, `SiteAddress`, `StationId`).

**Test / analysis session metadata**
- `TestInfo` — stress-test session header + participant/setting foreign keys.
- `RestInfo` — rest-test session header (the rest analogue of `TestInfo`).
- `AnalysisTestInfo` — analysis window: `StartStress`, `StartRecovery`,
  `QRSPos1`, `QRSPos2`, times, protocol/type.
- `TestBased` — abstract intermediate base adding `TestID`.
- `TestSummary` (`TestBased`) — free-text test summary/`Description`.
- `TestBackup` — backup bookkeeping (`TestId`, `BackupTime`).
- `RestTestHistory` — rest analysis parameter set (`RazThreshlod`,
  `minPositiveLeads`, `maxQRS`, `PowerLine`, `Index`).
- `StressTestHistory` — stress analysis parameter set (reductions, QRS, lead
  counts, on/off-set, power-line filter).

**ECG waveform / signal data** (all `TestBased`)
- `RawECGData` — raw ECG samples per segment.
- `SingleAveECGData` — single-beat averaged ECG block.
- `LongAveECGData` — long averaged ECG segment.
- `AveECGHeader` — averaging geometry (samples/block, peaks, ROI).
- `FetalECGData` — fetal ECG segment.
- `RestHQData` — **the core HyperQ result**: `ECGHFData`, `EnvelopeData`,
  `RAZData` (float[]), `NumOfSamples`, and the ICMI (ischemia) block
  `ICMIRelData`/`ICMIAbsData`/`ICMINoiseData` (float[]),
  `ICMIMinNoiseIndx`/`ICMIClassType` (int[]), `ICMIDiagCode`.
- `LeadResult` (XML-only) — per-lead value: `Name` (lead label), `RAZ`.

**Trends** (time-series, all `TestBased`)
- `HRTrend` — heart-rate (`ValData`, `NoisyData`).
- `HQTrend` — HyperQ index + 12-lead map data (`MapDataI…MapDataV6`).
- `STTrend` — ST-segment (`ValData`, `SlopeData`, `TWave`, `JMeasure`).
- `BPTrend` — blood pressure (`Systolic`, `Diastolic`, `Timestamp`).

**Protocol / options / configuration** (`BaseDataObject`)
- `ProtocolInfo`, `ProtocolStage`, `EngineConfig`, `OptionCategory`, `OptionItem`,
  `PredefinedText`.

**Events**
- `Event` — generic (`Type`, `Description`).
- `StageEvent` (`TestBased`) — protocol-stage transition.
- `UsrEvent` (`TestBased`) — user-marked event.
- `UsrEventType` — user-event-type lookup.

---

## Usage

### Save an object to XML
```csharp
PatientInfo p = new PatientInfo { FirstName = "Jane", LastName = "Doe" /* … */ };
using (XmlWriter w = XmlWriter.Create("patient.xml"))
{
    w.WriteStartDocument();
    p.Export(w);              // == XmlLayer.GetInstance().Export(p, w)
    w.WriteEndDocument();
}
```

### Load it back
```csharp
using (XmlReader r = XmlReader.Create("patient.xml"))
{
    r.MoveToContent();        // position on the <PatientInfo type="…"> element
    if (XmlLayer.GetInstance().ReadObject(r, out BaseDataObject obj))
    {
        var p = (PatientInfo)obj;   // _values filled + UpdateProperties() already called
    }
}
```

### Database CRUD & queries
```csharp
PersistenceLayer db = PersistenceLayer.GetInstance();
db.Init();                                            // sets up RefAccess (local vs server)

new PatientInfo { LastName = "Smith" }.Update();      // IsNew -> INSERT, else UPDATE

BaseDataObject one   = db.Find(typeof(PatientInfo), someGuidString);   // by UniqueId
BaseDataObject byName = db.Find(typeof(PatientInfo), "LastName", "Smith");

SelectCriteria c = new SelectCriteria();
c.AddCriteria("LastName", SelectCriteria.Operators.Equal, "Smith");
c.AddCriteria(SelectCriteria.Joins.and, "Created",
              SelectCriteria.Operators.GreaterThan, new DateTime(2026, 1, 1));
c.AddCriteria("Created", SelectCriteria.Operators.SortByDesc);         // ORDER BY Created desc
if (db.Find(typeof(PatientInfo), c, out ArrayList results))
{
    foreach (PatientInfo pi in results) { /* … */ }
}

db.LightFind(typeof(RestHQData), c, out ArrayList light);              // skip loading blob arrays

// transactional batch (atomic):
DBDataTransaction tx = new DBDataTransaction();
p1.Update(tx); p2.Delete(tx);
tx.Commit();                                                            // rolls back + purges stale blobs on failure
```

### Create / migrate the schema
```csharp
PersistenceLayer.GetInstance().UpdateDatabaseSchema(new ClassNameList());
```

---

## XML file format

Each object is one element; its fully-qualified type is the `type` attribute, and
every field is a child element carrying its `type` and stringified `val`
(arrays are space-joined with an `arrType`, `NaN` supported). Values use the
`en-GB` culture (dates `yyyy-MM-dd HH:mm:ss`).

```xml
<PatientInfo type="Persistence.DataObj.PatientInfo">
  <UniqueId  type="String"   val="…-guid-…" />
  <Created   type="DATETIME" val="2026-07-15 12:00:00" />
  <FirstName type="String"   val="Jane" />
  <Weight    type="FLOAT"    val="72.5" />
  <ECGHFData type="array" arrType="Float" val="1.0 2.0 NaN 3.0" />
</PatientInfo>
```
Scalar `type`s: `String`, `INTEGER`, `FLOAT`, `BOOLEAN`, `DOUBLE`, `DATETIME`.

---

## Configuration

`PersistenceLayer` reads `../config/config.ini` (path overridable via the public
static `CONFIG_INI_FILE`):

| Section | Key | Default | Meaning |
|---|---|---|---|
| `SQLServer` | `IP` | `127.0.0.1` | MySQL host |
| `SQLServer` | `DB` | `hqstress` | database name |
| `Files` | `RootDir` | `C:\BSPFileData` | blob-file root |
| `Files` | `DirDepth` | `3` | blob directory-tree depth |
| `Files` | `ItemsPerDir` | `200` | max blob files per directory |

Whether the DB is local (`127.0.0.1`/`localhost`) vs remote selects
`LocalReferenceAccess` vs `ServerReferenceAccess`.

---

## Notes & caveats (as decompiled)

- **SQL is built by string interpolation** with minimal manual escaping
  (`SelectCriteria`, insert/update command builders) — not parameterized.
- **Hard-coded DB credentials** in `MySqlConnectionNetDbProvider`
  (`user id=root; password=…`).
- **Reference-file encryption** is compiled out unless `ENCRYPT_REFERENCES` is
  defined; the decrypt path passes data through when no signature is present.
- This is **ILSpy-decompiled** source reconstructed with the shipped `.pdb`
  (so local variable names are largely original). It exists in the solution for
  inspection/reference; the Rest app still links the prebuilt `Persistence.dll`.
