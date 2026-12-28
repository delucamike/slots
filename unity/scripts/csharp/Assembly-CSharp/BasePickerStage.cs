using System.Collections;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000287")]
[Attribute(Name = "RequireComponent", RVA = "0x82AFF4", Offset = "0x82AFF4")]
public abstract class BasePickerStage : MonoBehaviour
{
	[Token(Token = "0x4000E60")]
	[FieldOffset(Offset = "0x18")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x82B058", Offset = "0x82B058")]
	[ReadOnly]
	[SerializeField]
	protected string _advanceLocalizationKey;

	[Token(Token = "0x4000E61")]
	[FieldOffset(Offset = "0x20")]
	[ReadOnly]
	[SerializeField]
	protected string _extraPicksUniqueLocalizationKey;

	[Token(Token = "0x4000E62")]
	[FieldOffset(Offset = "0x28")]
	[ReadOnly]
	[SerializeField]
	protected string _extraPicksMultipleLocalizationKey;

	[Token(Token = "0x4000E63")]
	[FieldOffset(Offset = "0x30")]
	[ReadOnly]
	[SerializeField]
	protected string _multiplierLocalizationKey;

	[Token(Token = "0x4000E64")]
	[FieldOffset(Offset = "0x38")]
	[ReadOnly]
	[SerializeField]
	protected string _totalPicksLocalizationKey;

	[Token(Token = "0x6000FD7")]
	[Address(RVA = "0x1911F18", Offset = "0x1911F18", VA = "0x1911F18")]
	protected BasePickerStage()
	{
	}

	[Token(Token = "0x6000FD8")]
	public abstract void SetupButtons();

	[Token(Token = "0x6000FD9")]
	public abstract IEnumerator ProcessStageFlow(SlotMachine slotMachine, string mainSectionName, string spSectionName, MultiStageSettings settings, PickerOutcome outcome);
}
