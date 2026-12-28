using Il2CppDummyDll;
using UnityEngine.UI;

[Token(Token = "0x20003FF")]
public class LODOutline : Outline
{
	[Token(Token = "0x40017BB")]
	[FieldOffset(Offset = "0x3C")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x838CB4", Offset = "0x838CB4")]
	public int QualityMin;

	[Token(Token = "0x40017BC")]
	[FieldOffset(Offset = "0x40")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x838CEC", Offset = "0x838CEC")]
	public int QualityMax;

	[Token(Token = "0x60018C2")]
	[Address(RVA = "0x1935574", Offset = "0x1935574", VA = "0x1935574")]
	public LODOutline()
	{
	}

	[Token(Token = "0x60018C3")]
	[Address(RVA = "0x193557C", Offset = "0x193557C", VA = "0x193557C", Slot = "6")]
	protected override void Start()
	{
	}

	[Token(Token = "0x60018C4")]
	[Address(RVA = "0x19356F8", Offset = "0x19356F8", VA = "0x19356F8", Slot = "8")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x60018C5")]
	[Address(RVA = "0x19356D0", Offset = "0x19356D0", VA = "0x19356D0")]
	private void EnableForQuality(int qualityLevel)
	{
	}
}
