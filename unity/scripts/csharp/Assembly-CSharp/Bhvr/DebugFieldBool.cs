using System;
using Il2CppDummyDll;
using UnityEngine.UI;

namespace Bhvr;

[Token(Token = "0x20005C3")]
public class DebugFieldBool : DebugField
{
	[Token(Token = "0x400217B")]
	[FieldOffset(Offset = "0x40")]
	public Action ClickCallBack;

	[Token(Token = "0x400217C")]
	[FieldOffset(Offset = "0x48")]
	public bool Enabled;

	[Token(Token = "0x400217D")]
	[FieldOffset(Offset = "0x50")]
	public Image ButtonImage;

	[Token(Token = "0x6002134")]
	[Address(RVA = "0x191B460", Offset = "0x191B460", VA = "0x191B460")]
	public DebugFieldBool()
	{
	}

	[Token(Token = "0x6002135")]
	[Address(RVA = "0x191B468", Offset = "0x191B468", VA = "0x191B468")]
	public void OnClick()
	{
	}

	[Token(Token = "0x6002136")]
	[Address(RVA = "0x191B53C", Offset = "0x191B53C", VA = "0x191B53C")]
	public void SetFieldValue(bool value)
	{
	}

	[Token(Token = "0x6002137")]
	[Address(RVA = "0x191B600", Offset = "0x191B600", VA = "0x191B600", Slot = "4")]
	public override void UpdateVisual()
	{
	}
}
