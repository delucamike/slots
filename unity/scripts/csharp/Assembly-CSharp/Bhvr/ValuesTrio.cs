using Il2CppDummyDll;

namespace Bhvr;

[Token(Token = "0x20007DE")]
public class ValuesTrio<T, U, V>
{
	[Token(Token = "0x4002855")]
	[FieldOffset(Offset = "0x0")]
	public T first;

	[Token(Token = "0x4002856")]
	[FieldOffset(Offset = "0x0")]
	public U second;

	[Token(Token = "0x4002857")]
	[FieldOffset(Offset = "0x0")]
	public V third;

	[Token(Token = "0x6002CC5")]
	public ValuesTrio()
	{
	}

	[Token(Token = "0x6002CC6")]
	public ValuesTrio(T first, U second, V third)
	{
	}
}
