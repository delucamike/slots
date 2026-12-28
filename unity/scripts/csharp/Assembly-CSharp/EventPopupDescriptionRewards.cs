using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20004AD")]
[Attribute(Name = "RequireComponent", RVA = "0x840444", Offset = "0x840444")]
public class EventPopupDescriptionRewards : MonoBehaviour
{
	[Token(Token = "0x4001CC3")]
	[FieldOffset(Offset = "0x18")]
	private EventPopupDescription _eventPopupDescription;

	[Token(Token = "0x4001CC4")]
	[FieldOffset(Offset = "0x20")]
	private Text _text;

	[Token(Token = "0x4001CC5")]
	[FieldOffset(Offset = "0x28")]
	private ISpecialEventDefinitionProvider _eventDefProvider;

	[Token(Token = "0x4001CC6")]
	[FieldOffset(Offset = "0x30")]
	private List<string> _rewardTexts;

	[Token(Token = "0x4001CC7")]
	[FieldOffset(Offset = "0x38")]
	private string _originalDescription;

	[Token(Token = "0x6001D54")]
	[Address(RVA = "0x9F48FC", Offset = "0x9F48FC", VA = "0x9F48FC")]
	public EventPopupDescriptionRewards()
	{
	}

	[Token(Token = "0x6001D55")]
	[Address(RVA = "0x9F496C", Offset = "0x9F496C", VA = "0x9F496C")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001D56")]
	[Address(RVA = "0x9F4AEC", Offset = "0x9F4AEC", VA = "0x9F4AEC")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001D57")]
	[Address(RVA = "0x9F4C74", Offset = "0x9F4C74", VA = "0x9F4C74")]
	private void OnDescriptionChanged()
	{
	}

	[Token(Token = "0x6001D58")]
	[Address(RVA = "0x9F4E74", Offset = "0x9F4E74", VA = "0x9F4E74")]
	private void OnEventDefinitionProvided(SpecialEvent.SpecialEventPopupDefinition eventDef)
	{
	}

	[Token(Token = "0x6001D59")]
	[Address(RVA = "0x9F4CB8", Offset = "0x9F4CB8", VA = "0x9F4CB8")]
	private void SetRewardTexts()
	{
	}
}
