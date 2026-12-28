using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000358")]
public class MilestoneEventCycleBreakUI : MonoBehaviour
{
	[Token(Token = "0x4001468")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83528C", Offset = "0x83528C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83528C", Offset = "0x83528C")]
	private Action<MilestoneEventCycleBreakUI> m_OnSpecialOfferClick;

	[Token(Token = "0x14000098")]
	public event Action<MilestoneEventCycleBreakUI> OnSpecialOfferClick
	{
		[Token(Token = "0x6001558")]
		[Address(RVA = "0x18A61CC", Offset = "0x18A61CC", VA = "0x18A61CC")]
		add
		{
		}
		[Token(Token = "0x6001559")]
		[Address(RVA = "0x18A62B4", Offset = "0x18A62B4", VA = "0x18A62B4")]
		remove
		{
		}
	}

	[Token(Token = "0x6001557")]
	[Address(RVA = "0x18A61C4", Offset = "0x18A61C4", VA = "0x18A61C4")]
	public MilestoneEventCycleBreakUI()
	{
	}

	[Token(Token = "0x600155A")]
	[Address(RVA = "0x18A639C", Offset = "0x18A639C", VA = "0x18A639C")]
	public void OnCheckOutSpecialOfferClick()
	{
	}
}
