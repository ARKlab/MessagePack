// Copyright (c) ARK LTD. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for
// license information.
using NodaTime;

// The timestamp and string writes are this library's own wire format, which must not follow
// the resolver's DateTime or string configuration.
#pragma warning disable MsgPack104

namespace MessagePack.NodaTime
{
    // Not interoperable: a NodaTime-specific extension type.
    public sealed partial class LocalDateAsExtMessagePackFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, LocalDate>
    {
        // copied from Nodatime code as this details are not exposed even if they would be great for serialization
        private const int _calendarBits = 6; // Up to 64 calendars.
        private const int _dayBits = 6;   // Up to 64 days in a month.
        private const int _monthBits = 5; // Up to 32 months per year.
        private const int _yearBits = 15; // 32K range; only need -10K to +10K.
        private const int _calendarDayBits = _calendarBits + _dayBits;
        private const int _calendarDayMonthBits = _calendarDayBits + _monthBits;

        private const int _calendarMask = (1 << _calendarBits) - 1;
        private const int _dayMask = ((1 << _dayBits) - 1) << _calendarBits;
        private const int _monthMask = ((1 << _monthBits) - 1) << _calendarDayBits;
        private const int _yearMask = ((1 << _yearBits) - 1) << _calendarDayMonthBits;

        public void Initialize(MessagePackFormatterResolver resolver)
        {
        }

        public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, LocalDate value)
        {
            // The calendar bits are always 0 on the wire, so only ISO dates round-trip.
            if (value.Calendar != CalendarSystem.Iso)
                throw new MessagePackSerializationException($"Only ISO calendar dates can be serialized as an extension, found {value.Calendar.Id}");

            var v = unchecked((uint)(
                ((value.Year - 1) << _calendarDayMonthBits) |
                ((value.Month - 1) << _calendarDayBits) |
                ((value.Day - 1) << _calendarBits)));

            buffer.WriteExtHeader(NodatimeMessagePackExtensionTypeCode.LocalDate, 4);
            buffer.WriteRaw([(byte)(v >> 24), (byte)(v >> 16), (byte)(v >> 8), (byte)v]);
        }

        public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref LocalDate value)
        {
            var (typeCode, length) = buffer.ReadExtHeader();
            if (typeCode != NodatimeMessagePackExtensionTypeCode.LocalDate || length != 4)
                throw new MessagePackSerializationException($"Expected LocalDate extension ({NodatimeMessagePackExtensionTypeCode.LocalDate}, 4 bytes), found type {typeCode} with {length} bytes");

            if (!buffer.TryGetSpan(4, out var span))
                throw new MessagePackSerializationException("Unexpected end of data in LocalDate extension");

            var v = (span[0] << 24) | (span[1] << 16) | (span[2] << 8) | span[3];
            buffer.Advance(4);

            if ((v & _calendarMask) != 0)
                throw new MessagePackSerializationException($"Only ISO calendar dates are supported, found calendar tag {v & _calendarMask}");

            try
            {
                value = new LocalDate(
                    ((v & _yearMask) >> _calendarDayMonthBits) + 1,
                    ((v & _monthMask) >> _calendarDayBits) + 1,
                    ((v & _dayMask) >> _calendarBits) + 1);
            }
            catch (ArgumentException ex)
            {
                throw new MessagePackSerializationException("Invalid LocalDate extension", ex);
            }
        }
    }

    // Supported
    public sealed partial class LocalDateAsDatetimeMessagePackFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, LocalDate>
    {
        public void Initialize(MessagePackFormatterResolver resolver)
        {
        }

        public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, LocalDate value)
        {
            buffer.WriteTimestamp(DateTime.SpecifyKind(value.ToDateTimeUnspecified(), DateTimeKind.Utc));
        }

        public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref LocalDate value)
        {
            var dt = buffer.ReadTimestamp();
            var ldt = LocalDateTime.FromDateTime(dt);

            if (ldt.TimeOfDay != LocalTime.Midnight)
                throw new MessagePackSerializationException($"Local Date should not contain time part. Found {ldt.TimeOfDay} instead of midnight");

            value = ldt.Date;
        }
    }
}
