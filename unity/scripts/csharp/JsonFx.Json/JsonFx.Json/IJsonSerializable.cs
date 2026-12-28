using Il2CppDummyDll;

namespace JsonFx.Json;

[Token(Token = "0x2000002")]
public interface IJsonSerializable
{
	[Token(Token = "0x6000001")]
	void WriteJson(JsonWriter writer);
}
