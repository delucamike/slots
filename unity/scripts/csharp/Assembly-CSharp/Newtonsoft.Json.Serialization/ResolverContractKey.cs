using System;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Serialization;

[Token(Token = "0x2000927")]
internal struct ResolverContractKey : IEquatable<ResolverContractKey>
{
	[Token(Token = "0x4002DFE")]
	[FieldOffset(Offset = "0x0")]
	private readonly Type _resolverType;

	[Token(Token = "0x4002DFF")]
	[FieldOffset(Offset = "0x8")]
	private readonly Type _contractType;

	[Token(Token = "0x6003A67")]
	[Address(RVA = "0xBBD068", Offset = "0xBBD068", VA = "0xBBD068")]
	public ResolverContractKey(Type resolverType, Type contractType)
	{
	}

	[Token(Token = "0x6003A68")]
	[Address(RVA = "0xBBD0CC", Offset = "0xBBD0CC", VA = "0xBBD0CC", Slot = "2")]
	public override int GetHashCode()
	{
		return default;
	}

	[Token(Token = "0x6003A69")]
	[Address(RVA = "0xBBD190", Offset = "0xBBD190", VA = "0xBBD190", Slot = "0")]
	public override bool Equals(object obj)
	{
		return default;
	}

	[Token(Token = "0x6003A6A")]
	[Address(RVA = "0xBBD198", Offset = "0xBBD198", VA = "0xBBD198", Slot = "4")]
	public bool Equals(ResolverContractKey other)
	{
		return default;
	}
}
