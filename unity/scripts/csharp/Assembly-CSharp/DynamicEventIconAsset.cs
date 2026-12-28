using System;
using Bhvr.ResourceManager;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x20003D3")]
public class DynamicEventIconAsset
{
	[Token(Token = "0x40016CB")]
	[FieldOffset(Offset = "0x10")]
	public string IconID;

	[Token(Token = "0x40016CC")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "SoftReferenceAttribute", RVA = "0x837A40", Offset = "0x837A40")]
	public SoftReference IconImageRef;

	[Token(Token = "0x40016CD")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "SoftReferenceAttribute", RVA = "0x837AA4", Offset = "0x837AA4")]
	public SoftReference SmallImageRef;

	[Token(Token = "0x6001810")]
	[Address(RVA = "0x9324B4", Offset = "0x9324B4", VA = "0x9324B4")]
	public DynamicEventIconAsset()
	{
	}
}
