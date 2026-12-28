using System;
using System.Reflection;
using Il2CppDummyDll;

namespace Bhvr;

[Token(Token = "0x20005AE")]
public class DebugSectionSubscription : DebugSection
{
	[Token(Token = "0x4002148")]
	[FieldOffset(Offset = "0x20")]
	[DebugAction]
	public Action ResetFreeTrial;

	[Token(Token = "0x4002149")]
	[FieldOffset(Offset = "0x28")]
	[DebugAction]
	public Action EndFreeTrialSubscription;

	[Token(Token = "0x400214A")]
	[FieldOffset(Offset = "0x30")]
	[DebugAction]
	public Action ResetSubscription;

	[Token(Token = "0x400214B")]
	[FieldOffset(Offset = "0x38")]
	[DebugAction]
	public Action EndSubscription;

	[Token(Token = "0x400214C")]
	[FieldOffset(Offset = "0x40")]
	[DebugAction]
	public Action ClearPiggyCoolDown;

	[Token(Token = "0x400214D")]
	[FieldOffset(Offset = "0x48")]
	[DebugAction]
	public Action FillPiggy;

	[Token(Token = "0x60020F6")]
	[Address(RVA = "0x19209E4", Offset = "0x19209E4", VA = "0x19209E4")]
	public DebugSectionSubscription()
	{
	}

	[Token(Token = "0x60020F7")]
	[Address(RVA = "0x19209EC", Offset = "0x19209EC", VA = "0x19209EC", Slot = "5")]
	public override void OnValueChanged(FieldInfo fieldInfo)
	{
	}
}
