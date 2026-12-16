# Voice conversion schema

- Status: Schema implemented. Training, inference, API, SDK, and Windows playback are pending.
- Date: 2026-12-16
- Repository: Mizon.Database
- Owned areas: voice model and variant entities, mappings, migration, and metadata checks.

Each model is owned by a person. A version records model artifacts and whole vocal
stems, with a unique source stem per version. The training operation must require
one distinct credited lead or featured vocalist matching the model owner and a
Vocals stem. The current development catalog has one matching Mansour track,
Arezoomeh, with one accessible local vocal stem.

A unique music and model version pair identifies one shared conversion. The
output MusicFile is optional while the tracked job is pending. Publishing must
store a separate converted Vocals stem, reuse the source Instrumental Media row,
and switch to Ready only once the mix and both synchronized stems are available.
Original playback queries must retain their canonical file selection when a
conversion adds another MusicFile. Public operations must exclude the original
vocalists' models from the choices.

The schema provides the uniqueness guarantee. Claiming work, retrying jobs,
enforcing training eligibility, and authorizing or serving shared media belong
in server operations. API, SDK, Windows controller and MCP integration require
their own validation.

The local SQL Server migration was applied and verified with EF Core after the
two prior pending index migrations were explicitly approved. The x64 compiled
model and all 42 database regression checks passed. The EF Core NativeAOT
warnings remain and a native publish was not verified.
