using Il2CppDummyDll;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

[Token(Token = "0x200002C")]
internal class FakeUnityChannelConfiguration : IUnityChannelConfiguration, IStoreConfiguration
{
	[Token(Token = "0x17000012")]
	[field: Token(Token = "0x400008A")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x810CA8", Offset = "0x810CA8")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x810CA8", Offset = "0x810CA8")]
	public bool fetchReceiptPayloadOnPurchase
	{
		[Token(Token = "0x6000091")]
		[Address(RVA = "0x199F2CC", Offset = "0x199F2CC", VA = "0x199F2CC", Slot = "4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x810CE4", Offset = "0x810CE4")]
		set
		{
		}
	}

	[Token(Token = "0x6000092")]
	[Address(RVA = "0x199F2D8", Offset = "0x199F2D8", VA = "0x199F2D8")]
	public FakeUnityChannelConfiguration()
	{
	}
}
