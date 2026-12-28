using Il2CppDummyDll;

[Token(Token = "0x20007BC")]
public class BaseVisibilityAttribute : CustomHeightAttribute
{
	[Token(Token = "0x4002831")]
	[FieldOffset(Offset = "0x18")]
	public string Condition;

	[Token(Token = "0x4002832")]
	[FieldOffset(Offset = "0x20")]
	public int VariablesDepth;

	[Token(Token = "0x4002833")]
	[FieldOffset(Offset = "0x24")]
	public bool ReadOnly;

	[Token(Token = "0x4002834")]
	[FieldOffset(Offset = "0x25")]
	public bool ReadOnlyIfHidden;

	[Token(Token = "0x6002C66")]
	[Address(RVA = "0x1912B88", Offset = "0x1912B88", VA = "0x1912B88")]
	public BaseVisibilityAttribute()
	{
	}
}
