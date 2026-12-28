using System;
using System.Reflection;
using Il2CppDummyDll;

namespace Bhvr;

[Token(Token = "0x20005AD")]
public class DebugSectionMiscellaneous : DebugSection
{
	[Token(Token = "0x400213E")]
	[FieldOffset(Offset = "0x20")]
	[DebugString]
	public string CooldownAdsTitle;

	[Token(Token = "0x400213F")]
	[FieldOffset(Offset = "0x28")]
	[DebugInput]
	public string CooldownAds;

	[Token(Token = "0x4002140")]
	[FieldOffset(Offset = "0x30")]
	private double _originalCooldownAdsInHours;

	[Token(Token = "0x4002141")]
	[FieldOffset(Offset = "0x38")]
	[DebugAction]
	public Action ResetCooldownAds;

	[Token(Token = "0x4002142")]
	[FieldOffset(Offset = "0x40")]
	[DebugAction]
	public Action ThrowException;

	[Token(Token = "0x4002143")]
	[FieldOffset(Offset = "0x48")]
	[DebugAction]
	public Action ForceCrashNull;

	[Token(Token = "0x4002144")]
	[FieldOffset(Offset = "0x50")]
	[DebugAction]
	public Action ForceCrashArray;

	[Token(Token = "0x4002145")]
	[FieldOffset(Offset = "0x58")]
	[DebugAction]
	public Action ForceCrashDictionnary;

	[Token(Token = "0x4002146")]
	[FieldOffset(Offset = "0x60")]
	[AttributeAttribute(Name = "DebugIntAttribute", RVA = "0x844020", Offset = "0x844020")]
	public int DelayAppIdle;

	[Token(Token = "0x4002147")]
	[FieldOffset(Offset = "0x64")]
	private int _originalDelayAppIdle;

	[Token(Token = "0x60020F2")]
	[Address(RVA = "0x19208A0", Offset = "0x19208A0", VA = "0x19208A0")]
	public DebugSectionMiscellaneous()
	{
	}

	[Token(Token = "0x60020F3")]
	[Address(RVA = "0x19208F8", Offset = "0x19208F8", VA = "0x19208F8", Slot = "4")]
	public override void Initialize()
	{
	}

	[Token(Token = "0x60020F4")]
	[Address(RVA = "0x19209DC", Offset = "0x19209DC", VA = "0x19209DC")]
	public void OnDestroy()
	{
	}

	[Token(Token = "0x60020F5")]
	[Address(RVA = "0x19209E0", Offset = "0x19209E0", VA = "0x19209E0", Slot = "5")]
	public override void OnValueChanged(FieldInfo fieldInfo)
	{
	}
}
