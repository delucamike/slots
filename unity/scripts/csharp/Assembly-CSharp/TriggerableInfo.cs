using System;
using Il2CppDummyDll;
using UnityEngine.Events;

[Serializable]
[Token(Token = "0x200032D")]
public class TriggerableInfo
{
	[Token(Token = "0x40012F6")]
	[FieldOffset(Offset = "0x10")]
	public string TriggerName;

	[Token(Token = "0x40012F7")]
	[FieldOffset(Offset = "0x18")]
	public BonusGame BonusGame;

	[Token(Token = "0x40012F8")]
	[FieldOffset(Offset = "0x20")]
	public bool ExitSectionOnTrigger;

	[Token(Token = "0x40012F9")]
	[FieldOffset(Offset = "0x21")]
	public bool RefreshCellsAfterBonus;

	[Token(Token = "0x40012FA")]
	[FieldOffset(Offset = "0x22")]
	public bool Animate;

	[Token(Token = "0x40012FB")]
	[FieldOffset(Offset = "0x23")]
	public bool WaitForAnimLength;

	[Token(Token = "0x40012FC")]
	[FieldOffset(Offset = "0x28")]
	public UnityEvent OnAnimate;

	[Token(Token = "0x6001405")]
	[Address(RVA = "0x8D49D8", Offset = "0x8D49D8", VA = "0x8D49D8")]
	public TriggerableInfo()
	{
	}
}
