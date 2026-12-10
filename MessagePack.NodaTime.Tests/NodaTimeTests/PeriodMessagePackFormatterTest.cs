// Copyright (c) ARK LTD. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for
// license information. 
using MessagePack.NodaTime.Tests.Helpers;
using NodaTime;
using TUnit.Assertions.Enums;

// These tests use local wall-clock time on purpose.
#pragma warning disable RS0030

namespace MessagePack.NodaTime.Tests
{
    public class PeriodMessagePackFormatterTest
    {
        private static MessagePackSerializerOptions _options(bool useIsoString) => new MessagePackSerializerOptions(
            MessagePackFormatterFactory.Combine(new PeriodTestFormatterFactory(useIsoString), MessagePackFormatterFactory.Default));

        [Test]
        [Arguments(false)]
        [Arguments(true)]
        public async Task NullFollowedByPeriodRoundTrips(bool useIsoString)
        {
            var options = _options(useIsoString);
            Period?[] periods = { null, Period.FromDays(1) };

            var bytes = MessagePackSerializer.Serialize(periods, options);
            var actual = MessagePackSerializer.Deserialize<Period?[]>(bytes, options);

            await Assert.That(actual).IsEquivalentTo(periods, CollectionOrdering.Matching);
        }

        [Test]
        [Arguments(false)]
        [Arguments(true)]
        public async Task DeserializeAdvancesPastNullAndPeriod(bool useIsoString)
        {
            var options = _options(useIsoString);
            var period = Period.FromDays(1);
            var nil = MessagePackSerializer.Serialize<Period?>(null, options);
            var value = MessagePackSerializer.Serialize<Period?>(period, options);
            byte[] bytes = [.. nil, .. value];

            var (nullResult, consumedAfterNull, periodResult, consumedAfterPeriod) = _readTwo(bytes, options);

            await Assert.That(nullResult).IsNull();
            await Assert.That(consumedAfterNull).IsEqualTo(1L);
            await Assert.That(value[0]).IsEqualTo(useIsoString ? (byte)0xa3 : (byte)0x9a); // fixstr "P1D" or fixarray(10)
            await Assert.That(periodResult).IsEqualTo(period);
            await Assert.That(consumedAfterPeriod).IsEqualTo((long)bytes.Length);
        }

        private static (Period? First, long ConsumedAfterFirst, Period? Second, long ConsumedAfterSecond) _readTwo(byte[] bytes, MessagePackSerializerOptions options)
        {
            using var reader = new MessagePackReader(bytes);
            var first = reader.Deserialize<Period?>(options);
            var consumedAfterFirst = reader.BytesConsumed;
            var second = reader.Deserialize<Period?>(options);
            return (first, consumedAfterFirst, second, reader.BytesConsumed);
        }

        [Test]
        public async Task PeriodTest()
        {
            Period p = Period.FromDays(1);
            await Assert.That(TestTools.Convert(p)).IsEqualTo(p);
        }

        [Test]
        public async Task PeriodArrayTest()
        {
            var pp = new PeriodBuilder
            {
                Years = DateTime.UtcNow.Year,
                Months = DateTime.UtcNow.Month,
                Weeks = 4,
                Days = DateTime.UtcNow.Day,
                Hours = new DateTime().Hour,
                Minutes = DateTime.UtcNow.Minute,
                Seconds = new DateTime().Second,
                Milliseconds = DateTime.UtcNow.Millisecond,
                Ticks = DateTime.Now.Ticks,
                Nanoseconds = DateTime.UtcNow.Ticks / 100,
            }.Build();

            var pp1 = new PeriodBuilder
            {
                Years = DateTime.UtcNow.Year,
                Months = DateTime.UtcNow.Month,
                Weeks = 4,
                Days = new DateTime().Day               
            }.Build();

            Period[] p = new Period[]
                { Period.FromYears(1),
                pp,
                Period.FromDays(1),
                Period.FromNanoseconds(5),
                pp1
            };
            await Assert.That(TestTools.Convert(p)).IsEquivalentTo(p, CollectionOrdering.Matching);
        }
    }

    public sealed partial class PeriodTestFormatterFactory(bool useIsoString) : MessagePackFormatterFactory
    {
#if NET9_0_OR_GREATER
        public override object? CreateFormatter<TWriteBuffer, TReadBuffer>(Type type)
#else
        public object? CreateFormatter<TWriteBuffer, TReadBuffer>(Type type)
            where TWriteBuffer : struct, SerializerFoundation.IWriteBuffer
            where TReadBuffer : struct, SerializerFoundation.IReadBuffer
#endif
        {
            if (type != typeof(Period))
                return null;

            return useIsoString
                ? new PeriodAsIsoStringMessagePackFormatter<TWriteBuffer, TReadBuffer>()
                : new PeriodAsIntArrayMessagePackFormatter<TWriteBuffer, TReadBuffer>();
        }
    }
}
