using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200053A")]
public class FreeGameSectionVisuals : SectionVisualsBase
{
	[Token(Token = "0x4001EA6")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	[Attribute(Name = "HeaderAttribute", RVA = "0x843014", Offset = "0x843014")]
	private Text _subtitleLabel;

	[Token(Token = "0x4001EA7")]
	private const float _kMaxDescriptionHeight = 615f;

	[Token(Token = "0x6001FC2")]
	[Address(RVA = "0xA14C04", Offset = "0xA14C04", VA = "0xA14C04")]
	public FreeGameSectionVisuals()
	{
	}

	[Token(Token = "0x6001FC3")]
	[Address(RVA = "0xA14C0C", Offset = "0xA14C0C", VA = "0xA14C0C", Slot = "4")]
	public override void UpdateSectionVisuals(SlotPaytableUtility.PaytableSectionData section, TMP_SpriteAsset tmpSpriteAsset)
	{
	}
}
