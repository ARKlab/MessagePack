// Copyright (c) ARK LTD. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for
// license information.
using NodaTime;

namespace MessagePack.NodaTime
{
    public sealed partial class OffsetMessagePackFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, Offset>
    {
        public void Initialize(MessagePackFormatterResolver resolver)
        {
        }

        public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, Offset value)
        {
            // Fixed width, as v3 wrote it.
            buffer.WriteForcedInt32(value.Seconds);
        }

        public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref Offset value)
        {
            var seconds = buffer.ReadInt32();
            try
            {
                value = Offset.FromSeconds(seconds);
            }
            catch (ArgumentException ex)
            {
                throw new MessagePackSerializationException($"Invalid Offset of {seconds} seconds", ex);
            }
        }
    }
}
