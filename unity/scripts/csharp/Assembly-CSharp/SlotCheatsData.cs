using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20000F3")]
public class SlotCheatsData : ScriptableObject
{
	[Serializable]
	[Token(Token = "0x20000F4")]
	public class SlotCheat
	{
		[Serializable]
		[Token(Token = "0x20000F5")]
		public class ForceSymbolCheat
		{
			[Token(Token = "0x40004A9")]
			[FieldOffset(Offset = "0x10")]
			public Vector2 SymbolPosition;

			[Token(Token = "0x40004AA")]
			[FieldOffset(Offset = "0x18")]
			public string ReplacementSymbol;

			[Token(Token = "0x6000562")]
			[Address(RVA = "0x1884B9C", Offset = "0x1884B9C", VA = "0x1884B9C")]
			public ForceSymbolCheat()
			{
			}
		}

		[Token(Token = "0x40004A4")]
		[FieldOffset(Offset = "0x10")]
		public string Name;

		[Token(Token = "0x40004A5")]
		[FieldOffset(Offset = "0x18")]
		public bool IsTrigger;

		[Token(Token = "0x40004A6")]
		[FieldOffset(Offset = "0x20")]
		public List<int> ForceReelStops;

		[Token(Token = "0x40004A7")]
		[FieldOffset(Offset = "0x28")]
		public List<ForceSymbolCheat> ForcedSymbolReplacements;

		[NonSerialized]
		[Token(Token = "0x40004A8")]
		[FieldOffset(Offset = "0x30")]
		public Cheat MenuCheat;

		[Token(Token = "0x6000561")]
		[Address(RVA = "0x1884B8C", Offset = "0x1884B8C", VA = "0x1884B8C")]
		public SlotCheat()
		{
		}
	}

	[Token(Token = "0x40004A3")]
	[FieldOffset(Offset = "0x18")]
	public List<SlotCheat> Cheats;

	[Token(Token = "0x6000560")]
	[Address(RVA = "0x1884B84", Offset = "0x1884B84", VA = "0x1884B84")]
	public SlotCheatsData()
	{
	}
}
