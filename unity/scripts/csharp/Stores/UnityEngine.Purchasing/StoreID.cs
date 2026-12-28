using System;
using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Serializable]
[Token(Token = "0x2000060")]
public class StoreID
{
	[Token(Token = "0x4000105")]
	[FieldOffset(Offset = "0x10")]
	public string store;

	[Token(Token = "0x4000106")]
	[FieldOffset(Offset = "0x18")]
	public string id;
}
