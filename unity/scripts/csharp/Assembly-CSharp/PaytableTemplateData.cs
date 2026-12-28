using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200053F")]
[Attribute(Name = "CreateAssetMenuAttribute", RVA = "0x843120", Offset = "0x843120")]
public class PaytableTemplateData : ScriptableObject
{
	[Token(Token = "0x4001EB3")]
	[FieldOffset(Offset = "0x18")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x843190", Offset = "0x843190")]
	public FeaturesSectionVisuals FeaturesTemplatePrefab;

	[Token(Token = "0x4001EB4")]
	[FieldOffset(Offset = "0x20")]
	public FreeGameSectionVisuals FreeGameTemplatePrefab;

	[Token(Token = "0x4001EB5")]
	[FieldOffset(Offset = "0x28")]
	public IntroSectionVisuals IntroTemplatePrefab;

	[Token(Token = "0x4001EB6")]
	[FieldOffset(Offset = "0x30")]
	public PaylinesSectionVisuals PaylinesTemplatePrefab;

	[Token(Token = "0x4001EB7")]
	[FieldOffset(Offset = "0x38")]
	public SymbolsSectionVisuals SymbolsTemplatePrefab;

	[Token(Token = "0x4001EB8")]
	[FieldOffset(Offset = "0x40")]
	public UniqueSectionVisuals UniqueTemplatePrefab;

	[Token(Token = "0x4001EB9")]
	[FieldOffset(Offset = "0x48")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x8431C8", Offset = "0x8431C8")]
	public Sprite NormalCellsImage;

	[Token(Token = "0x4001EBA")]
	[FieldOffset(Offset = "0x50")]
	public Color NormalCellsColor;

	[Token(Token = "0x4001EBB")]
	[FieldOffset(Offset = "0x60")]
	public Sprite PaylineCellsImage;

	[Token(Token = "0x4001EBC")]
	[FieldOffset(Offset = "0x68")]
	public Color PaylineCellsColor;

	[Token(Token = "0x4001EBD")]
	[FieldOffset(Offset = "0x78")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x843200", Offset = "0x843200")]
	public float TopOffset;

	[Token(Token = "0x4001EBE")]
	[FieldOffset(Offset = "0x7C")]
	public float BottomOffset;

	[Token(Token = "0x6001FD4")]
	[Address(RVA = "0x186E8A0", Offset = "0x186E8A0", VA = "0x186E8A0")]
	public PaytableTemplateData()
	{
	}
}
