using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000342")]
public class RisingWildsController : MonoBehaviour
{
	[Token(Token = "0x40013B3")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private GameObject _risingNotePrefab;

	[Token(Token = "0x40013B4")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Transform[] _potentialSources;

	[Token(Token = "0x40013B5")]
	private const string _kSpawnSFX = "Play_W4S1_MusicNote_Spawn";

	[Token(Token = "0x40013B6")]
	[FieldOffset(Offset = "0x28")]
	private List<RisingWildVisual> _risingNotes;

	[Token(Token = "0x40013B7")]
	[FieldOffset(Offset = "0x30")]
	private Queue<GameObject> _poolNotes;

	[Token(Token = "0x600149F")]
	[Address(RVA = "0xA2DB74", Offset = "0xA2DB74", VA = "0xA2DB74")]
	public RisingWildsController()
	{
	}

	[Token(Token = "0x60014A0")]
	[Address(RVA = "0xA2DC0C", Offset = "0xA2DC0C", VA = "0xA2DC0C")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60014A1")]
	[Address(RVA = "0xA2DE08", Offset = "0xA2DE08", VA = "0xA2DE08")]
	public void OnSlamStop()
	{
	}

	[Token(Token = "0x60014A2")]
	[Address(RVA = "0xA2DF30", Offset = "0xA2DF30", VA = "0xA2DF30")]
	public Transform GetNoteTransform(CellReplacementData.CellCoordinates coords)
	{
		return null;
	}

	[Token(Token = "0x60014A3")]
	[Address(RVA = "0xA2E070", Offset = "0xA2E070", VA = "0xA2E070")]
	public void SpawnRisingNote(CellReplacementData.CellCoordinates coords, Transform cellControllerTransform, bool checkExistingNote, bool initialSpawn)
	{
	}

	[Token(Token = "0x60014A4")]
	[Address(RVA = "0xA2E4D0", Offset = "0xA2E4D0", VA = "0xA2E4D0")]
	public void SpawnRisingNoteFromSource(CellReplacementData.CellCoordinates coords, Transform cellControllerTransform, bool initialSpawn)
	{
	}

	[Token(Token = "0x60014A5")]
	[Address(RVA = "0xA2E884", Offset = "0xA2E884", VA = "0xA2E884")]
	public void MoveRisingNoteToCell(CellReplacementData.CellCoordinates oldCellCoords, CellReplacementData.CellCoordinates newCellCoords, Transform cellControllerTransform)
	{
	}

	[Token(Token = "0x60014A6")]
	[Address(RVA = "0xA2EAAC", Offset = "0xA2EAAC", VA = "0xA2EAAC")]
	public void HideRisingNote(CellReplacementData.CellCoordinates cellCoords)
	{
	}

	[Token(Token = "0x60014A7")]
	[Address(RVA = "0xA2ECA8", Offset = "0xA2ECA8", VA = "0xA2ECA8")]
	public void HideAllRisingNotes()
	{
	}

	[Token(Token = "0x60014A8")]
	[Address(RVA = "0xA2DC10", Offset = "0xA2DC10", VA = "0xA2DC10")]
	private void DeleteAllRisingNotes()
	{
	}

	[Token(Token = "0x60014A9")]
	[Address(RVA = "0xA2EC24", Offset = "0xA2EC24", VA = "0xA2EC24")]
	private void PoolNote(GameObject note)
	{
	}

	[Token(Token = "0x60014AA")]
	[Address(RVA = "0xA2E294", Offset = "0xA2E294", VA = "0xA2E294")]
	private GameObject UnpoolNote()
	{
		return null;
	}
}
