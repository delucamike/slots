using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002F0")]
public class SerializedRisingWildPositions : SerializedParent<SerializedRisingWildPositions>
{
	[Serializable]
	[Token(Token = "0x20002F1")]
	public class WildsSave
	{
		[Token(Token = "0x4001168")]
		[FieldOffset(Offset = "0x10")]
		public string SlotId;

		[Token(Token = "0x4001169")]
		[FieldOffset(Offset = "0x18")]
		public List<CellReplacementData.CellCoordinates>[] WildPositionsPerBetIndex;

		[Token(Token = "0x6001234")]
		[Address(RVA = "0x973300", Offset = "0x973300", VA = "0x973300")]
		public WildsSave(string slotId)
		{
		}
	}

	[Token(Token = "0x4001166")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x82F8A4", Offset = "0x82F8A4")]
	private List<WildsSave> _wildsSaves;

	[Token(Token = "0x4001167")]
	[FieldOffset(Offset = "0x30")]
	private BetTables _betTables;

	[Token(Token = "0x600122E")]
	[Address(RVA = "0x972CB4", Offset = "0x972CB4", VA = "0x972CB4")]
	public SerializedRisingWildPositions()
	{
	}

	[Token(Token = "0x600122F")]
	[Address(RVA = "0x972D2C", Offset = "0x972D2C", VA = "0x972D2C", Slot = "9")]
	protected override void CreateDefault()
	{
	}

	[Token(Token = "0x6001230")]
	[Address(RVA = "0x972D88", Offset = "0x972D88", VA = "0x972D88")]
	public void SaveWildsForBet(string slotId, long bet, List<CellReplacementData.CellCoordinates> wildPositions)
	{
	}

	[Token(Token = "0x6001231")]
	[Address(RVA = "0x972E30", Offset = "0x972E30", VA = "0x972E30")]
	public List<CellReplacementData.CellCoordinates> GetWildsPositionsForBet(string slotId, long bet)
	{
		return null;
	}

	[Token(Token = "0x6001232")]
	[Address(RVA = "0x972F98", Offset = "0x972F98", VA = "0x972F98")]
	private WildsSave CreateSave(string slotId)
	{
		return null;
	}

	[Token(Token = "0x6001233")]
	[Address(RVA = "0x9731F4", Offset = "0x9731F4", VA = "0x9731F4")]
	private int GetBetIndex(string slotId, long bet)
	{
		return default;
	}
}
