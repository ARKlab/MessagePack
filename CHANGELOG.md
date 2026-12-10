# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Changed

- **Breaking:** MessagePack.NodaTime now requires MessagePack 4. Register `NodatimeFormatterFactory` instead of `NodatimeResolver`: `MessagePackFormatterFactory.Combine(NodatimeFormatterFactory.Instance, MessagePackFormatterFactory.Default)`. The wire format does not change. Stay on MessagePack.NodaTime 3.x for MessagePack 3.
- **Breaking:** the formatters are now generic over the MessagePack 4 buffers (for example `InstantMessagePackFormatter<TWriteBuffer, TReadBuffer>`) and have no `Instance` field.
- **Breaking:** invalid data now throws `MessagePackSerializationException` directly, instead of an `InvalidOperationException` wrapped by MessagePack.

### Fixed

- `LocalDateAsExtMessagePackFormatter` can now read back the dates it writes, and rejects dates that are not in the ISO calendar instead of writing them as a different date.

### Added

- The NuGet package now contains an SPDX software bill of materials (SBOM) in `_manifest/`.

### Removed

- The `net8.0` build is removed because .NET 8 is out of support. Projects on .NET 8 now use the `netstandard2.1` build.
