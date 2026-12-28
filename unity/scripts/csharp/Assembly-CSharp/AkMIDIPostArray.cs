using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20009E0")]
[AttributeAttribute(Name = "DefaultMemberAttribute", RVA = "0x85A918", Offset = "0x85A918")]
public class AkMIDIPostArray
{
	[Token(Token = "0x4003250")]
	[FieldOffset(Offset = "0x10")]
	private readonly int m_Count;

	[Token(Token = "0x4003251")]
	[FieldOffset(Offset = "0x14")]
	private readonly int SIZE_OF;

	[Token(Token = "0x4003252")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Buffer;

	// C# has no syntax for parameterized property 'Item'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: Token(Token = "0x170008B8")]
	[Token(Token = "0x60046B1")]
	[Address(RVA = "0xB336DC", Offset = "0xB336DC", VA = "0xB336DC")]
	public AkMIDIPost get_Item(int index)
	{
		return null;
	}

	[Token(Token = "0x60046B2")]
	[Address(RVA = "0xB33808", Offset = "0xB33808", VA = "0xB33808")]
	public void set_Item(int index, AkMIDIPost value)
	{
	}

	[Token(Token = "0x60046B0")]
	[Address(RVA = "0xB3361C", Offset = "0xB3361C", VA = "0xB3361C")]
	public AkMIDIPostArray(int size)
	{
	}

	[Token(Token = "0x60046B3")]
	[Address(RVA = "0xB33928", Offset = "0xB33928", VA = "0xB33928", Slot = "1")]
	~AkMIDIPostArray()
	{
	}

	[Token(Token = "0x60046B4")]
	[Address(RVA = "0xB339F0", Offset = "0xB339F0", VA = "0xB339F0")]
	public void PostOnEvent(uint in_eventID, GameObject gameObject)
	{
	}

	[Token(Token = "0x60046B5")]
	[Address(RVA = "0xB33AB0", Offset = "0xB33AB0", VA = "0xB33AB0")]
	public void PostOnEvent(uint in_eventID, GameObject gameObject, int count)
	{
	}

	[Token(Token = "0x60046B6")]
	[Address(RVA = "0xB33BC4", Offset = "0xB33BC4", VA = "0xB33BC4")]
	public IntPtr GetBuffer()
	{
		return default;
	}

	[Token(Token = "0x60046B7")]
	[Address(RVA = "0xB33BCC", Offset = "0xB33BCC", VA = "0xB33BCC")]
	public int Count()
	{
		return default;
	}

	[Token(Token = "0x60046B8")]
	[Address(RVA = "0xB337C4", Offset = "0xB337C4", VA = "0xB337C4")]
	private IntPtr GetObjectPtr(int index)
	{
		return default;
	}
}
