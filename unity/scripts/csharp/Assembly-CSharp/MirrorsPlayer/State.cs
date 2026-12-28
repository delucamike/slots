using System.Collections.Generic;
using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006F0")]
public class State
{
	[Token(Token = "0x40025B9")]
	[FieldOffset(Offset = "0x10")]
	public string PlayerId;

	[Token(Token = "0x40025BA")]
	[FieldOffset(Offset = "0x18")]
	public string StateName;

	[Token(Token = "0x40025BB")]
	[FieldOffset(Offset = "0x20")]
	public int Version;

	[Token(Token = "0x40025BC")]
	[FieldOffset(Offset = "0x24")]
	public int SchemaVersion;

	[Token(Token = "0x40025BD")]
	[FieldOffset(Offset = "0x28")]
	public Dictionary<string, object> Data;

	[Token(Token = "0x6002721")]
	[Address(RVA = "0xAAA7EC", Offset = "0xAAA7EC", VA = "0xAAA7EC")]
	public State()
	{
	}

	[Token(Token = "0x6002722")]
	[Address(RVA = "0xAAA874", Offset = "0xAAA874", VA = "0xAAA874")]
	public static State FromJson(string json)
	{
		return null;
	}

	[Token(Token = "0x6002723")]
	[Address(RVA = "0xAAA8E8", Offset = "0xAAA8E8", VA = "0xAAA8E8")]
	public string ToJson()
	{
		return null;
	}

	[Token(Token = "0x6002724")]
	[Address(RVA = "0xAAA8F0", Offset = "0xAAA8F0", VA = "0xAAA8F0")]
	public static string ToJson(State state)
	{
		return null;
	}

	[Token(Token = "0x6002725")]
	[Address(RVA = "0xAAA95C", Offset = "0xAAA95C", VA = "0xAAA95C", Slot = "3")]
	public override string ToString()
	{
		return null;
	}
}
