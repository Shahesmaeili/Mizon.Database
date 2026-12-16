# Database handoff — 2026-11-10

## Voice conversion schema — 2026-12-16

The model records full vocal-stem training inputs and one shared output per
music and model version. See the [schema handoff](tasks/2026-12-16-voice-conversion-schema.md)
for the remaining server, SDK, and Windows work.

## Timed music file structure — 2026-12-09

MusicFileStructureTypes seeds ten bilingual lookup entries with distinct colors.
A unique color index protects the [waveform palette](tasks/2026-12-09-distinct-waveform-tag-colors.md).
MusicFileStructures stores ordered millisecond ranges per audio file. See the
[schema and local seed verification](tasks/2026-12-09-music-file-structures.md).

## ARM64 consumer builds — 2026-12-08

The EF model library remains AnyCPU so EF can load it during cross-builds. The
Windows and Linux ARM64 server publishes built against it, and the Windows
output contained the ARM64 SqlClient SNI DLL. The 41 x64 model/SaveChanges
regressions passed without opening SQL connections. ARM64 live SQL was not
exercised.

## Track view timeline index — 2026-12-04

The new code-first migration replaces the MusicViews foreign-key index with
a composite key on MusicId and CreateDateTime. This preserves prefix
lookups and supports a bounded timestamp range for the track view chart.

## Active identity lookup indexes — 2026-11-29

The EF model indexes (Username, IsActive) and (Email, IsActive) for the
server's registration and sign-in predicates. The code-first migration
adds and removes only these indexes. EF reported no model drift and
the database regression suite passed. Existing SQL-era data transforms
remain in published migration history.

## Music comment discussion — 2026-11-20

Comments now have optional same-track parents and posting platforms, unique
per-account votes and typed entity tags. See the
[schema change and checks](tasks/2026-11-20-music-comment-discussion.md) before applying the migration.

## .NET 11 migration

Both projects target net11.0, EF package family is 11.0.0 and global.json selects
SDK11.0.100. Compiled-model generation uses the EF11 stage properties directly;
the obsolete EFOptimizeContext flag was removed. No entities, migrations or stored
data changed. The existing local SQL database supports EF11's default compatibility.

Validation for this migration:
- .NET10 baseline: SDK10 Release/x64 build and all 40 regression checks passed.
- .NET11 candidate: SDK11 Release/x64 compiled-model build and all 40 checks passed.
- Actual .NET11 win-x64 NativeAOT publish and all 40 executable checks passed.
- The regression checks opened no SQL connections. No schema/data writes occurred.
- Identical opt-in context benchmark source was archived with both runtime builds;
  root coordinates serial measurements and the cross-repository result table.

See [the task record](tasks/2026-11-10-net11-upgrade.md) for artifact locations and
[the model README](../../Mizon.Database/README.md) for benchmark methodology.
Earlier November8 .NET10 optimization measurements remain historical comparisons,
not .NET10-versus11 results.

Known limits:
- Full EF-consuming server NativeAOT support is not established.
- EF/SqlClient AOT and trimming warnings remain visible. A successful model/save
  regression executable does not prove every dynamically composed query supports AOT.
- No database migration, backfill, seed, export or import was executed.
- The design-time factory uses local integrated Windows authentication; configure
  the correct environment before any intentional migration command.

Integration/publication is coordinated by the root agent with the Server, SDK and
Windows upgrades. Preserve current migrations and coordinate future model changes.

AddTrackMusicVideos introduces one optional active video per music track, with separate optional cover media and restricted deletion. The existing track-detail API consumes these relationships. EF model checks and the pending-model check passed. No SQL connection or application of the migration was needed.

A subsequent [local repair](tasks/2026-11-20-track-details-schema-repair.md)
applied the missing migration and verified that the track-detail operation
returns titles and genres for tracks without a linked video.
