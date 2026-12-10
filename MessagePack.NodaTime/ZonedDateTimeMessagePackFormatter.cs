// Copyright (c) ARK LTD. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for
// license information.
using NodaTime;

// The timestamp and string writes are this library's own wire format, which must not follow
// the resolver's DateTime or string configuration.
#pragma warning disable MsgPack104

namespace MessagePack.NodaTime
{
    public sealed partial class ZonedDateTimeMessagePackFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, ZonedDateTime>
    {
        public void Initialize(MessagePackFormatterResolver resolver)
        {
        }

        public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, ZonedDateTime value)
        {
            buffer.WriteArrayHeader(3);
            buffer.WriteTimestamp(DateTime.SpecifyKind(value.LocalDateTime.ToDateTimeUnspecified(), DateTimeKind.Utc));
            buffer.WriteForcedInt32(value.Offset.Seconds);
            buffer.WriteString(value.Zone.Id);
        }

        public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref ZonedDateTime value)
        {
            var count = buffer.ReadArrayHeader(ref state);
            if (count != 3)
                throw new MessagePackSerializationException("Invalid array count");

            var dt = LocalDateTime.FromDateTime(buffer.ReadTimestamp());
            var seconds = buffer.ReadInt32();
            var zoneId = buffer.ReadString()
                ?? throw new MessagePackSerializationException("ZoneId, 3rd member of array, cannot be null");

            try
            {
                value = new ZonedDateTime(dt, DateTimeZoneProviders.Tzdb[zoneId], Offset.FromSeconds(seconds));
            }
            catch (Exception ex) when (ex is ArgumentException or global::NodaTime.TimeZones.DateTimeZoneNotFoundException)
            {
                // The message of the inner exception may contain the zone id from the payload.
                throw new MessagePackSerializationException("Invalid ZonedDateTime: unknown zone, or offset not valid for the zone", ex);
            }
        }
    }
}
