// Copyright (c) ARK LTD. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for
// license information.
using NodaTime;

namespace MessagePack.NodaTime
{
    public sealed partial class DurationAsNanosecondsMessagePackFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, Duration>
    {
        public void Initialize(MessagePackFormatterResolver resolver)
        {
        }

        public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, Duration value)
        {
            buffer.WriteInt64(value.ToInt64Nanoseconds());
        }

        public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref Duration value)
        {
            value = Duration.FromNanoseconds(buffer.ReadInt64());
        }
    }

    public sealed partial class DurationAsBclTicksMessagePackFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, Duration>
    {
        public void Initialize(MessagePackFormatterResolver resolver)
        {
        }

        public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, Duration value)
        {
            buffer.WriteInt64(value.BclCompatibleTicks);
        }

        public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref Duration value)
        {
            value = Duration.FromTicks(buffer.ReadInt64());
        }
    }
}
