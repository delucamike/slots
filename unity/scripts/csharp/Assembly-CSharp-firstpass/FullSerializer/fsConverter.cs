using System;
using Il2CppDummyDll;

namespace FullSerializer;

[Token(Token = "0x2000026")]
public abstract class fsConverter : fsBaseConverter
{
	[Token(Token = "0x60000B2")]
	[Address(RVA = "0xD2137C", Offset = "0xD2137C", VA = "0xD2137C")]
	protected fsConverter()
	{
	}

	[Token(Token = "0x60000B3")]
	public abstract bool CanProcess(Type type);
}
