using Il2CppDummyDll;
using UnityEngine.UI;

namespace Bhvr;

[Token(Token = "0x20005C7")]
public class DebugFieldInput : DebugField
{
	[Token(Token = "0x4002185")]
	[FieldOffset(Offset = "0x40")]
	public InputField Input;

	[Token(Token = "0x6002143")]
	[Address(RVA = "0x191BEF0", Offset = "0x191BEF0", VA = "0x191BEF0")]
	public DebugFieldInput()
	{
	}

	[Token(Token = "0x6002144")]
	[Address(RVA = "0x191BEF8", Offset = "0x191BEF8", VA = "0x191BEF8")]
	private void Start()
	{
	}

	[Token(Token = "0x6002145")]
	[Address(RVA = "0x191BFC4", Offset = "0x191BFC4", VA = "0x191BFC4")]
	public void SetFieldValue(string value)
	{
	}

	[Token(Token = "0x6002146")]
	[Address(RVA = "0x191C058", Offset = "0x191C058", VA = "0x191C058", Slot = "4")]
	public override void UpdateVisual()
	{
	}
}
