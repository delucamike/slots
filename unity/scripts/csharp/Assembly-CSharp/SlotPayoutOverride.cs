using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000138")]
public class SlotPayoutOverride
{
	[Serializable]
	[Token(Token = "0x2000139")]
	public class ForcedSymbolPayoutOverride
	{
		[Token(Token = "0x4000560")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private Vector2 _symbolPosition;

		[Token(Token = "0x4000561")]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		private string _replacementSymbol;

		[Token(Token = "0x170000A8")]
		public Vector2 SymbolPosition
		{
			[Token(Token = "0x600060E")]
			[Address(RVA = "0x189B770", Offset = "0x189B770", VA = "0x189B770")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x170000A9")]
		public string ReplacementSymbol
		{
			[Token(Token = "0x600060F")]
			[Address(RVA = "0x189B778", Offset = "0x189B778", VA = "0x189B778")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600060D")]
		[Address(RVA = "0x189B768", Offset = "0x189B768", VA = "0x189B768")]
		public ForcedSymbolPayoutOverride()
		{
		}
	}

	[Token(Token = "0x400055C")]
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	private string _name;

	[Token(Token = "0x400055D")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private int[] _forceReelStops;

	[Token(Token = "0x400055E")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private int _positionVariation;

	[Token(Token = "0x400055F")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private ForcedSymbolPayoutOverride[] _forcedSymbolReplacements;

	[Token(Token = "0x170000A4")]
	public string Name
	{
		[Token(Token = "0x6000609")]
		[Address(RVA = "0x189B748", Offset = "0x189B748", VA = "0x189B748")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000A5")]
	public int[] ForceReelStops
	{
		[Token(Token = "0x600060A")]
		[Address(RVA = "0x189B750", Offset = "0x189B750", VA = "0x189B750")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000A6")]
	public int PositionVariation
	{
		[Token(Token = "0x600060B")]
		[Address(RVA = "0x189B758", Offset = "0x189B758", VA = "0x189B758")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000A7")]
	public ForcedSymbolPayoutOverride[] ForcedSymbolReplacements
	{
		[Token(Token = "0x600060C")]
		[Address(RVA = "0x189B760", Offset = "0x189B760", VA = "0x189B760")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000608")]
	[Address(RVA = "0x189B740", Offset = "0x189B740", VA = "0x189B740")]
	public SlotPayoutOverride()
	{
	}
}
