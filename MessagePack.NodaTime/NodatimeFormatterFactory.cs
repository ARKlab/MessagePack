// Copyright (c) ARK LTD. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for
// license information.
using MessagePack.Formatters;
using NodaTime;
#if !NET9_0_OR_GREATER
using SerializerFoundation;
#endif

namespace MessagePack.NodaTime
{
    /// <summary>
    /// Serves the NodaTime formatters. Put it before the default chain:
    /// <c>MessagePackFormatterFactory.Combine(NodatimeFormatterFactory.Instance, MessagePackFormatterFactory.Default)</c>.
    /// </summary>
    public sealed partial class NodatimeFormatterFactory : MessagePackFormatterFactory
    {
        /// <summary>Shared instance.</summary>
        public static readonly NodatimeFormatterFactory Instance = new NodatimeFormatterFactory();

        /// <summary>Creates the formatter for a supported NodaTime type, or returns null for any other type.</summary>
#if NET9_0_OR_GREATER
        public override object? CreateFormatter<TWriteBuffer, TReadBuffer>(Type type)
#else
        public object? CreateFormatter<TWriteBuffer, TReadBuffer>(Type type)
            where TWriteBuffer : struct, IWriteBuffer
            where TReadBuffer : struct, IReadBuffer
#endif
        {
            if (type == typeof(Instant)) return new InstantMessagePackFormatter<TWriteBuffer, TReadBuffer>();
            if (type == typeof(LocalDate)) return new LocalDateAsDatetimeMessagePackFormatter<TWriteBuffer, TReadBuffer>();
            if (type == typeof(LocalTime)) return new LocalTimeAsNanosecondsMessagePackFormatter<TWriteBuffer, TReadBuffer>();
            if (type == typeof(LocalDateTime)) return new LocalDateTimeAsDateTimeMessagePackFormatter<TWriteBuffer, TReadBuffer>();
            if (type == typeof(Offset)) return new OffsetMessagePackFormatter<TWriteBuffer, TReadBuffer>();
            if (type == typeof(Period)) return new PeriodAsIntArrayMessagePackFormatter<TWriteBuffer, TReadBuffer>();
            if (type == typeof(Duration)) return new DurationAsBclTicksMessagePackFormatter<TWriteBuffer, TReadBuffer>();
            if (type == typeof(OffsetDateTime)) return new OffsetDateTimeMessagePackFormatter<TWriteBuffer, TReadBuffer>();
            if (type == typeof(ZonedDateTime)) return new ZonedDateTimeMessagePackFormatter<TWriteBuffer, TReadBuffer>();

            if (type == typeof(Instant?)) return new NullableFormatter<TWriteBuffer, TReadBuffer, Instant>();
            if (type == typeof(LocalDate?)) return new NullableFormatter<TWriteBuffer, TReadBuffer, LocalDate>();
            if (type == typeof(LocalTime?)) return new NullableFormatter<TWriteBuffer, TReadBuffer, LocalTime>();
            if (type == typeof(LocalDateTime?)) return new NullableFormatter<TWriteBuffer, TReadBuffer, LocalDateTime>();
            if (type == typeof(Offset?)) return new NullableFormatter<TWriteBuffer, TReadBuffer, Offset>();
            if (type == typeof(Duration?)) return new NullableFormatter<TWriteBuffer, TReadBuffer, Duration>();
            if (type == typeof(OffsetDateTime?)) return new NullableFormatter<TWriteBuffer, TReadBuffer, OffsetDateTime>();
            if (type == typeof(ZonedDateTime?)) return new NullableFormatter<TWriteBuffer, TReadBuffer, ZonedDateTime>();

            return null;
        }
    }
}
