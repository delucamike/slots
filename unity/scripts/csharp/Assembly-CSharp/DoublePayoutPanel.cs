using Il2CppDummyDll;
using UnityEngine.UI;

[Token(Token = "0x200041A")]
public class DoublePayoutPanel : BaseTemplatePanel
{
	[Token(Token = "0x4001873")]
	[FieldOffset(Offset = "0xC8")]
	public Text AmountWinText;

	[Token(Token = "0x6001965")]
	[Address(RVA = "0x92F064", Offset = "0x92F064", VA = "0x92F064")]
	public DoublePayoutPanel()
	{
	}

	[Token(Token = "0x6001966")]
	[Address(RVA = "0x92F06C", Offset = "0x92F06C", VA = "0x92F06C", Slot = "10")]
	protected override void OnActivate()
	{
	}
}
