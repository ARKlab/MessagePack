# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [4.0.2] - 2026-12-31

### Changed

- MessagePack.NodaTime now requires MessagePack 4.1.2 or later and NodaTime 3.3.9 or later.

## [4.0.1] - 2026-12-10

### Changed

- MessagePack.NodaTime now requires MessagePack 4.1.1 or later.

## [4.0.0] - 2026-12-10

### Added

- The NuGet package now contains an SPDX software bill of materials (SBOM) in `_manifest/`.

### Changed

- **Breaking:** MessagePack.NodaTime now requires MessagePack 4. Register `NodatimeFormatterFactory` instead of `NodatimeResolver`: `MessagePackFormatterFactory.Combine(NodatimeFormatterFactory.Instance, MessagePackFormatterFactory.Default)`. The wire format does not change. Stay on MessagePack.NodaTime 3.x for MessagePack 3.
- **Breaking:** the formatters are now generic over the MessagePack 4 buffers (for example `InstantMessagePackFormatter<TWriteBuffer, TReadBuffer>`) and have no `Instance` field.
- **Breaking:** invalid data throws `MessagePackSerializationException` directly, with any NodaTime exception as the inner exception. MessagePack 4 no longer wraps formatter exceptions, so code that looked for an `InvalidOperationException` inside it must change.

### Removed

- The `net8.0` build is removed because .NET 8 is out of support. Projects on .NET 8 now use the `netstandard2.1` build.

### Fixed

- `LocalDateAsExtMessagePackFormatter` can now read back the dates it writes, and rejects dates that are not in the ISO calendar instead of writing them as a different date.
