// Copyright (c) ARK LTD. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for
// license information.
using NodaTime;
using NodaTime.Text;

// The timestamp and string writes are this library's own wire format, which must not follow
// the resolver's DateTime or string configuration.
#pragma warning disable MsgPack104

namespace MessagePack.NodaTime
{
    public sealed partial class PeriodAsIsoStringMessagePackFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, Period?>
    {
        public void Initialize(MessagePackFormatterResolver resolver)
        {
        }

        public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, Period? value)
        {
            if (value == null)
            {
                buffer.WriteNil();
                return;
            }

            buffer.WriteString(PeriodPattern.Roundtrip.Format(value));
        }

        public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref Period? value)
        {
            if (buffer.TryReadNil())
            {
                value = null;
                return;
            }

            var s = buffer.ReadString();
            value = s switch
            {
                null => null,
                "" => Period.Zero,
                _ => _parse(s),
            };
        }

        private static Period _parse(string s)
        {
            var result = PeriodPattern.Roundtrip.Parse(s);
            if (!result.Success)
                throw new MessagePackSerializationException("Invalid ISO Period", result.Exception);

            return result.Value;
        }
    }

    public sealed partial class PeriodAsIntArrayMessagePackFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, Period?>
    {
        public void Initialize(MessagePackFormatterResolver resolver)
        {
        }

        public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, Period? value)
        {
            if (value == null)
            {
                buffer.WriteNil();
                return;
            }

            // Fixed width, as v3 wrote it.
            buffer.WriteArrayHeader(10);
            buffer.WriteForcedInt32(value.Years);
            buffer.WriteForcedInt32(value.Months);
            buffer.WriteForcedInt32(value.Weeks);
            buffer.WriteForcedInt32(value.Days);
            buffer.WriteForcedInt64(value.Hours);
            buffer.WriteForcedInt64(value.Minutes);
            buffer.WriteForcedInt64(value.Seconds);
            buffer.WriteForcedInt64(value.Milliseconds);
            buffer.WriteForcedInt64(value.Ticks);
            buffer.WriteForcedInt64(value.Nanoseconds);
        }

        public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref Period? value)
        {
            if (buffer.TryReadNil())
            {
                value = null;
                return;
            }

            var count = buffer.ReadArrayHeader(ref state);
            if (count != 10)
                throw new MessagePackSerializationException("Invalid array count");

            value = new PeriodBuilder()
            {
                Years = buffer.ReadInt32(),
                Months = buffer.ReadInt32(),
                Weeks = buffer.ReadInt32(),
                Days = buffer.ReadInt32(),
                Hours = buffer.ReadInt64(),
                Minutes = buffer.ReadInt64(),
                Seconds = buffer.ReadInt64(),
                Milliseconds = buffer.ReadInt64(),
                Ticks = buffer.ReadInt64(),
                Nanoseconds = buffer.ReadInt64(),
            }
            .Build();
        }
    }
}
