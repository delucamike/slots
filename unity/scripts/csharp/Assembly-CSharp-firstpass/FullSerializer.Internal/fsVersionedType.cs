using System;
using Il2CppDummyDll;

namespace FullSerializer.Internal;

[Token(Token = "0x2000042")]
public struct fsVersionedType
{
	[Token(Token = "0x400006E")]
	[FieldOffset(Offset = "0x0")]
	public fsVersionedType[] Ancestors;

	[Token(Token = "0x400006F")]
	[FieldOffset(Offset = "0x8")]
	public string VersionString;

	[Token(Token = "0x4000070")]
	[FieldOffset(Offset = "0x10")]
	public Type ModelType;

	[Token(Token = "0x6000184")]
	[Address(RVA = "0xD3CA7C", Offset = "0xD3CA7C", VA = "0xD3CA7C")]
	public object Migrate(object ancestorInstance)
	{
		return null;
	}

	[Token(Token = "0x6000185")]
	[Address(RVA = "0xD3CD50", Offset = "0xD3CD50", VA = "0xD3CD50", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x6000186")]
	[Address(RVA = "0xD3CD58", Offset = "0xD3CD58", VA = "0xD3CD58")]
	public static bool operator ==(fsVersionedType a, fsVersionedType b)
	{
		return default;
	}

	[Token(Token = "0x6000187")]
	[Address(RVA = "0xD3CD6C", Offset = "0xD3CD6C", VA = "0xD3CD6C")]
	public static bool operator !=(fsVersionedType a, fsVersionedType b)
	{
		return default;
	}

	[Token(Token = "0x6000188")]
	[Address(RVA = "0xD3CE08", Offset = "0xD3CE08", VA = "0xD3CE08", Slot = "0")]
	public override bool Equals(object obj)
	{
		return default;
	}

	[Token(Token = "0x6000189")]
	[Address(RVA = "0xD3CE40", Offset = "0xD3CE40", VA = "0xD3CE40", Slot = "2")]
	public override int GetHashCode()
	{
		return default;
	}
}
