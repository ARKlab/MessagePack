![image](./ark-dark.png)
# MessagePack.NodaTime

This library adds support for NodaTime types to MessagePack C#.

## Getting Started

### Installation
#### Prerequisities for C#
* [MessagePack](https://www.nuget.org/packages/MessagePack/)
* [NodaTime](https://www.nuget.org/packages/NodaTime/)


This library is provided in NuGet.

Version 4 targets MessagePack 4. It targets .NET 10, .NET Standard 2.1 and .NET Standard 2.0.
For MessagePack 3, use MessagePack.NodaTime 3.x (branch `support/v3`).

In the Package Manager Console -
```
Install-Package MessagePack.NodaTime
```
or download directly from NuGet.
## How to use
Put the NodaTime formatter factory before the default chain, and keep the options in a static field:
```csharp
static readonly MessagePackSerializerOptions Options = new MessagePackSerializerOptions(
    MessagePackFormatterFactory.Combine(
        NodatimeFormatterFactory.Instance,
        MessagePackFormatterFactory.Default));
```
MessagePack 4 has no global default options, so pass the options to every call:
`MessagePackSerializer.Serialize(value, Options)`.

If a `[MessagePackObject]` type has NodaTime members, the MessagePack 4 analyzer (MsgPack101) cannot see the factory.
Declare the types it serves once per assembly, as the [MessagePack v3 to v4 migration guide](https://github.com/Cysharp/MessagePack-CSharp/blob/master/doc/migrating_v3-v4.md) describes for formatters composed at run time:
```csharp
[assembly: MessagePackKnownType(typeof(NodaTime.Instant))]
[assembly: MessagePackKnownType(typeof(NodaTime.LocalDate))]
// ... one line for each NodaTime type you use
```

### Upgrading from 3.x
Read the MessagePack [v4.0.0 release notes](https://github.com/Cysharp/MessagePack-CSharp/releases/tag/v4.0.0) and [v3 to v4 migration guide](https://github.com/Cysharp/MessagePack-CSharp/blob/master/doc/migrating_v3-v4.md) first. For this package:
* `NodatimeResolver` is replaced by `NodatimeFormatterFactory` (see above).
* The formatters are now generic over the MessagePack 4 buffers, for example
  `InstantMessagePackFormatter<TWriteBuffer, TReadBuffer>`, and have no `Instance` field.
  Serve them from your own `MessagePackFormatterFactory`.
* The wire format does not change: 3.x and 4.x read each other's data.
* The 3.x README registered `DynamicEnumAsStringResolver` and `ContractlessStandardResolver` too. To keep that behaviour for your own types, use
  `MessagePackFormatterFactory.Combine(NodatimeFormatterFactory.Instance, new GenericEnumAsStringFormatterFactory(), MessagePackFormatterFactory.Default).WithContractless()`.
* .NET 9 is not supported: it would combine MessagePack's .NET 9 build with this package's .NET Standard build, and the formatters are not found.
* Invalid data throws `MessagePackSerializationException` directly, with any NodaTime exception as the inner exception; MessagePack 4 does not wrap formatter exceptions.

## Quick Start
For more information on either MessagePack or NodaTime, please follow the respective links below. 
* [MesssagePack](https://github.com/Cysharp/MessagePack-CSharp/blob/master/README.md)
* [NodaTime](https://nodatime.org/)

This is a quick guide on a basic serialization and de-serialization of a NodaTime type.

```csharp
Instant inst = new Instant();
var bin = MessagePackSerializer.Serialize(inst, Options);
var res = MessagePackSerializer.Deserialize<Instant>(bin, Options);
// inst == res
```

## Usage
### Supported NodaTime types
 `Insant`, `LocalTime`,  `LocalDate`,  `LocalDateTime`,`Offset`, `OffsetDateTime`, `Period` and `ZonedDateTime`

### Timestamps
#### Serialization
As per the MessagePack spec, when we serialize a NodaTime type of LocalDateTime, LocalDate or Instant, an extension type of -1 is received meaning it is a MessagePack timestamp.

Timestamp spec can be found [here](https://github.com/msgpack/msgpack/blob/master/spec.md#timestamp-extension-type).

An example of this in C# is shown below:
```csharp
LocalDateTime ldt = LocalDateTime.FromDateTime(DateTime.Now);
// This date is within the range for timestamp32

var localDateTimeBinary = MessagePackSerializer.Serialize(ldt, Options);
// Once serialized we can expect the format to be [0xd6, -1, data] (format, extension type, data in bytes),
// and ‘localDateTimeBinary’ to be a byte array of size 6
```

#### Deserialization
In the same way we can support serialization from NodaTime (eg, LocalDate) to MessagePack (timestamp), the same is applied for deserialization. 

From a timestamp, we can deserialize into a LocalDate (if time part is 0), LocalDateTime or an Instant.

From the snippet of code in serialization, shown below is deserialization:
```csharp
var res = MessagePackSerializer.Deserialize<LocalDateTime>(localDateTimeBinary, Options);
```
:heavy_exclamation_mark: Deserializing a LocalDateTime into a LocalDate, will not work if the time value is not 0.

### NodaTime serialized formats
<table>
  <tr><th>NodaTime type</th><th>Serialization format</th></tr>
  <tr><td>Instant</td><td>When an Instant is serialized, like LocalDateTime and LocalDate, it goes to timestamp format. Depending on the value of the Instant, it will fall into either timestamp 32, 64, or 96 format, as explained above under the Timestamp heading.</td></tr>
  <tr><td>LocalDate</td><td>Once a LocalDate is serialized it is in timestamp format. Depending on the value of the LocalDate, it will fall into either timestamp 32, 64 or 96. LocalDate has no time values.</td></tr>
  <tr><td>LocalDateTime</td><td>Once a LocalDate is serialized it is in timestamp format. This means an extension type of -1 will be received by MessagePack. LocalDateTime can be deserialized into a LocalDate if it has no time part.</td></tr>
  <tr><td>LocalTime</td><td>LocalTime is serialized into an int64 (64 bit int). The int64 contains the LocalTime value in nanoseconds.</td></tr>
  <tr><td>Offset</td><td>Offset is serialized into an int32 (32 bit int). The int32 contains the Offset value in seconds.</td></tr>
  <tr><td>OffsetDateTime</td><td>When an Offset is serialized, it is split up into into the LocalDateTime and Offset parts.
They are then serialized using there respective formatters. 
This means the serialized OffsetDateTime will be put into an array of 2 elements which looks like [timestamp, int32].
The Offset and LocalDateTime serialization is explained in the headings above.</td></tr>
  <tr><td>Period</td><td>When the NodaTime type Period is serialized, it is split into a 'fixarray'. 
For a Period we have a 10 element array of four int32 amd six int64 respectively, represented in the order of → 
Years, Months, Weeks, Days, Hours, Minutes, Seconds, Milliseconds, Ticks, Nanoseconds.</td></tr>
  <tr><td>ZonedDateTime</td><td>A ZonedDateTime is split up into LocalDateTime, an Offset and a string representing a Zone, during serialization.
This means the ZonedDateTime is put into an array of 3 elements.
Each NodaTime type is serialized using there respective formatters, 
while the string is serialized using the MessagePack base class into a 'fixstr'.</td></tr>
</table>

## Limitations
### Nanoseconds
While NodaTime supports nanoseconds accuracy, we currently do not. The lowest common level of precision between us and NodaTime is ticks. This means our serialization and deserialization process truncates at 100 nanoseconds because 100ns = 1 tick. 
Below are two examples explaining this:
```csharp
LocalDateTime ldt = new LocalDateTime(2016, 08, 21, 0, 0, 0, 0).PlusNanoseconds(1)

var localDateTimeBinary = MessagePackSerializer.Serialize(ldt, Options);
var result MessagePackSerializer.Deserialize<LocalDateTime>(localDateTimeBinary, Options);

// ldt != result, nanosecond accuracy is lost in process.
```

```csharp
LocalDateTime ldt = new LocalDateTime(2016, 08, 21, 0, 0, 0, 0).PlusNanoseconds(100);

var localDateTimeBinary = MessagePackSerializer.Serialize(ldt, Options);
var result = MessagePackSerializer.Deserialize<LocalDateTime>(localDateTimeBinary, Options);

// ldt == result, returns truncated value equal to 1 tick.
```

### UTC
In the base [MessagePack](https://github.com/Cysharp/MessagePack-CSharp) library, DateTime values are converted to UTC before being serialized. While using our library, you must specify DateTimeKind as UTC before serializing when using DateTime and the LocalDateTime type, and expect it as UTC when deserializing.

## Interoperability
As explained previously, we use the timestamp format for some of our serialized NodaTime types. The timestamp format is interoperable with [MessagePack for C#](https://github.com/Cysharp/MessagePack-CSharp), the official [MsgPack library](https://github.com/msgpack/msgpack/blob/master/spec.md) and any other MessagePack implementations that support the extension type of -1.

## Contributing
Use the .NET SDK selected by `global.json` (C# 14) and open `MessagePack.slnx`.
The .NET 8 runtime is also required to run all tests.

```sh
dotnet build MessagePack.slnx --configuration Release
dotnet test --configuration Release --no-build --report-trx --results-directory TestResults
```

Tests use TUnit on Microsoft.Testing.Platform v2, not VSTest. Existing serialization
formats and target frameworks are preserved.

To collect Cobertura coverage with the existing MTP coverage extension:

```sh
dotnet test --configuration Release --no-build --report-trx --coverage --coverage-settings coverage.settings.xml --coverage-output-format cobertura --results-directory TestResults
```

Coverage includes the library, excluding generated code and test dependencies.
CI publishes the `DotNET Tests` check and test summary in the build workflow,
and saves TRX and Cobertura files as `test-results` and `code-coverage` artifacts.
Coverage for each test framework is uploaded to GitHub code coverage for same-repository
pull requests and `master`; fork pull requests still run tests and retain artifacts.
GitHub Code Quality/code coverage must be enabled for the repository.

## Links
* [Nuget](https://www.nuget.org/packages/MessagePack.NodaTime/)
* [Github](https://github.com/ARKlab/MessagePack)
* [Ark Energy](http://www.ark-energy.eu/)


## License
This project is licensed under the MIT License - see the [LICENSE.md](https://github.com/ARKlab/MessagePack/blob/master/LICENSE) file for details

## Acknowledgments
* [MessagePack for C#](https://github.com/Cysharp/MessagePack-CSharp)
* [NodaTime](https://nodatime.org/)
* [MsgPack Spec](https://github.com/msgpack/msgpack/blob/master/spec.md)
