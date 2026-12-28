using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20009DD")]
public class AkChannelEmitterArray : IDisposable
{
	[Token(Token = "0x4003249")]
	[FieldOffset(Offset = "0x10")]
	public IntPtr m_Buffer;

	[Token(Token = "0x400324A")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Current;

	[Token(Token = "0x400324B")]
	[FieldOffset(Offset = "0x20")]
	private uint m_MaxCount;

	[Token(Token = "0x170008B6")]
	[field: Token(Token = "0x400324C")]
	[field: FieldOffset(Offset = "0x24")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A834", Offset = "0x85A834")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85A834", Offset = "0x85A834")]
	public uint Count
	{
		[Token(Token = "0x600469D")]
		[Address(RVA = "0x19870E0", Offset = "0x19870E0", VA = "0x19870E0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A870", Offset = "0x85A870")]
		get
		{
			return default;
		}
		[Token(Token = "0x600469E")]
		[Address(RVA = "0x19870D8", Offset = "0x19870D8", VA = "0x19870D8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A880", Offset = "0x85A880")]
		private set
		{
		}
	}

	[Token(Token = "0x600469C")]
	[Address(RVA = "0x1987044", Offset = "0x1987044", VA = "0x1987044")]
	public AkChannelEmitterArray(uint in_Count)
	{
	}

	[Token(Token = "0x600469F")]
	[Address(RVA = "0x19870E8", Offset = "0x19870E8", VA = "0x19870E8", Slot = "4")]
	public void Dispose()
	{
	}

	[Token(Token = "0x60046A0")]
	[Address(RVA = "0x198717C", Offset = "0x198717C", VA = "0x198717C", Slot = "1")]
	~AkChannelEmitterArray()
	{
	}

	[Token(Token = "0x60046A1")]
	[Address(RVA = "0x19871EC", Offset = "0x19871EC", VA = "0x19871EC")]
	public void Reset()
	{
	}

	[Token(Token = "0x60046A2")]
	[Address(RVA = "0x19871FC", Offset = "0x19871FC", VA = "0x19871FC")]
	public void Add(Vector3 in_Pos, Vector3 in_Forward, Vector3 in_Top, uint in_ChannelMask)
	{
	}
}
