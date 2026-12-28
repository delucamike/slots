using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x200005A")]
public class Cheat
{
	[Token(Token = "0x200005B")]
	public class CheatValue
	{
		[Token(Token = "0x400022A")]
		[FieldOffset(Offset = "0x10")]
		public bool Value;

		[Token(Token = "0x400022B")]
		[FieldOffset(Offset = "0x14")]
		public int CheatCount;

		[Token(Token = "0x6000340")]
		[Address(RVA = "0xA6D660", Offset = "0xA6D660", VA = "0xA6D660")]
		public CheatValue()
		{
		}
	}

	[Token(Token = "0x4000224")]
	public const string UnnamedId = "Unnamed Cheat";

	[Token(Token = "0x4000225")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "FormerlySerializedAsAttribute", RVA = "0x81B1F4", Offset = "0x81B1F4")]
	public string Id;

	[Token(Token = "0x4000226")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "FormerlySerializedAsAttribute", RVA = "0x81B22C", Offset = "0x81B22C")]
	public bool RegisterCheat;

	[Token(Token = "0x4000227")]
	[FieldOffset(Offset = "0x19")]
	[AttributeAttribute(Name = "FormerlySerializedAsAttribute", RVA = "0x81B264", Offset = "0x81B264")]
	public bool IsTrigger;

	[Token(Token = "0x4000228")]
	[FieldOffset(Offset = "0x1A")]
	public bool ForceActive;

	[Token(Token = "0x4000229")]
	[FieldOffset(Offset = "0x0")]
	private static Dictionary<string, CheatValue> _sValueReferences;

	[Token(Token = "0x1700003D")]
	public bool IsActivated
	{
		[Token(Token = "0x600033A")]
		[Address(RVA = "0xA6D288", Offset = "0xA6D288", VA = "0xA6D288")]
		get
		{
			return default;
		}
		[Token(Token = "0x600033B")]
		[Address(RVA = "0xA6D3B4", Offset = "0xA6D3B4", VA = "0xA6D3B4")]
		set
		{
		}
	}

	[Token(Token = "0x1700003E")]
	public static Dictionary<string, CheatValue> ValueReferences
	{
		[Token(Token = "0x600033E")]
		[Address(RVA = "0xA6D810", Offset = "0xA6D810", VA = "0xA6D810")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000339")]
	[Address(RVA = "0xA6D228", Offset = "0xA6D228", VA = "0xA6D228")]
	public Cheat()
	{
	}

	[Token(Token = "0x600033C")]
	[Address(RVA = "0xA6D4B8", Offset = "0xA6D4B8", VA = "0xA6D4B8")]
	public void Register()
	{
	}

	[Token(Token = "0x600033D")]
	[Address(RVA = "0xA6D668", Offset = "0xA6D668", VA = "0xA6D668")]
	public void Unregister()
	{
	}
}
