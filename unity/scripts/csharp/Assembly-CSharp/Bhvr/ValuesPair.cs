using Il2CppDummyDll;

namespace Bhvr;

[Token(Token = "0x20007DD")]
public class ValuesPair<T, U>
{
	[Token(Token = "0x4002853")]
	[FieldOffset(Offset = "0x0")]
	public T first;

	[Token(Token = "0x4002854")]
	[FieldOffset(Offset = "0x0")]
	public U second;

	[Token(Token = "0x6002CC3")]
	public ValuesPair()
	{
	}

	[Token(Token = "0x6002CC4")]
	public ValuesPair(T first, U second)
	{
	}
}
