using Il2CppDummyDll;

namespace FullSerializer.Internal;

[Token(Token = "0x200003C")]
public struct fsOption<T>
{
	[Token(Token = "0x4000066")]
	[FieldOffset(Offset = "0x0")]
	private bool _hasValue;

	[Token(Token = "0x4000067")]
	[FieldOffset(Offset = "0x0")]
	private T _value;

	[Token(Token = "0x4000068")]
	[FieldOffset(Offset = "0x0")]
	public static fsOption<T> Empty;

	[Token(Token = "0x1700001A")]
	public bool HasValue
	{
		[Token(Token = "0x6000161")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700001B")]
	public bool IsEmpty
	{
		[Token(Token = "0x6000162")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700001C")]
	public T Value
	{
		[Token(Token = "0x6000163")]
		get
		{
			//IL_0002: Expected VT, but got Obj
			return (T)null;
		}
	}

	[Token(Token = "0x6000160")]
	public fsOption(T value)
	{
	}
}
[Token(Token = "0x200003D")]
public static class fsOption
{
	[Token(Token = "0x6000164")]
	public static fsOption<T> Just<T>(T value)
	{
		return default;
	}
}
