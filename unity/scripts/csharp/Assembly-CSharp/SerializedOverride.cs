using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x20007D3")]
public class SerializedOverride
{
	[Token(Token = "0x6002CAB")]
	[Address(RVA = "0x972AB8", Offset = "0x972AB8", VA = "0x972AB8")]
	public SerializedOverride()
	{
	}
}
[Serializable]
[Token(Token = "0x20007D4")]
public class SerializedOverride<T> : SerializedOverride
{
	[Token(Token = "0x400284B")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "FormerlySerializedAsAttribute", RVA = "0x84B800", Offset = "0x84B800")]
	public bool Enabled;

	[Token(Token = "0x400284C")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "FormerlySerializedAsAttribute", RVA = "0x84B838", Offset = "0x84B838")]
	public T Value;

	[Token(Token = "0x6002CAC")]
	public SerializedOverride()
	{
	}
}
