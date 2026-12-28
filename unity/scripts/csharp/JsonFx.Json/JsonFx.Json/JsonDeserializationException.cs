using Il2CppDummyDll;

namespace JsonFx.Json;

[Token(Token = "0x2000008")]
public class JsonDeserializationException : JsonSerializationException
{
	[Token(Token = "0x4000009")]
	[FieldOffset(Offset = "0x60")]
	private int index;

	[Token(Token = "0x6000018")]
	[Address(RVA = "0x17A5098", Offset = "0x17A5098", VA = "0x17A5098")]
	public JsonDeserializationException(string message, int index)
	{
	}
}
