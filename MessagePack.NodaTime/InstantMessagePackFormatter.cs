// Copyright (c) ARK LTD. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for
// license information.
using NodaTime;

namespace MessagePack.NodaTime
{
    public sealed partial class InstantMessagePackFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, Instant>
    {
        public void Initialize(MessagePackFormatterResolver resolver)
        {
        }

        public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, Instant value)
        {
            buffer.WriteTimestamp(value.ToDateTimeUtc());
        }

        public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref Instant value)
        {
            value = Instant.FromDateTimeUtc(buffer.ReadTimestamp());
        }
    }
}
