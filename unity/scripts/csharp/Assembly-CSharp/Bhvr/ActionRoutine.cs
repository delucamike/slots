using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace Bhvr;

[Token(Token = "0x20005D9")]
public sealed class ActionRoutine : CustomRoutine
{
	[Token(Token = "0x40021E5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	private Action _action;

	[Token(Token = "0x60021A4")]
	[Address(RVA = "0x191627C", Offset = "0x191627C", VA = "0x191627C")]
	public ActionRoutine(Action action, [Optional] string name)
	{
	}

	[Token(Token = "0x60021A5")]
	[Address(RVA = "0x19162B8", Offset = "0x19162B8", VA = "0x19162B8", Slot = "11")]
	protected override void OnStarted()
	{
	}
}
