// Copyright (c) ARK LTD. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for
// license information.
using NodaTime;
using TUnit.Assertions.Enums;

namespace MessagePack.NodaTime.Tests
{
    public class LocalDateAsExtMessagePackFormatterTest
    {
        private static readonly MessagePackSerializerOptions _options = new MessagePackSerializerOptions(
            MessagePackFormatterFactory.Combine(new LocalDateAsExtTestFormatterFactory(), MessagePackFormatterFactory.Default));

        [Test]
        public async Task WritesFixExt4WithPackedDate()
        {
            // fixext4, type 40, ((year-1) << 17 | (month-1) << 12 | (day-1) << 6) big endian.
            var bytes = MessagePackSerializer.Serialize(new LocalDate(2024, 3, 15), _options);

            await Assert.That(bytes).IsEquivalentTo(new byte[] { 0xd6, 40, 0x0f, 0xce, 0x23, 0x80 }, CollectionOrdering.Matching);
        }

        [Test]
        [Arguments(-9998, 1, 1)]
        [Arguments(0, 6, 15)]
        [Arguments(1, 1, 1)]
        [Arguments(2024, 2, 29)]
        [Arguments(9999, 12, 31)]
        public async Task RoundTrips(int year, int month, int day)
        {
            var date = new LocalDate(year, month, day);
            var bytes = MessagePackSerializer.Serialize(date, _options);

            await Assert.That(MessagePackSerializer.Deserialize<LocalDate>(bytes, _options)).IsEqualTo(date);
        }

        [Test]
        public async Task RejectsNonIsoCalendar()
        {
            var date = new LocalDate(2024, 3, 15).WithCalendar(CalendarSystem.Julian);

            await Assert.That(() => MessagePackSerializer.Serialize(date, _options)).Throws<MessagePackSerializationException>();
        }

        [Test]
        public async Task RejectsNonIsoCalendarTag()
        {
            byte[] bytes = [0xd6, 40, 0x0f, 0xce, 0x23, 0x81]; // 2024-03-15 with calendar tag 1

            await Assert.That(() => MessagePackSerializer.Deserialize<LocalDate>(bytes, _options)).Throws<MessagePackSerializationException>();
        }

        [Test]
        public async Task RejectsOtherExtensionType()
        {
            byte[] bytes = [0xd6, 41, 0x0f, 0xce, 0x23, 0x80];

            await Assert.That(() => MessagePackSerializer.Deserialize<LocalDate>(bytes, _options)).Throws<MessagePackSerializationException>();
        }
    }

    public sealed partial class LocalDateAsExtTestFormatterFactory : MessagePackFormatterFactory
    {
#if NET9_0_OR_GREATER
        public override object? CreateFormatter<TWriteBuffer, TReadBuffer>(Type type)
#else
        public object? CreateFormatter<TWriteBuffer, TReadBuffer>(Type type)
            where TWriteBuffer : struct, SerializerFoundation.IWriteBuffer
            where TReadBuffer : struct, SerializerFoundation.IReadBuffer
#endif
        {
            return type == typeof(LocalDate) ? new LocalDateAsExtMessagePackFormatter<TWriteBuffer, TReadBuffer>() : null;
        }
    }
}
