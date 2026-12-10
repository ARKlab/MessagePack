// Copyright (c) ARK LTD. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for
// license information. 
using NodaTime;
using System.Collections;

// These tests use local wall-clock time on purpose.
#pragma warning disable RS0030

namespace MessagePack.NodaTime.Tests
{
    public class LDT
    {
        public LocalDateTime Ldt { get; set; }
    }

    public class ContractlessTests
    {
        [Test]
        public async Task AnonType()
        {
            var o = new { Ldt = LocalDateTime.FromDateTime(DateTime.Now) };
            var bin = MessagePackSerializer.Serialize(o, TestOptions.Options);
            var res = MessagePackSerializer.Deserialize<object>(bin, TestOptions.Options);

            var abc = ((IEnumerable)res).Cast<KeyValuePair<object, object>>().First().Value;

            await Assert.That(abc).IsEqualTo(o.Ldt.ToDateTimeUnspecified()); // in DateTime format due to 'abc' being DateTime object
        }

        [Test]
        public async Task AnonTypeWithClassProperty()
        {
            var o = new { Ldt = LocalDateTime.FromDateTime(DateTime.Now) };
            var bin = MessagePackSerializer.Serialize(o, TestOptions.Options);
            var res = MessagePackSerializer.Deserialize<LDT>(bin, TestOptions.Options);

            await Assert.That(res.Ldt).IsEqualTo(o.Ldt);
        }

        [Test]
        [Skip("object cannot be serialized due to DateTime part of Nodatime type")]
        public async Task ObjectToDynamic()
        {
            object o = new ZonedDateTime();
            var bin = MessagePackSerializer.Serialize(o, TestOptions.Options);
            var res = MessagePackSerializer.Deserialize<dynamic>(bin, TestOptions.Options);

            await Assert.That((object)res).IsEqualTo(o);
        }

        [Test]
        public async Task ObjectToLDT()
        {
            object o = new LocalDateTime();
            var bin = MessagePackSerializer.Serialize(o, TestOptions.Options);
            var res = MessagePackSerializer.Deserialize<LocalDateTime>(bin, TestOptions.Options);

            await Assert.That((object)res).IsEqualTo(o);
        }

        [Test]
        public async Task ObjectToInstant()
        {
            object o = new Instant();
            var bin = MessagePackSerializer.Serialize(o, TestOptions.Options);
            var res = MessagePackSerializer.Deserialize<Instant>(bin, TestOptions.Options);

            await Assert.That((object)res).IsEqualTo(o);
        }

        [Test]
        public async Task DynamicToLDT()
        {
            dynamic d = new LocalDate();
            var bin = MessagePackSerializer.Serialize(d, TestOptions.Options);
            var res = MessagePackSerializer.Deserialize<LocalDate>(bin, TestOptions.Options);
            await Assert.That((object)res).IsEqualTo((object)d);
        }

        [Test]
        [Skip("cannot be deserialized as dynamic")]
        public async Task ZonedDTToDynamic()
        {
            var d = new ZonedDateTime();
            var bin = MessagePackSerializer.Serialize(d, TestOptions.Options);
            var res = MessagePackSerializer.Deserialize<dynamic>(bin, TestOptions.Options);

            await Assert.That((object)res).IsEqualTo(d);
        }

        [Test]
        public async Task ObjectWithNonGeneric()
        {
            object o = new LocalDateTime();
            var bin = MessagePackSerializer.Serialize(o.GetType(), o, TestOptions.Options);
            var res = MessagePackSerializer.Deserialize(o.GetType(), bin, TestOptions.Options);

            await Assert.That(res).IsEqualTo(o);
        }
    }
}
