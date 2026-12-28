using System.Collections;
using IGT.Game.Core.Logic.Evaluator;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000233")]
public class FreeSpinMultiplierBonusHandler : MonoBehaviour, IEnterSectionHandler, IEvaluationResultHandler, ISpinHandler
{
	[Token(Token = "0x4000C77")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _multiplierFeaturePickerSectionName;

	[Token(Token = "0x4000C78")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Text _freespinsMultiplierText;

	[Token(Token = "0x4000C79")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private GameObject _fakeMultiplierTextsGroup;

	[Token(Token = "0x4000C7A")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Text _freespinsMultiplierSlotHUDText;

	[Token(Token = "0x4000C7B")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[ReadOnly]
	private string _multiplierTextLocalizationKey;

	[Token(Token = "0x4000C7C")]
	[FieldOffset(Offset = "0x40")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x4000C7D")]
	[FieldOffset(Offset = "0x48")]
	private int _multiplier;

	[Token(Token = "0x6000DF0")]
	[Address(RVA = "0xA16A94", Offset = "0xA16A94", VA = "0xA16A94")]
	public FreeSpinMultiplierBonusHandler()
	{
	}

	[Token(Token = "0x6000DF1")]
	[Address(RVA = "0xA16AEC", Offset = "0xA16AEC", VA = "0xA16AEC", Slot = "4")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x6000DF2")]
	[Address(RVA = "0xA170A0", Offset = "0xA170A0", VA = "0xA170A0", Slot = "6")]
	public IEnumerator HandleEvaluationResult(EvaluationResult spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000DF3")]
	[Address(RVA = "0xA17220", Offset = "0xA17220", VA = "0xA17220", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
