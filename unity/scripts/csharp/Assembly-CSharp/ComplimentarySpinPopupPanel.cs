using Il2CppDummyDll;
using UnityEngine.UI;

[Token(Token = "0x2000418")]
public class ComplimentarySpinPopupPanel : BaseTemplatePanel
{
	[Token(Token = "0x400186F")]
	[FieldOffset(Offset = "0xC8")]
	public Text SpinCountText;

	[Token(Token = "0x4001870")]
	[FieldOffset(Offset = "0xD0")]
	public LocalizeComponent SpinIntroPopupTitle;

	[Token(Token = "0x4001871")]
	[FieldOffset(Offset = "0xD8")]
	public LocalizeComponent SpinIntroPopupDescription;

	[Token(Token = "0x600195A")]
	[Address(RVA = "0x9493FC", Offset = "0x9493FC", VA = "0x9493FC")]
	public ComplimentarySpinPopupPanel()
	{
	}

	[Token(Token = "0x600195B")]
	[Address(RVA = "0x949404", Offset = "0x949404", VA = "0x949404", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x600195C")]
	[Address(RVA = "0x94940C", Offset = "0x94940C", VA = "0x94940C")]
	public void SetFreebieIntroPopupTexts(long betAmount, int spinsRemaining)
	{
	}

	[Token(Token = "0x600195D")]
	[Address(RVA = "0x9495E4", Offset = "0x9495E4", VA = "0x9495E4")]
	public void RemoveComplimentarySpinIntroPopupDisplay()
	{
	}
}
