using System.Collections;
using System.Collections.Generic;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000256")]
public class LinkedStopsHandler : MonoBehaviour, IVirtualStopsHandler, ICellPopulationOutcomeHandler, ISpinHandler
{
	[Token(Token = "0x4000D4B")]
	[FieldOffset(Offset = "0x18")]
	private List<ClassicReel> _receivedSkips;

	[Token(Token = "0x4000D4C")]
	[FieldOffset(Offset = "0x20")]
	[Attribute(Name = "ListAttribute", RVA = "0x829264", Offset = "0x829264")]
	public List<int> ReelIdsToLink;

	[Token(Token = "0x6000EA1")]
	[Address(RVA = "0x91468C", Offset = "0x91468C", VA = "0x91468C")]
	public LinkedStopsHandler()
	{
	}

	[Token(Token = "0x6000EA2")]
	[Address(RVA = "0x9146FC", Offset = "0x9146FC", VA = "0x9146FC")]
	private void Start()
	{
	}

	[Token(Token = "0x6000EA3")]
	[Address(RVA = "0x9148A4", Offset = "0x9148A4", VA = "0x9148A4")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000EA4")]
	[Address(RVA = "0x914A4C", Offset = "0x914A4C", VA = "0x914A4C")]
	public IEnumerator HandleSpinStart(SpinOutcome spinOutcome)
	{
		return null;
	}

	[Token(Token = "0x6000EA5")]
	[Address(RVA = "0x914AB0", Offset = "0x914AB0", VA = "0x914AB0", Slot = "4")]
	public IEnumerator HandleVirtualStops(List<int> stops)
	{
		return null;
	}

	[Token(Token = "0x6000EA6")]
	[Address(RVA = "0x914C2C", Offset = "0x914C2C", VA = "0x914C2C", Slot = "6")]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000EA7")]
	[Address(RVA = "0x914FF8", Offset = "0x914FF8", VA = "0x914FF8")]
	private void OnSkip(ClassicReel classicReel)
	{
	}

	[Token(Token = "0x6000EA8")]
	[Address(RVA = "0x9156E8", Offset = "0x9156E8", VA = "0x9156E8")]
	private int GetSkipToDistance(ClassicReel reel)
	{
		return default;
	}

	[Token(Token = "0x6000EA9")]
	[Address(RVA = "0x915808", Offset = "0x915808", VA = "0x915808")]
	private int GetSkipFromDistance(ClassicReel reel)
	{
		return default;
	}

	[Token(Token = "0x6000EAA")]
	[Address(RVA = "0x915928", Offset = "0x915928", VA = "0x915928", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
