using System;
using Il2CppDummyDll;

namespace Bhvr;

[Token(Token = "0x20005C4")]
public class DebugFieldButton : DebugField
{
	[Token(Token = "0x400217E")]
	[FieldOffset(Offset = "0x40")]
	public Action ClickCallBack;

	[Token(Token = "0x6002138")]
	[Address(RVA = "0x191B74C", Offset = "0x191B74C", VA = "0x191B74C")]
	public DebugFieldButton()
	{
	}

	[Token(Token = "0x6002139")]
	[Address(RVA = "0x191B754", Offset = "0x191B754", VA = "0x191B754")]
	public void OnClick()
	{
	}
}
