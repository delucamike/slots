using Il2CppDummyDll;
using UnityEngine.UI;

[Token(Token = "0x2000400")]
public class LODShadow : Shadow
{
	[Token(Token = "0x40017BD")]
	[FieldOffset(Offset = "0x3C")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x838D24", Offset = "0x838D24")]
	public int QualityMin;

	[Token(Token = "0x40017BE")]
	[FieldOffset(Offset = "0x40")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x838D5C", Offset = "0x838D5C")]
	public int QualityMax;

	[Token(Token = "0x60018C6")]
	[Address(RVA = "0x1935814", Offset = "0x1935814", VA = "0x1935814")]
	public LODShadow()
	{
	}

	[Token(Token = "0x60018C7")]
	[Address(RVA = "0x193581C", Offset = "0x193581C", VA = "0x193581C", Slot = "6")]
	protected override void Start()
	{
	}

	[Token(Token = "0x60018C8")]
	[Address(RVA = "0x1935998", Offset = "0x1935998", VA = "0x1935998", Slot = "8")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x60018C9")]
	[Address(RVA = "0x1935970", Offset = "0x1935970", VA = "0x1935970")]
	private void EnableForQuality(int qualityLevel)
	{
	}
}
