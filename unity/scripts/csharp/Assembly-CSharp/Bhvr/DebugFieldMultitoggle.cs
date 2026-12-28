using System;
using Il2CppDummyDll;

namespace Bhvr;

[Token(Token = "0x20005CA")]
public class DebugFieldMultitoggle : DebugField
{
	[Token(Token = "0x400218A")]
	[FieldOffset(Offset = "0x40")]
	public Action ClickCallBack;

	[NonSerialized]
	[Token(Token = "0x400218B")]
	[FieldOffset(Offset = "0x48")]
	public string[] Values;

	[NonSerialized]
	[Token(Token = "0x400218C")]
	[FieldOffset(Offset = "0x50")]
	public string Value;

	[Token(Token = "0x6002153")]
	[Address(RVA = "0x191C5D8", Offset = "0x191C5D8", VA = "0x191C5D8")]
	public DebugFieldMultitoggle()
	{
	}

	[Token(Token = "0x6002154")]
	[Address(RVA = "0x191C5E0", Offset = "0x191C5E0", VA = "0x191C5E0")]
	public void OnClick()
	{
	}

	[Token(Token = "0x6002155")]
	[Address(RVA = "0x191C718", Offset = "0x191C718", VA = "0x191C718", Slot = "4")]
	public override void UpdateVisual()
	{
	}
}
