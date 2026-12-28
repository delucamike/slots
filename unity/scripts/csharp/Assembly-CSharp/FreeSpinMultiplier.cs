using System.Collections;
using IGT.Game.Core.Logic.Evaluator;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000232")]
public class FreeSpinMultiplier : MonoBehaviour, IEnterSectionHandler, IEvaluationResultHandler, ISpinHandler
{
	[Token(Token = "0x4000C76")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private GateawayMultiplierPicker _gateawayMultiplierPicker;

	[Token(Token = "0x6000DEC")]
	[Address(RVA = "0xA16854", Offset = "0xA16854", VA = "0xA16854")]
	public FreeSpinMultiplier()
	{
	}

	[Token(Token = "0x6000DED")]
	[Address(RVA = "0xA1685C", Offset = "0xA1685C", VA = "0xA1685C", Slot = "4")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x6000DEE")]
	[Address(RVA = "0xA168F0", Offset = "0xA168F0", VA = "0xA168F0", Slot = "6")]
	public IEnumerator HandleEvaluationResult(EvaluationResult spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000DEF")]
	[Address(RVA = "0xA16A8C", Offset = "0xA16A8C", VA = "0xA16A8C", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
