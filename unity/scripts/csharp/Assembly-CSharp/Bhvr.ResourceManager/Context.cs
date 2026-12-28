using Il2CppDummyDll;

namespace Bhvr.ResourceManager;

[Token(Token = "0x200074F")]
public sealed class Context : DynamicEnum<Context>
{
	[Token(Token = "0x4002698")]
	[FieldOffset(Offset = "0x0")]
	public static readonly Context Default;

	[Token(Token = "0x4002699")]
	[FieldOffset(Offset = "0x8")]
	public static readonly Context Database;

	[Token(Token = "0x400269A")]
	[FieldOffset(Offset = "0x10")]
	public static readonly Context Scene;

	[Token(Token = "0x400269B")]
	[FieldOffset(Offset = "0x18")]
	public static readonly Context Popup;

	[Token(Token = "0x600292F")]
	[Address(RVA = "0x192974C", Offset = "0x192974C", VA = "0x192974C")]
	public Context()
	{
	}
}
