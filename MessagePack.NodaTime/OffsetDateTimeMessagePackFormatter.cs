// Copyright (c) ARK LTD. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for
// license information.
using NodaTime;

namespace MessagePack.NodaTime
{
    public sealed partial class OffsetDateTimeMessagePackFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, OffsetDateTime>
    {
        public void Initialize(MessagePackFormatterResolver resolver)
        {
        }

        public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, OffsetDateTime value)
        {
            buffer.WriteArrayHeader(2);
            buffer.WriteTimestamp(DateTime.SpecifyKind(value.LocalDateTime.ToDateTimeUnspecified(), DateTimeKind.Utc));
            buffer.WriteForcedInt32(value.Offset.Seconds);
        }

        public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref OffsetDateTime value)
        {
            var count = buffer.ReadArrayHeader(ref state);
            if (count != 2)
                throw new MessagePackSerializationException("Invalid array count");

            var dt = LocalDateTime.FromDateTime(buffer.ReadTimestamp());
            var off = Offset.FromSeconds(buffer.ReadInt32());
            value = new OffsetDateTime(dt, off);
        }
    }
}
