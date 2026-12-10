// Copyright (c) ARK LTD. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for
// license information.
using NodaTime;

namespace MessagePack.NodaTime.Tests
{
    public class MalformedInputTests
    {
        private static readonly byte[] _epochTimestamp = [0xd6, 0xff, 0x00, 0x00, 0x00, 0x00];

        [Test]
        public async Task UnknownZoneIdThrowsSerializationException()
        {
            // [timestamp, int32 0, "Foo/Bar"]
            byte[] bytes = [0x93, .. _epochTimestamp, 0xd2, 0, 0, 0, 0, 0xa7, .. "Foo/Bar"u8];

            await Assert.That(() => MessagePackSerializer.Deserialize<ZonedDateTime>(bytes, TestOptions.Options)).Throws<MessagePackSerializationException>();
        }

        [Test]
        public async Task OffsetOutOfRangeThrowsSerializationException()
        {
            byte[] bytes = [0xd2, 0x00, 0x01, 0x86, 0xa0]; // 100000 seconds

            await Assert.That(() => MessagePackSerializer.Deserialize<Offset>(bytes, TestOptions.Options)).Throws<MessagePackSerializationException>();
            await Assert.That(() => MessagePackSerializer.Deserialize<OffsetDateTime>([0x92, .. _epochTimestamp, .. bytes], TestOptions.Options)).Throws<MessagePackSerializationException>();
        }

        [Test]
        public async Task InvalidIsoPeriodThrowsSerializationException()
        {
            var options = new MessagePackSerializerOptions(
                MessagePackFormatterFactory.Combine(new PeriodTestFormatterFactory(true), MessagePackFormatterFactory.Default));
            byte[] bytes = [0xa4, .. "nope"u8];

            await Assert.That(() => MessagePackSerializer.Deserialize<Period?>(bytes, options)).Throws<MessagePackSerializationException>();
        }

        [Test]
        public async Task ImpossibleExtDateThrowsSerializationException()
        {
            var options = new MessagePackSerializerOptions(
                MessagePackFormatterFactory.Combine(new LocalDateAsExtTestFormatterFactory(), MessagePackFormatterFactory.Default));
            byte[] bytes = [0xd6, 40, 0xf, 0xce, 0xf, 0xc0]; // 2024-01-64

            await Assert.That(() => MessagePackSerializer.Deserialize<LocalDate>(bytes, options)).Throws<MessagePackSerializationException>();
        }
    }
}
