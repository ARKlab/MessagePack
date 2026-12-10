# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Removed

- The `net8.0` build is removed because .NET 8 is out of support. Projects on .NET 8 now use the `netstandard2.1` build.

### Added

- The NuGet package now contains an SPDX software bill of materials (SBOM) in `_manifest/`.
