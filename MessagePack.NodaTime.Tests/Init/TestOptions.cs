// Copyright (c) ARK LTD. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for
// license information.
namespace MessagePack.NodaTime.Tests
{
    public static class TestOptions
    {
        // The v3 chain was Builtin, Attribute, SourceGenerated, Nodatime, DynamicEnumAsString, ContractlessStandard.
        public static readonly MessagePackSerializerOptions Options = new MessagePackSerializerOptions(
            MessagePackFormatterFactory.Combine(
                NodatimeFormatterFactory.Instance,
                new GenericEnumAsStringFormatterFactory(),
                MessagePackFormatterFactory.Default).WithContractless());
    }
}
