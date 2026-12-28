using Il2CppDummyDll;

namespace Hsm;

[Token(Token = "0x200038D")]
internal class AttributeResetterT<T> : AttributeResetter
{
	[Token(Token = "0x40015C1")]
	[FieldOffset(Offset = "0x0")]
	private Attribute<T> mAttribute;

	[Token(Token = "0x40015C2")]
	[FieldOffset(Offset = "0x0")]
	private T mOriginalValue;

	[Token(Token = "0x60016AC")]
	public AttributeResetterT(Attribute<T> aAttribute)
	{
	}

	[Token(Token = "0x60016AD")]
	public override void Reset()
	{
	}
}
