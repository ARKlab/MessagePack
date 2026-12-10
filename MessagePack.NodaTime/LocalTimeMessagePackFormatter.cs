// Copyright (c) ARK LTD. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for
// license information.
using NodaTime;

namespace MessagePack.NodaTime
{
    public sealed partial class LocalTimeAsNanosecondsMessagePackFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, LocalTime>
    {
        public void Initialize(MessagePackFormatterResolver resolver)
        {
        }

        public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, LocalTime value)
        {
            // Fixed width, as v3 wrote it.
            buffer.WriteForcedInt64(value.NanosecondOfDay);
        }

        public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref LocalTime value)
        {
            value = LocalTime.Midnight.PlusNanoseconds(buffer.ReadInt64());
        }
    }
}
