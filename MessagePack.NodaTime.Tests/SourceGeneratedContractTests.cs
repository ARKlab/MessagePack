// Copyright (c) ARK LTD. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for
// license information. 
using NodaTime;

// These tests use local wall-clock time on purpose.
#pragma warning disable RS0030

// NodatimeFormatterFactory serves these at run time, which the source generator cannot see.
[assembly: MessagePack.MessagePackKnownType(typeof(NodaTime.Instant))]
[assembly: MessagePack.MessagePackKnownType(typeof(NodaTime.LocalDate))]
[assembly: MessagePack.MessagePackKnownType(typeof(NodaTime.LocalDateTime))]
[assembly: MessagePack.MessagePackKnownType(typeof(NodaTime.OffsetDateTime))]
[assembly: MessagePack.MessagePackKnownType(typeof(NodaTime.ZonedDateTime))]
[assembly: MessagePack.MessagePackKnownType(typeof(NodaTime.Period))]
[assembly: MessagePack.MessagePackKnownType(typeof(NodaTime.Duration))]

namespace MessagePack.NodaTime.Tests
{
    [MessagePackObject]
    public record MyClass
    {
        [Key(0)]
        public LocalDateTime LocalDateTime { get; set; } = LocalDateTime.FromDateTime(DateTime.Now);

        [Key(1)]
        public Instant Instant { get; set; } = Instant.FromDateTimeUtc(DateTime.UtcNow);

        [Key(2)]
        public Period Period { get; set; } = Period.Zero;

        [Key(3)]
        public LocalDate LocalDate { get; set; } = LocalDate.FromDateTime(DateTime.Now.Date);

        [Key(4)]
        public OffsetDateTime OffsetDateTime { get; set; } = OffsetDateTime.FromDateTimeOffset(DateTimeOffset.Now);

        [Key(5)]
        public Duration Duration { get; set; } = Duration.Zero;

        [Key(6)]
        public ZonedDateTime ZonedDateTime { get; set; } = ZonedDateTime.FromDateTimeOffset(DateTimeOffset.Now);
    }

    public class SourceGeneratedContractTests
    {
        [Test]
        public async Task Roundtrip()
        {
            var o = new MyClass { LocalDateTime = LocalDateTime.FromDateTime(DateTime.Now) };
            var bin = MessagePackSerializer.Serialize(o, TestOptions.Options);
            var res = MessagePackSerializer.Deserialize<MyClass>(bin, TestOptions.Options);

            await Assert.That(res).IsEqualTo(o);
        }
    }
}
