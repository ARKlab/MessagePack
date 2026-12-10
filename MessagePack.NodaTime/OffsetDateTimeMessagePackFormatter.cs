// Copyright (c) ARK LTD. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for
// license information.
using NodaTime;

// The timestamp and string writes are this library's own wire format, which must not follow
// the resolver's DateTime or string configuration.
#pragma warning disable MsgPack104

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
            var seconds = buffer.ReadInt32();
            try
            {
                value = new OffsetDateTime(dt, Offset.FromSeconds(seconds));
            }
            catch (ArgumentException ex)
            {
                throw new MessagePackSerializationException($"Invalid Offset of {seconds} seconds", ex);
            }
        }
    }
}
