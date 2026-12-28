using FullSerializer;
using Il2CppDummyDll;

[Token(Token = "0x200050D")]
public class FullSerializerJsonWriter
{
	[Token(Token = "0x4001E39")]
	[FieldOffset(Offset = "0x0")]
	private static readonly fsSerializer sSerializer;

	[Token(Token = "0x6001F3E")]
	[Address(RVA = "0x18F97A0", Offset = "0x18F97A0", VA = "0x18F97A0")]
	public FullSerializerJsonWriter()
	{
	}

	[Token(Token = "0x6001F3F")]
	public static T ReadFromJsonFile<T>(string pathToResources)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6001F40")]
	public static void SerializeToJsonFile<T>(T data, string writePath)
	{
	}
}
