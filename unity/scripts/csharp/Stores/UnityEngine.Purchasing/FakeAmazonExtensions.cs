using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

[Token(Token = "0x200000F")]
public class FakeAmazonExtensions : IAmazonExtensions, IStoreExtension, IAmazonConfiguration, IStoreConfiguration
{
	[Token(Token = "0x600002D")]
	[Address(RVA = "0x199DBC0", Offset = "0x199DBC0", VA = "0x199DBC0", Slot = "4")]
	public void WriteSandboxJSON(HashSet<ProductDefinition> products)
	{
	}

	[Token(Token = "0x600002E")]
	[Address(RVA = "0x199DBC4", Offset = "0x199DBC4", VA = "0x199DBC4")]
	public FakeAmazonExtensions()
	{
	}
}
