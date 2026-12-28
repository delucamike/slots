using System;
using Il2CppDummyDll;

[Token(Token = "0x2000213")]
public class CellReplacementData
{
	[Serializable]
	[Token(Token = "0x2000214")]
	public class CellCoordinates
	{
		[Token(Token = "0x4000B9F")]
		[FieldOffset(Offset = "0x10")]
		public int ReelIndex;

		[Token(Token = "0x4000BA0")]
		[FieldOffset(Offset = "0x14")]
		public int RowIndex;

		[Token(Token = "0x6000D43")]
		[Address(RVA = "0xA63BE4", Offset = "0xA63BE4", VA = "0xA63BE4")]
		public CellCoordinates(int reelIndex, int rowIndex)
		{
		}

		[Token(Token = "0x6000D44")]
		[Address(RVA = "0xA63C54", Offset = "0xA63C54", VA = "0xA63C54")]
		public bool Equals(CellCoordinates other)
		{
			return default;
		}
	}

	[Token(Token = "0x4000B9D")]
	[FieldOffset(Offset = "0x10")]
	public string SymbolID;

	[Token(Token = "0x4000B9E")]
	[FieldOffset(Offset = "0x18")]
	public CellCoordinates CellCoords;

	[Token(Token = "0x6000D41")]
	[Address(RVA = "0xA63B54", Offset = "0xA63B54", VA = "0xA63B54")]
	public CellReplacementData(string symbolID, int reelIndex, int rowIndex)
	{
	}

	[Token(Token = "0x6000D42")]
	[Address(RVA = "0xA63C1C", Offset = "0xA63C1C", VA = "0xA63C1C")]
	public CellReplacementData(string symbolID, CellCoordinates cellCoord)
	{
	}
}
