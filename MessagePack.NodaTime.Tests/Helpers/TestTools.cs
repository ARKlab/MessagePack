// Copyright (c) ARK LTD. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for
// license information. 

namespace MessagePack.NodaTime.Tests.Helpers
{
    static class TestTools
    {
        public static T Convert<T>(T value)
        {
            return MessagePackSerializer.Deserialize<T>(MessagePackSerializer.Serialize(value, TestOptions.Options), TestOptions.Options);
        }

        public static async Task ThrowsInner<T>(Func<object> testCode) where T : Exception
        {
            var currex = Assert.Throws<Exception>(() => testCode.Invoke());

            while (currex != null && currex is not T)
                currex = currex.InnerException;

            await Assert.That(currex).IsNotNull().Because($"Exception of type {typeof(T).Name} must be thrown");
        }
    }
}
