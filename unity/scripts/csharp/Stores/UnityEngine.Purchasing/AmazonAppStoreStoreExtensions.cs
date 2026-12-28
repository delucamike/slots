using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

[Token(Token = "0x200000E")]
public class AmazonAppStoreStoreExtensions : IAmazonExtensions, IStoreExtension, IAmazonConfiguration, IStoreConfiguration
{
	[Token(Token = "0x400000F")]
	[FieldOffset(Offset = "0x10")]
	private AndroidJavaObject android;

	[Token(Token = "0x600002B")]
	[Address(RVA = "0x19984C8", Offset = "0x19984C8", VA = "0x19984C8")]
	public AmazonAppStoreStoreExtensions(AndroidJavaObject a)
	{
	}

	[Token(Token = "0x600002C")]
	[Address(RVA = "0x19984F4", Offset = "0x19984F4", VA = "0x19984F4", Slot = "4")]
	public void WriteSandboxJSON(HashSet<ProductDefinition> products)
	{
	}
}
