using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x200033F")]
public class NonPersistentRisingWildsHandler : RisingWildsHandler, IEnterSectionHandler, IExitSectionHandler, ISpinHandler
{
	[Token(Token = "0x400138E")]
	[FieldOffset(Offset = "0x0")]
	private static List<CellReplacementData.CellCoordinates> _sLocalSavedWildPositions;

	[Token(Token = "0x600147A")]
	[Address(RVA = "0xBC98EC", Offset = "0xBC98EC", VA = "0xBC98EC")]
	public NonPersistentRisingWildsHandler()
	{
	}

	[Token(Token = "0x600147B")]
	[Address(RVA = "0xBC9954", Offset = "0xBC9954", VA = "0xBC9954", Slot = "16")]
	protected override void OnSectionEntered()
	{
	}

	[Token(Token = "0x600147C")]
	[Address(RVA = "0xBC9A3C", Offset = "0xBC9A3C", VA = "0xBC9A3C", Slot = "17")]
	protected override void OnSectionExited()
	{
	}

	[Token(Token = "0x600147D")]
	[Address(RVA = "0xBC9B24", Offset = "0xBC9B24", VA = "0xBC9B24", Slot = "14")]
	protected override List<CellReplacementData.CellCoordinates> GetSavedWilds()
	{
		return null;
	}

	[Token(Token = "0x600147E")]
	[Address(RVA = "0xBC9B8C", Offset = "0xBC9B8C", VA = "0xBC9B8C", Slot = "15")]
	protected override void OnSaveWildsPositions(List<CellReplacementData.CellCoordinates> wildsPositions)
	{
	}

	[Token(Token = "0x600147F")]
	[Address(RVA = "0xBC9C44", Offset = "0xBC9C44", VA = "0xBC9C44")]
	private void ClearLocalSave()
	{
	}

	[Token(Token = "0x6001480")]
	[Address(RVA = "0xBC9CC4", Offset = "0xBC9CC4", VA = "0xBC9CC4")]
	private void ResetAndSpawnSavedWildsInSession()
	{
	}
}
