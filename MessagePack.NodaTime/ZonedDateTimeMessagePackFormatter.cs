// Copyright (c) ARK LTD. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for
// license information.
using NodaTime;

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
            var off = Offset.FromSeconds(buffer.ReadInt32());
            var zoneId = buffer.ReadString()
                ?? throw new MessagePackSerializationException("ZoneId, 3rd member of array, cannot be null");

            value = new ZonedDateTime(dt, DateTimeZoneProviders.Tzdb[zoneId], off);
        }
    }
}
