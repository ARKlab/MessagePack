// Copyright (c) ARK LTD. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for
// license information. 
using NodaTime;

namespace MessagePack.NodaTime.Tests
{
    public class SystemDateTimeTests
    {
        [Test]
        public async Task LocalDateTimeToDateTime()
        {
            DateTime dt = new DateTime(2000, 1, 1, 1, 22, 33);
            LocalDateTime ldt = LocalDateTime.FromDateTime(dt);

            var localDateTimeBinary = MessagePackSerializer.Serialize(ldt, TestOptions.Options);
            var resultDateTime = MessagePackSerializer.Deserialize<DateTime>(localDateTimeBinary, TestOptions.Options);

            await Assert.That(resultDateTime).IsEqualTo(dt);
        }

        [Test]
        public async Task DateTimeToLocalDateTime()
        {
            var ldt = new LocalDateTime(2018, 5, 15, 0, 0);
            var dt = DateTime.SpecifyKind(ldt.ToDateTimeUnspecified(), DateTimeKind.Utc);

            var bin = MessagePackSerializer.Serialize(dt, TestOptions.Options);
            var res = MessagePackSerializer.Deserialize<LocalDateTime>(bin, TestOptions.Options);

            await Assert.That(res).IsEqualTo(ldt);
        }

        [Test]
        public async Task LocalDateTimeToLocalDate()
        {
            LocalDateTime ldt = new LocalDateTime(2016, 08, 21, 0, 0, 0, 0);

            var bin = MessagePackSerializer.Serialize(ldt, TestOptions.Options);
            var res = MessagePackSerializer.Deserialize<LocalDate>(bin, TestOptions.Options);

            await Assert.That(res).IsEqualTo(ldt.Date);
        }

        [Test]
        public async Task LocalDateTimeToLocalDateFailing()
        {
            LocalDateTime ldt = new LocalDateTime(2016, 08, 21, 0, 0, 0, 0).PlusNanoseconds(100);

            var bin = MessagePackSerializer.Serialize(ldt, TestOptions.Options);
            await Assert.That(() => MessagePackSerializer.Deserialize<LocalDate>(bin, TestOptions.Options))
                .ThrowsExactly<MessagePack.MessagePackSerializationException>();
        }

        [Test]
        public async Task DateTimeToLocalDate()
        {
            DateTime dt = new DateTime(1986, 12, 11, 0, 0, 0);

            var bin = MessagePackSerializer.Serialize(dt, TestOptions.Options);
            var res = MessagePackSerializer.Deserialize<LocalDate>(bin, TestOptions.Options);

            await Assert.That(res.ToDateTimeUnspecified()).IsEqualTo(dt.Date);
        }

        [Test]
        public async Task LocalDateToLocalDateTime()
        {
            LocalDate ld = new LocalDate(2000, 1, 1);

            LocalDateTime ldt = LocalDateTime.FromDateTime(new DateTime(2000, 1, 1));

            var bin = MessagePackSerializer.Serialize(ld, TestOptions.Options);
            var res = MessagePackSerializer.Deserialize<LocalDateTime>(bin, TestOptions.Options);

            await Assert.That(res).IsEqualTo(ldt);
        }

        [Test]
        public async Task DateTimeToLocalDateWithPrecisionLoss()
        {
            DateTime dt = new DateTime(2000, 1, 1, 0, 0, 1);

            await Assert.That(() =>
            MessagePackSerializer.Deserialize<LocalDate>(MessagePackSerializer.Serialize(dt, TestOptions.Options), TestOptions.Options))
            .ThrowsExactly<MessagePackSerializationException>().WithMessageContaining("should not contain time part", StringComparison.Ordinal);
        }

        [Test]
        public async Task LocalDateTimeToLocalDateWithPrecisionLoss()
        {
            LocalDateTime ldt = new LocalDateTime(2000, 1, 1, 0, 0, 0, 1);

            await Assert.That(() =>
            MessagePackSerializer.Deserialize<LocalDate>(MessagePackSerializer.Serialize(ldt, TestOptions.Options), TestOptions.Options))
            .ThrowsExactly<MessagePackSerializationException>().WithMessageContaining("should not contain time part", StringComparison.Ordinal);
        }

        [Test]
        [Skip("Fails due to Time being converted to UTC, goes back an hour")]
        public async Task DateTimeToLocalDateTime1()
        {            
            var ldt = new LocalDateTime(2018, 5, 15, 0, 0, 0);
            var dt = new DateTime(2018, 5, 15, 0, 0, 0);

            var bin = MessagePackSerializer.Serialize(dt, TestOptions.Options);
            var res = MessagePackSerializer.Deserialize<LocalDateTime>(bin, TestOptions.Options);

            await Assert.That(res).IsEqualTo(ldt);
        }
    }
}
