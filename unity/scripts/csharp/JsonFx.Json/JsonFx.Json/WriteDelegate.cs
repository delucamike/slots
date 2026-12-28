using Il2CppDummyDll;

namespace JsonFx.Json;

[Token(Token = "0x200000F")]
public delegate void WriteDelegate<T>(JsonWriter writer, T value);
