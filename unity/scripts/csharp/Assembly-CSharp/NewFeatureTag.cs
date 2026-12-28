using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200040A")]
public class NewFeatureTag : MonoBehaviour
{
	[Token(Token = "0x400180C")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private GameObject _newTag;

	[Token(Token = "0x400180D")]
	[FieldOffset(Offset = "0x20")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x839678", Offset = "0x839678")]
	[SerializeField]
	private bool _setAsSeenWithoutRemoving;

	[Token(Token = "0x400180E")]
	[FieldOffset(Offset = "0x28")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x8396C4", Offset = "0x8396C4")]
	[SerializeField]
	private List<NewFeaturesConfiguration.CategoryNewFeatures> Features;

	[Token(Token = "0x6001902")]
	[Address(RVA = "0xAE6570", Offset = "0xAE6570", VA = "0xAE6570")]
	public NewFeatureTag()
	{
	}

	[Token(Token = "0x6001903")]
	[Address(RVA = "0xAE6578", Offset = "0xAE6578", VA = "0xAE6578")]
	private void Start()
	{
	}

	[Token(Token = "0x6001904")]
	[Address(RVA = "0xAE6904", Offset = "0xAE6904", VA = "0xAE6904")]
	public void OnClearTag()
	{
	}
}
