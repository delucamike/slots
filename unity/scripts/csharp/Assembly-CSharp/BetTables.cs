using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x200008E")]
public class BetTables : DesignDataHandler
{
	[Serializable]
	[Token(Token = "0x200008F")]
	public class BetTableDictionary : SerializedDictionary.Data<string>
	{
		[Serializable]
		[Token(Token = "0x2000090")]
		public new class Dictionary : Dictionary<BetTableDictionary>
		{
			[Token(Token = "0x600048D")]
			[Address(RVA = "0x1915420", Offset = "0x1915420", VA = "0x1915420")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x4000368")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public int Lines;

		[Token(Token = "0x4000369")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public List<long> BetIncrements;

		[Token(Token = "0x400036A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public List<int> InitialBetIndexes;

		[Token(Token = "0x400036B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public List<float> BetsMultiplier;

		[Token(Token = "0x600048C")]
		[Address(RVA = "0x191557C", Offset = "0x191557C", VA = "0x191557C")]
		public BetTableDictionary()
		{
		}
	}

	[Token(Token = "0x4000367")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	[SerializeField]
	[ReadOnly]
	private BetTableDictionary.Dictionary _betTable;

	[Token(Token = "0x6000485")]
	[Address(RVA = "0x1913A0C", Offset = "0x1913A0C", VA = "0x1913A0C")]
	public BetTables()
	{
	}

	[Token(Token = "0x6000486")]
	[Address(RVA = "0x1915048", Offset = "0x1915048", VA = "0x1915048")]
	public BetTableDictionary GetBetTable(string slotId)
	{
		return null;
	}

	[Token(Token = "0x6000487")]
	[Address(RVA = "0x19146F8", Offset = "0x19146F8", VA = "0x19146F8")]
	public int GetNumberOfLines(string slotId)
	{
		return default;
	}

	[Token(Token = "0x6000488")]
	[Address(RVA = "0x1914560", Offset = "0x1914560", VA = "0x1914560")]
	public List<long> GetAvailableBets(string slotId, long maxBet, [Optional] List<long> bets)
	{
		return null;
	}

	[Token(Token = "0x6000489")]
	[Address(RVA = "0x1915470", Offset = "0x1915470", VA = "0x1915470")]
	public int GetBetIndex(string slotId, long bet)
	{
		return default;
	}

	[Token(Token = "0x600048A")]
	[Address(RVA = "0x19143A4", Offset = "0x19143A4", VA = "0x19143A4")]
	public long GetBetValue(string slotId, int indexZeroBased)
	{
		return default;
	}

	[Token(Token = "0x600048B")]
	[Address(RVA = "0x1914A0C", Offset = "0x1914A0C", VA = "0x1914A0C")]
	public List<long> GetSortedInitialBets(string slotId)
	{
		return null;
	}
}
