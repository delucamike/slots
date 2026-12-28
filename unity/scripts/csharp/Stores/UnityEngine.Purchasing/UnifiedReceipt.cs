using System;
using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Serializable]
[Token(Token = "0x2000070")]
public class UnifiedReceipt
{
	[Token(Token = "0x4000155")]
	[FieldOffset(Offset = "0x10")]
	public string Payload;

	[Token(Token = "0x6000197")]
	[Address(RVA = "0x19AD8B4", Offset = "0x19AD8B4", VA = "0x19AD8B4")]
	public UnifiedReceipt()
	{
	}
}
