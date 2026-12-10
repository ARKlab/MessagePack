// Copyright (c) ARK LTD. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for
// license information. 
using MessagePack.Formatters;
using NodaTime;

namespace MessagePack.NodaTime
{
    // Not interoperable
    [ExcludeFormatterFromSourceGeneratedResolver]
    public sealed class LocalDateAsExtMessagePackFormatter : IMessagePackFormatter<LocalDate>
    {
        public static readonly LocalDateAsExtMessagePackFormatter Instance = new LocalDateAsExtMessagePackFormatter();

        // copied from Nodatime code as this details are not exposed even if they would be great for serialization
        internal const int _calendarBits = 6; // Up to 64 calendars.
        internal const int _dayBits = 6;   // Up to 64 days in a month.
        internal const int _monthBits = 5; // Up to 32 months per year.
        internal const int _yearBits = 15; // 32K range; only need -10K to +10K.
        internal const int _calendarDayBits = _calendarBits + _dayBits;
        internal const int _calendarDayMonthBits = _calendarDayBits + _monthBits;

        internal const int _calendarMask = (1 << _calendarBits) - 1;
        internal const int _dayMask = ((1 << _dayBits) - 1) << _calendarBits;
        internal const int _monthMask = ((1 << _monthBits) - 1) << _calendarDayBits;
        internal const int _yearMask = ((1 << _yearBits) - 1) << _calendarDayMonthBits;

        public void Serialize(ref MessagePackWriter writer, LocalDate value, MessagePackSerializerOptions options)
        {
            uint v = 0;
            unchecked
            {
                v = (uint)(
                        ((value.Year - 1) << _calendarDayMonthBits) |
                        ((value.Month - 1) << _calendarDayBits) |
                        ((value.Day - 1) << _calendarBits) |
                        0
                    );
            }
            byte[] b = { MessagePackCode.FixExt4
                          , unchecked((byte)NodatimeMessagePackExtensionTypeCode.LocalDate)
                          , unchecked((byte)(v >> 24))
                          , unchecked((byte)(v >> 16))
                          , unchecked((byte)(v >> 8))
                          , unchecked((byte)v)
                };

            writer.WriteRaw(b);
        }

        public LocalDate Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
        {
            var v = reader.ReadInt32();
            var year = unchecked(((v & _yearMask) >> _calendarDayMonthBits) + 1);
            var month = unchecked(((v & _monthMask) >> _calendarDayBits) + 1);
            var day = unchecked(((v & _dayMask) >> _calendarBits) + 1);

            return new LocalDate(year, month, day);
        }
    }

    // Supported
    public sealed class LocalDateAsDatetimeMessagePackFormatter : IMessagePackFormatter<LocalDate>
    {
        public static readonly LocalDateAsDatetimeMessagePackFormatter Instance = new LocalDateAsDatetimeMessagePackFormatter();

        public LocalDate Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
        {
            var dt = reader.ReadDateTime();
            LocalDateTime ldt = LocalDateTime.FromDateTime(dt);

            if (ldt.TimeOfDay != LocalTime.Midnight)
                throw new InvalidOperationException($"Local Date should not contain time part. Found {ldt.TimeOfDay} instead of midnight");

            return LocalDate.FromDateTime(dt);
        }

        public void Serialize(ref MessagePackWriter writer, LocalDate value, MessagePackSerializerOptions options)
        {
            writer.Write(DateTime.SpecifyKind(value.ToDateTimeUnspecified(), DateTimeKind.Utc));
        }
    }
}
