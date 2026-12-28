using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002F2")]
public class SerializedStickySymbols : SerializedParent<SerializedStickySymbols>
{
	[Serializable]
	[Token(Token = "0x20002F3")]
	public class StickiedSymbol
	{
		[Token(Token = "0x400116D")]
		private const int _kIllimitedDuration = 9999;

		[Token(Token = "0x400116E")]
		[FieldOffset(Offset = "0x10")]
		public string SymbolId;

		[Token(Token = "0x400116F")]
		[FieldOffset(Offset = "0x18")]
		public int Counter;

		[Token(Token = "0x4001170")]
		[FieldOffset(Offset = "0x1C")]
		public int ReelIndex;

		[Token(Token = "0x4001171")]
		[FieldOffset(Offset = "0x20")]
		public int CellIndex;

		[Token(Token = "0x4001172")]
		[FieldOffset(Offset = "0x24")]
		private bool _illimited;

		[Token(Token = "0x170001F3")]
		public bool Illimited
		{
			[Token(Token = "0x600123C")]
			[Address(RVA = "0x9763E8", Offset = "0x9763E8", VA = "0x9763E8")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x600123B")]
		[Address(RVA = "0x976388", Offset = "0x976388", VA = "0x976388")]
		public StickiedSymbol(string symbolId, long duration, int reelIndex, int cellIndex)
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20002F4")]
	public class StickiedSymbolsSave
	{
		[Token(Token = "0x4001173")]
		[FieldOffset(Offset = "0x10")]
		public string SlotId;

		[Token(Token = "0x4001174")]
		[FieldOffset(Offset = "0x18")]
		public List<StickiedSymbol>[] StickiedSymbolsPerBet;

		[Token(Token = "0x600123D")]
		[Address(RVA = "0x97609C", Offset = "0x97609C", VA = "0x97609C")]
		public StickiedSymbolsSave(string slotId)
		{
		}

		[Token(Token = "0x600123E")]
		[Address(RVA = "0x9761D4", Offset = "0x9761D4", VA = "0x9761D4")]
		public void UpdateStickiedSymbols(int betIndex, List<StickiedSymbol> stickiedSymbols)
		{
		}

		[Token(Token = "0x600123F")]
		[Address(RVA = "0x9763F0", Offset = "0x9763F0", VA = "0x9763F0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}
	}

	[Token(Token = "0x400116A")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x82F900", Offset = "0x82F900")]
	private List<StickiedSymbolsSave> _stickiedSymbolsSaves;

	[Token(Token = "0x400116B")]
	[FieldOffset(Offset = "0x30")]
	private List<StickiedSymbol> _defaultStickiedSymbols;

	[Token(Token = "0x400116C")]
	[FieldOffset(Offset = "0x38")]
	private BetTables _betTables;

	[Token(Token = "0x6001235")]
	[Address(RVA = "0x975C04", Offset = "0x975C04", VA = "0x975C04")]
	public SerializedStickySymbols()
	{
	}

	[Token(Token = "0x6001236")]
	[Address(RVA = "0x975D00", Offset = "0x975D00", VA = "0x975D00", Slot = "9")]
	protected override void CreateDefault()
	{
	}

	[Token(Token = "0x6001237")]
	[Address(RVA = "0x975D7C", Offset = "0x975D7C", VA = "0x975D7C")]
	public void SaveStickiedSymbolsForBet(string slotId, long bet, List<StickiedSymbol> stickiedSymbols)
	{
	}

	[Token(Token = "0x6001238")]
	[Address(RVA = "0x976250", Offset = "0x976250", VA = "0x976250")]
	public List<StickiedSymbol> GetStickiedSymbolsForBet(string slotId, long bet)
	{
		return null;
	}

	[Token(Token = "0x6001239")]
	[Address(RVA = "0x975FD0", Offset = "0x975FD0", VA = "0x975FD0")]
	private StickiedSymbolsSave GetStickiedSymbolsSave(string slotId)
	{
		return null;
	}

	[Token(Token = "0x600123A")]
	[Address(RVA = "0x9760C8", Offset = "0x9760C8", VA = "0x9760C8")]
	private int GetBetIndex(string slotId, long bet)
	{
		return default;
	}
}
