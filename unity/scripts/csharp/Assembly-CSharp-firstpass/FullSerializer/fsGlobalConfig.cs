using Il2CppDummyDll;

namespace FullSerializer;

[Token(Token = "0x2000023")]
public static class fsGlobalConfig
{
	[Token(Token = "0x4000020")]
	[FieldOffset(Offset = "0x0")]
	public static bool IsCaseSensitive;

	[Token(Token = "0x4000021")]
	[FieldOffset(Offset = "0x1")]
	public static bool AllowInternalExceptions;

	[Token(Token = "0x4000022")]
	[FieldOffset(Offset = "0x8")]
	public static string InternalFieldPrefix;
}
