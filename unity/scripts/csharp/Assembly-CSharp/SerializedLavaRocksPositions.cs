using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002EA")]
public class SerializedLavaRocksPositions : SerializedParent<SerializedLavaRocksPositions>
{
	[Serializable]
	[Token(Token = "0x20002EB")]
	public class LavaRocksSave
	{
		[Token(Token = "0x400115C")]
		[FieldOffset(Offset = "0x10")]
		public string SlotId;

		[Token(Token = "0x400115D")]
		[FieldOffset(Offset = "0x18")]
		public List<int>[] LavaRocksPositionsPerBetIndex;

		[Token(Token = "0x6001218")]
		[Address(RVA = "0x96D844", Offset = "0x96D844", VA = "0x96D844")]
		public LavaRocksSave(string slotId)
		{
		}
	}

	[Token(Token = "0x400115A")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x82F78C", Offset = "0x82F78C")]
	private List<LavaRocksSave> _rocksSave;

	[Token(Token = "0x400115B")]
	[FieldOffset(Offset = "0x30")]
	private BetTables _betTables;

	[Token(Token = "0x6001212")]
	[Address(RVA = "0x96D1F8", Offset = "0x96D1F8", VA = "0x96D1F8")]
	public SerializedLavaRocksPositions()
	{
	}

	[Token(Token = "0x6001213")]
	[Address(RVA = "0x96D270", Offset = "0x96D270", VA = "0x96D270", Slot = "9")]
	protected override void CreateDefault()
	{
	}

	[Token(Token = "0x6001214")]
	[Address(RVA = "0x96D2CC", Offset = "0x96D2CC", VA = "0x96D2CC")]
	public void SaveWildReelsReserveRockIndexesForBet(string slotId, long bet, List<int> rockIndexes)
	{
	}

	[Token(Token = "0x6001215")]
	[Address(RVA = "0x96D374", Offset = "0x96D374", VA = "0x96D374")]
	public List<int> GetWildReelsReserveRockIndexesForBet(string slotId, long bet)
	{
		return null;
	}

	[Token(Token = "0x6001216")]
	[Address(RVA = "0x96D4DC", Offset = "0x96D4DC", VA = "0x96D4DC")]
	private LavaRocksSave CreateSave(string slotId)
	{
		return null;
	}

	[Token(Token = "0x6001217")]
	[Address(RVA = "0x96D738", Offset = "0x96D738", VA = "0x96D738")]
	private int GetBetIndex(string slotId, long bet)
	{
		return default;
	}
}
