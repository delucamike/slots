using System;
using Il2CppDummyDll;

namespace IGT.Game.Core.CompactSerialization;

[Serializable]
[Token(Token = "0x200084F")]
public class CompactSerializationException : Exception
{
	[Token(Token = "0x600315F")]
	[Address(RVA = "0x9C8D44", Offset = "0x9C8D44", VA = "0x9C8D44")]
	public CompactSerializationException(string message)
	{
	}

	[Token(Token = "0x6003160")]
	[Address(RVA = "0x9C8D4C", Offset = "0x9C8D4C", VA = "0x9C8D4C")]
	public CompactSerializationException(string message, Exception ex)
	{
	}
}
