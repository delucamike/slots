using System.Collections.Generic;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

[Token(Token = "0x2000539")]
public class FeaturesSectionVisuals : SectionVisualsBase
{
	[Token(Token = "0x4001EA3")]
	[FieldOffset(Offset = "0x50")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x842FB8", Offset = "0x842FB8")]
	[SerializeField]
	private CommonSectionAttributesItem _topImageReferenceItem;

	[Token(Token = "0x4001EA4")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private CommonSectionAttributesItem _sideImageReferenceItem;

	[Token(Token = "0x4001EA5")]
	[FieldOffset(Offset = "0x60")]
	private List<CommonSectionAttributesItem> _currentFeatures;

	[Token(Token = "0x6001FBF")]
	[Address(RVA = "0xA0ECB8", Offset = "0xA0ECB8", VA = "0xA0ECB8")]
	public FeaturesSectionVisuals()
	{
	}

	[Token(Token = "0x6001FC0")]
	[Address(RVA = "0xA0ECC0", Offset = "0xA0ECC0", VA = "0xA0ECC0", Slot = "4")]
	public override void UpdateSectionVisuals(SlotPaytableUtility.PaytableSectionData section, TMP_SpriteAsset tmpSpriteAsset)
	{
	}

	[Token(Token = "0x6001FC1")]
	[Address(RVA = "0xA0ECF8", Offset = "0xA0ECF8", VA = "0xA0ECF8")]
	private void LoadFeaturesData(List<SlotPaytableUtility.PaytableSectionData.CommonSectionAttributes> featuresData)
	{
	}
}
