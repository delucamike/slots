using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000010")]
public interface IAmazonConfiguration : IStoreConfiguration
{
	[Token(Token = "0x600002F")]
	void WriteSandboxJSON(HashSet<ProductDefinition> products);
}
