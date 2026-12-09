# Timed music file structure and the Arezoomeh seed — 2026-12-09

- Status: complete
- Owner: Codex
- Base: aced948
- Branch: codex/arezoomeh-structure
- Ownership: MusicFileStructure entities/configurations, DbSets and AddMusicFileStructures migration.
- Consumers: Mizon.Server.API read and maintenance import, Mizon.API.DotNet, and Mizon.Windows track details.

The two original entity shells are now active. MusicFileStructureTypes follows
the lookup-table conventions with a stable integer Id and PublicId, English
model label in Title, PersianTitle, AccentColorHex and audit timestamps. The
migration seeds ten enum-free types. MusicFileStructures keeps the planned
integer Id, MusicFileId, MusicFileStructureTypeId and integer start/end offsets
in milliseconds, plus the normal audit timestamps. Restricted foreign keys
protect the source file and lookup row. A unique (MusicFileId,
StartTimeInMilliseconds) index supports ordered reads and prevents duplicates.
A database constraint rejects negative or inverted ranges.

The local Mizon database received only 20261209091458_AddMusicFileStructures.
Two earlier pending index migrations were excluded from this maintenance run
using a temporary EF migration assembly filter, then confirmed still pending.
The real audio file was matched by its SHA-256 and exact duration. The server
maintenance operation imported ten ranges and inserted zero on a second run.
It clamps the terminal model frame (152460 ms) to the playable duration,
rounded to 152451 ms. A database-backed read verified all types, ranges and
colors, plus existing unannotated and missing file cases.

Validation: 41 existing database regression checks passed on .NET 11 x64.
EF reported no current-model drift after minimizing snapshot formatting changes.
