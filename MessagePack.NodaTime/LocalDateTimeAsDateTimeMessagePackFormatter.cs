// Copyright (c) ARK LTD. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for
// license information.
using NodaTime;

// The timestamp and string writes are this library's own wire format, which must not follow
// the resolver's DateTime or string configuration.
#pragma warning disable MsgPack104

namespace MessagePack.NodaTime
{
    public sealed partial class LocalDateTimeAsDateTimeMessagePackFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, LocalDateTime>
    {
        public void Initialize(MessagePackFormatterResolver resolver)
        {
        }

        public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, LocalDateTime value)
        {
            buffer.WriteTimestamp(DateTime.SpecifyKind(value.ToDateTimeUnspecified(), DateTimeKind.Utc)); // cast to UTC to permit roundtrip
        }

        public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref LocalDateTime value)
        {
            value = LocalDateTime.FromDateTime(buffer.ReadTimestamp());
        }
    }
}
