# Distinct waveform structure colors — 2026-12-09

- Status: complete
- Owner: Codex
- Base: 0efaa30
- Branch: codex/distinct-waveform-tag-colors
- Ownership: MusicFileStructureTypes palette, its unique color index and
  the DistinctMusicFileStructureColors migration.

Each structure type has a stable, distinctly colored line. The new palette
uses lime, red, cyan, violet, yellow, slate, emerald, orange, royal blue and
magenta. Repeated segments of a given type share that type's catalog color.
The existing read API and Windows waveform consume the updated colors. Cache
expiry bounds when reopened clients receive newly seeded catalog values.

Migration 20261209094642_DistinctMusicFileStructureColors updates ten color
columns and adds a unique index on AccentColorHex. The scoped live migration
preserved tag identities, names and the ten Arezoomeh segment rows. The
unrelated pending migrations remained pending. EF reported no snapshot drift
and all 41 database regressions passed. The minimum pairwise OKLab distance
increased from 0.039 to 0.093 on a simulated dark background and from 0.037
to 0.089 on a simulated light background, using the waveform's 80% opacity.
A monitor-side visual check was outside this verification.
