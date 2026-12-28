using Il2CppDummyDll;

namespace Newtonsoft.Json.Utilities;

[Token(Token = "0x2000958")]
internal class EnumValue<T> where T : struct
{
	[Token(Token = "0x4002E97")]
	[FieldOffset(Offset = "0x0")]
	private string _name;

	[Token(Token = "0x4002E98")]
	[FieldOffset(Offset = "0x0")]
	private T _value;

	[Token(Token = "0x170007A4")]
	public string Name
	{
		[Token(Token = "0x6003C8B")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170007A5")]
	public T Value
	{
		[Token(Token = "0x6003C8C")]
		get
		{
			//IL_0002: Expected VT, but got Obj
			return (T)null;
		}
	}

	[Token(Token = "0x6003C8A")]
	public EnumValue(string name, T value)
	{
	}
}
